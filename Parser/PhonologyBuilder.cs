using Antlr4.Runtime;
using Antlr4.Runtime.Tree;
using System;
using System.Collections.Generic;
using System.Linq;
using static Phonix.Parse.PhonixParser;

namespace Phonix.Parse
{
    // Builds a Phonology from a Phonix file as it's parsed.
    //
    // This is a parse listener rather than a visitor over the finished tree:
    // each declaration has to be added to the Phonology before the next one
    // is parsed, since later declarations refer to earlier ones (a symbol
    // uses features, a rule uses symbols). It also keeps messages in the same
    // order as the input: errors found here and syntax errors found by the
    // parser are reported as they occur.
    //
    // Each Exit method computes the value of one parse tree node from the
    // values of its children, and stores it with Set(). A node has no value
    // if it couldn't be computed:
    // - A rule that failed to parse (ctx.exception != null) gets no value.
    //   The parser skips the rest of its declaration, so neither do any of
    //   the rules enclosing it.
    // - A PhonixException (e.g. an unknown feature) is reported at the line
    //   of the last token read, and the node gets no value. Parsing goes on,
    //   to find any other errors.
    // - A node whose children are missing a value gets no value either,
    //   without another error (see Get).
    // Any other exception is fatal and ends the parse.
    internal class PhonologyBuilder : PhonixBaseListener
    {
        private readonly PhonixParser _parser;
        private readonly Phonology _phono;
        private readonly ErrorReporter _errors;

        private readonly Dictionary<IParseTree, object> _values = new Dictionary<IParseTree, object>();

        // feature value groups are local to the file that declares them
        private readonly Dictionary<string, IEnumerable<FeatureValue>> _featureValueGroups =
            new Dictionary<string, IEnumerable<FeatureValue>>();

        public PhonologyBuilder(PhonixParser parser, Phonology phono, ErrorReporter errors)
        {
            _parser = parser;
            _phono = phono;
            _errors = errors;
        }

#region Values and errors

        // Thrown by Get when a child has no value, because of an error that's
        // already been reported
        private class MissingValueException : Exception
        {
        }

        // The value of a child node, or null for an optional child that isn't
        // there
        private T Get<T>(IParseTree node) where T : class
        {
            if (node == null)
            {
                return null;
            }
            if (!_values.TryGetValue(node, out object value))
            {
                throw new MissingValueException();
            }
            return (T) value;
        }

        // The value of a node, or null if it has none. For DeclarationRecorder,
        // which describes the declarations built here.
        internal T ValueOf<T>(IParseTree node) where T : class
        {
            return node != null && _values.TryGetValue(node, out object value) ? value as T : null;
        }

        // Sets the value of a node whose rule parsed successfully
        private void Set(ParserRuleContext ctx, Func<object> value)
        {
            if (ctx.exception == null)
            {
                Run(() => _values[ctx] = value());
            }
        }

        private void Run(Action action)
        {
            try
            {
                action();
            }
            catch (PhonixException ex)
            {
                _errors.Report(_parser.TokenStream.LT(-1).Line, ex.Message);
            }
            catch (MissingValueException)
            {
            }
        }

        // Adds a declaration that parsed successfully to the Phonology
        private void Declare(ParserRuleContext ctx, Action declare)
        {
            if (ctx.exception == null)
            {
                Run(declare);
            }
        }

#endregion


#region Declarations

        public override void ExitImportDecl(ImportDeclContext ctx)
        {
            Declare(ctx, () => _parser.ParseImport(Get<string>(ctx.str()), _phono));
        }

        public override void ExitFeatureDecl(FeatureDeclContext ctx)
        {
            Declare(ctx, () => _phono.FeatureSet.Add(Util.MakeFeature(Get<string>(ctx.str()), Get<ParamList>(ctx.paramList()), _phono)));
        }

        public override void ExitFeatureValueGroupDecl(FeatureValueGroupDeclContext ctx)
        {
            Declare(ctx, () => _featureValueGroups[Get<string>(ctx.str())] = Get<FeatureMatrix>(ctx.matrix()));
        }

        public override void ExitSymbolDecl(SymbolDeclContext ctx)
        {
            Declare(ctx, () => Util.MakeAndAddSymbol(Get<string>(ctx.str()), Get<FeatureMatrix>(ctx.matrix()), Get<ParamList>(ctx.paramList()), _phono.SymbolSet));
        }

        public override void ExitRuleDecl(RuleDeclContext ctx)
        {
            Declare(ctx, () =>
            {
                var body = Get<RuleBody>(ctx.ruleBody());
                Util.MakeAndAddRule(Get<string>(ctx.str()), body.Action, body.Context, body.Excluded, Get<ParamList>(ctx.paramList()), _phono.RuleSet, _phono.SymbolSet);
            });
        }

        public override void ExitSyllableDecl(SyllableDeclContext ctx)
        {
            Declare(ctx, () =>
            {
                var syll = new SyllableBuilder();
                foreach (var onset in ctx._onsets.SelectMany(Get<List<List<IMatrixMatcher>>>))
                {
                    syll.Onsets.Add(onset);
                }
                foreach (var nucleus in ctx._nuclei.SelectMany(Get<List<List<IMatrixMatcher>>>))
                {
                    syll.Nuclei.Add(nucleus);
                }
                foreach (var coda in ctx._codas.SelectMany(Get<List<List<IMatrixMatcher>>>))
                {
                    syll.Codas.Add(coda);
                }
                Util.MakeAndAddSyllable(syll, Get<ParamList>(ctx.paramList()), _phono.RuleSet);
            });
        }

#endregion

#region Features and symbols

        public override void ExitFeature(FeatureContext ctx)
        {
            Set(ctx, () => _phono.FeatureSet.Get<Feature>(Get<string>(ctx.str())));
        }

        public override void ExitBinaryFeature(BinaryFeatureContext ctx)
        {
            Set(ctx, () => _phono.FeatureSet.Get<BinaryFeature>(Get<string>(ctx.str())));
        }

        public override void ExitScalarFeature(ScalarFeatureContext ctx)
        {
            Set(ctx, () => _phono.FeatureSet.Get<ScalarFeature>(Get<string>(ctx.str())));
        }

        public override void ExitFeatureValueGroup(FeatureValueGroupContext ctx)
        {
            Set(ctx, () =>
            {
                string name = Get<string>(ctx.str());
                if (!_featureValueGroups.TryGetValue(name, out IEnumerable<FeatureValue> group))
                {
                    throw new FeatureValueGroupNotFoundException(name);
                }
                return group;
            });
        }

        public override void ExitSymbolStr(SymbolStrContext ctx)
        {
            Set(ctx, () => _phono.SymbolSet.SplitSymbols(Get<string>(ctx.str())));
        }

#endregion

#region Rules

        private class RuleBody
        {
            public List<IRuleSegment> Action;
            public RuleContext Context;
            public RuleContext Excluded;
        }

        public override void ExitRuleBody(RuleBodyContext ctx)
        {
            Set(ctx, () => new RuleBody
            {
                Action = Get<List<IRuleSegment>>(ctx.ruleAction()),
                Context = Get<RuleContext>(ctx.context),
                Excluded = Get<RuleContext>(ctx.excluded),
            });
        }

        public override void ExitRuleAction(RuleActionContext ctx)
        {
            Set(ctx, () => Util.MakeRuleAction(
                ctx.nullableMatchTerm().SelectMany(Get<IEnumerable<IMatrixMatcher>>).ToList(),
                ctx.actionTerm().SelectMany(Get<IEnumerable<IMatrixCombiner>>).ToList()));
        }

        public override void ExitMatchTerm(MatchTermContext ctx)
        {
            if (ctx.matchableMatrix() != null)
            {
                Set(ctx, () => new IMatrixMatcher[] { new MatrixMatcher(Get<IEnumerable<IMatchable>>(ctx.matchableMatrix())) });
            }
            else
            {
                Set(ctx, () => Get<List<Symbol>>(ctx.symbolStr()).ConvertAll<IMatrixMatcher>(s => s));
            }
        }

        // `*` matches nothing (in insertions)
        public override void ExitNullableMatchTerm(NullableMatchTermContext ctx)
        {
            if (ctx.NULL() != null)
            {
                Set(ctx, () => new IMatrixMatcher[] { null });
            }
            else
            {
                Set(ctx, () => Get<IEnumerable<IMatrixMatcher>>(ctx.matchTerm()));
            }
        }

        public override void ExitOptionalMatchTerm(OptionalMatchTermContext ctx)
        {
            Set(ctx, () => ctx.matchTerm().SelectMany(Get<IEnumerable<IMatrixMatcher>>).ToList());
        }

        // `*` deletes (or matches nothing, in insertions)
        public override void ExitActionTerm(ActionTermContext ctx)
        {
            if (ctx.combinableMatrix() != null)
            {
                Set(ctx, () => new IMatrixCombiner[] { new MatrixCombiner(Get<IEnumerable<ICombinable>>(ctx.combinableMatrix())) });
            }
            else if (ctx.symbolStr() != null)
            {
                Set(ctx, () => Get<List<Symbol>>(ctx.symbolStr()).ConvertAll<IMatrixCombiner>(s => s));
            }
            else
            {
                Set(ctx, () => new IMatrixCombiner[] { null });
            }
        }

        public override void ExitRuleContext(RuleContextContext ctx)
        {
            Set(ctx, () =>
            {
                var context = new RuleContext();
                if (ctx.leftBoundary != null)
                {
                    context.Left.Add(WordBoundary.Left);
                }
                context.Left.AddRange(ctx._left.SelectMany(Get<IEnumerable<IRuleSegment>>));
                context.Right.AddRange(ctx._right.SelectMany(Get<IEnumerable<IRuleSegment>>));
                if (ctx.rightBoundary != null)
                {
                    context.Right.Add(WordBoundary.Right);
                }
                return context;
            });
        }

        public override void ExitContextTerm(ContextTermContext ctx)
        {
            if (ctx.matchableMatrix() != null)
            {
                Set(ctx, () => new IRuleSegment[] { new ContextSegment(new MatrixMatcher(Get<IEnumerable<IMatchable>>(ctx.matchableMatrix()))) });
            }
            else if (ctx.symbolStr() != null)
            {
                Set(ctx, () => Get<List<Symbol>>(ctx.symbolStr()).ConvertAll<IRuleSegment>(s => new ContextSegment(s)));
            }
            else
            {
                Set(ctx, () => new IRuleSegment[] { Get<MultiSegment>(ctx.multiTerm()) });
            }
        }

        public override void ExitMultiTerm(MultiTermContext ctx)
        {
            Set(ctx, () =>
            {
                var inner = Get<List<IMatrixMatcher>>(ctx.optionalMatchTerm()).ConvertAll<IRuleSegment>(term => new ContextSegment(term));
                return ctx.repeat?.Type switch
                {
                    NULL => new MultiSegment(inner, 0, null),
                    PLUS => new MultiSegment(inner, 1, null),
                    _ => new MultiSegment(inner, 0, 1),
                };
            });
        }

#endregion

#region Syllables

        // Each term list is the list of all the term sequences it can match:
        // `a (b) c` is [[a, c], [a, b, c]].
        public override void ExitSyllableTermList(SyllableTermListContext ctx)
        {
            Set(ctx, () =>
            {
                var sequences = new List<List<IMatrixMatcher>> { new List<IMatrixMatcher>() };
                foreach (var child in ctx.GetRuleContexts<ParserRuleContext>())
                {
                    var terms = Get<IEnumerable<IMatrixMatcher>>(child);
                    if (child is OptionalMatchTermContext)
                    {
                        sequences.AddRange(sequences.ConvertAll(seq => seq.Concat(terms).ToList()));
                    }
                    else
                    {
                        sequences.ForEach(seq => seq.AddRange(terms));
                    }
                }
                return sequences;
            });
        }

#endregion

#region Feature matrices

        public override void ExitMatrix(MatrixContext ctx)
        {
            Set(ctx, () => SemanticContext.FeatureMatrix(MatrixValues(ctx.matrixElement())));
        }

        public override void ExitMatchableMatrix(MatchableMatrixContext ctx)
        {
            Set(ctx, () => SemanticContext.MatchableMatrix(MatrixValues(ctx.matrixElement())));
        }

        public override void ExitCombinableMatrix(CombinableMatrixContext ctx)
        {
            Set(ctx, () => SemanticContext.CombinableMatrix(MatrixValues(ctx.matrixElement())));
        }

        private List<object> MatrixValues(IEnumerable<MatrixElementContext> elements)
        {
            return elements.SelectMany(Get<IEnumerable<object>>).ToList();
        }

        public override void ExitMatrixElement(MatrixElementContext ctx)
        {
            if (ctx.matrixVal() != null)
            {
                Set(ctx, () => new object[] { Get<object>(ctx.matrixVal()) });
            }
            else if (ctx.featureValueGroup() != null)
            {
                Set(ctx, () => Get<IEnumerable<FeatureValue>>(ctx.featureValueGroup()).OfType<object>());
            }
            else
            {
                Set(ctx, () => Get<FeatureMatrix>(ctx.symbolMatrix()).OfType<object>());
            }
        }

        public override void ExitSymbolMatrix(SymbolMatrixContext ctx)
        {
            Set(ctx, () =>
            {
                var symbols = Get<List<Symbol>>(ctx.symbolStr());
                if (symbols.Count != 1)
                {
                    throw new InvalidMultipleSymbolException(String.Concat(symbols));
                }
                return symbols[0].FeatureMatrix;
            });
        }

#endregion

#region Feature values

        public override void ExitMatrixVal(MatrixValContext ctx)
        {
            Set(ctx, () => Get<object>(ctx.GetChild(0)));
        }

        private static int Number(ITerminalNode number)
        {
            return Int32.Parse(number.GetText());
        }

        public override void ExitScalarVal(ScalarValContext ctx)
        {
            Set(ctx, () => Get<ScalarFeature>(ctx.scalarFeature()).Value(Number(ctx.NUMBER())));
        }

        public override void ExitScalarNotEqual(ScalarNotEqualContext ctx)
        {
            Set(ctx, () => Get<ScalarFeature>(ctx.scalarFeature()).NotEqual(Number(ctx.NUMBER())));
        }

        public override void ExitScalarLessThan(ScalarLessThanContext ctx)
        {
            Set(ctx, () => Get<ScalarFeature>(ctx.scalarFeature()).LessThan(Number(ctx.NUMBER())));
        }

        public override void ExitScalarLessThanOrEqual(ScalarLessThanOrEqualContext ctx)
        {
            Set(ctx, () => Get<ScalarFeature>(ctx.scalarFeature()).LessThanOrEqual(Number(ctx.NUMBER())));
        }

        public override void ExitScalarGreaterThan(ScalarGreaterThanContext ctx)
        {
            Set(ctx, () => Get<ScalarFeature>(ctx.scalarFeature()).GreaterThan(Number(ctx.NUMBER())));
        }

        public override void ExitScalarGreaterThanOrEqual(ScalarGreaterThanOrEqualContext ctx)
        {
            Set(ctx, () => Get<ScalarFeature>(ctx.scalarFeature()).GreaterThanOrEqual(Number(ctx.NUMBER())));
        }

        public override void ExitScalarAdd(ScalarAddContext ctx)
        {
            Set(ctx, () => Get<ScalarFeature>(ctx.scalarFeature()).Add(Number(ctx.NUMBER())));
        }

        public override void ExitScalarSubtract(ScalarSubtractContext ctx)
        {
            Set(ctx, () => Get<ScalarFeature>(ctx.scalarFeature()).Subtract(Number(ctx.NUMBER())));
        }

        public override void ExitBinaryVal(BinaryValContext ctx)
        {
            Set(ctx, () =>
            {
                var feature = Get<BinaryFeature>(ctx.binaryFeature());
                return ctx.sign.Type == PLUS ? feature.PlusValue : feature.MinusValue;
            });
        }

        public override void ExitNullVal(NullValContext ctx)
        {
            Set(ctx, () => Get<Feature>(ctx.feature()).NullValue);
        }

        public override void ExitVariableVal(VariableValContext ctx)
        {
            Set(ctx, () => Get<Feature>(ctx.feature()).VariableValue);
        }

        // a bare feature name is a unary feature's value, or a test that a
        // node feature exists
        public override void ExitBareVal(BareValContext ctx)
        {
            Set(ctx, () =>
            {
                var feature = Get<Feature>(ctx.feature());
                if (feature is NodeFeature node)
                {
                    return node.ExistsValue;
                }
                else if (feature is UnaryFeature unary)
                {
                    return unary.Value;
                }
                throw new FeatureTypeException(feature.Name, "unary or node");
            });
        }

        public override void ExitTierVal(TierValContext ctx)
        {
            Set(ctx, () =>
            {
                Tier tier = ctx.tier?.Type switch
                {
                    SYLLABLE => Tier.Syllable,
                    ONSET => Tier.Onset,
                    NUCLEUS => Tier.Nucleus,
                    CODA => Tier.Coda,
                    _ => throw new TierNameException(Get<string>(ctx.unknownTier)),
                };
                return ctx.nulled != null ? tier.NoAncestorMatcher : tier.AncestorMatcher;
            });
        }

#endregion

#region Parameters

        public override void ExitParamList(ParamListContext ctx)
        {
            Set(ctx, () =>
            {
                var paramList = new ParamList();
                foreach (var param in ctx.param())
                {
                    // a parameter given twice is fatal (an ArgumentException)
                    paramList.Add(Get<string>(param.label()), Get<object>(param.paramVal()));
                }
                return paramList;
            });
        }

        public override void ExitParamVal(ParamValContext ctx)
        {
            Set(ctx, () => Get<object>(ctx.GetChild(0)));
        }

#endregion

#region Strings

        public override void ExitStr(StrContext ctx)
        {
            // quoted strings lose their quotes
            Set(ctx, () => ctx.QSTR() != null ? ctx.QSTR().GetText()[1..^1] : ctx.GetText());
        }

        public override void ExitLabel(LabelContext ctx)
        {
            Set(ctx, () => ctx.GetText());
        }

#endregion
    }
}
