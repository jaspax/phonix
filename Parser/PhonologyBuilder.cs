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
    // values of its children, and stores it with Set(). A node whose value
    // couldn't be computed, because of an error in it or in one of its
    // children, has the value null.
    //
    // Error handling follows the original ANTLR3 grammar, whose actions did
    // this work inline, so that the errors reported for a broken file are
    // unchanged:
    // - A PhonixException is reported at the line of the last token read.
    //   The node's value stays null, and the parse goes on.
    // - Once errors have been reported, a NullReferenceException or
    //   ArgumentNullException just means that some value was missing
    //   because of an earlier error, and it's ignored (see Run).
    // - A rule that failed to parse (ctx.exception != null) gets no value,
    //   except for rules that build a list, which keep what they had read
    //   up to the error.
    // - A failed element ends the list it's in (AbortParentIfFailed).
    // - Any other exception is fatal and ends the parse.
    internal class PhonologyBuilder : PhonixBaseListener
    {
        private readonly PhonixParser _parser;
        private readonly Phonology _phono;
        private readonly PhonixErrorStrategy _errors;

        private readonly Dictionary<IParseTree, object> _values = new Dictionary<IParseTree, object>();

        // feature value groups are local to the file that declares them
        private readonly Dictionary<string, IEnumerable<FeatureValue>> _featureValueGroups =
            new Dictionary<string, IEnumerable<FeatureValue>>();

        public PhonologyBuilder(PhonixParser parser, Phonology phono, PhonixErrorStrategy errors)
        {
            _parser = parser;
            _phono = phono;
            _errors = errors;
        }

#region Values and errors

        private T Get<T>(IParseTree node) where T : class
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
                Report(ex);
            }
            catch (Exception ex) when (_errors.HasErrors && (ex is NullReferenceException || ex is ArgumentNullException))
            {
                // a value is missing because of an error that's already been reported
            }
        }

        private void Report(PhonixException ex)
        {
            _errors.ReportError(_parser.TokenStream.LT(-1).Line, ex.Message);
        }

        // The original grammar built lists by adding each element as it was
        // parsed, which failed when the element had failed: the rest of the
        // list's rule was skipped, and its remaining input was left for the
        // enclosing rules to make sense of (usually reporting it as unexpected).
        private void AbortParentIfFailed(ParserRuleContext element)
        {
            if (Get<object>(element) == null)
            {
                _errors.AbortRule(_parser, (ParserRuleContext) element.Parent);
            }
        }

#endregion

#region Declarations

        public override void ExitImportDecl(ImportDeclContext ctx)
        {
            if (ctx.exception == null)
            {
                Run(() => _parser.ParseImport(Get<string>(ctx.str()), _phono));
            }
        }

        public override void ExitFeatureDecl(FeatureDeclContext ctx)
        {
            if (ctx.exception == null)
            {
                Run(() => _phono.FeatureSet.Add(Util.MakeFeature(Get<string>(ctx.str()), Get<ParamList>(ctx.paramList()), _phono)));
            }
        }

        public override void ExitFeatureValueGroupDecl(FeatureValueGroupDeclContext ctx)
        {
            if (ctx.exception == null)
            {
                Run(() => _featureValueGroups[Get<string>(ctx.str())] = Get<FeatureMatrix>(ctx.matrix()));
            }
        }

        public override void ExitSymbolDecl(SymbolDeclContext ctx)
        {
            if (ctx.exception == null)
            {
                Run(() => Util.MakeAndAddSymbol(Get<string>(ctx.str()), Get<FeatureMatrix>(ctx.matrix()), Get<ParamList>(ctx.paramList()), _phono.SymbolSet));
            }
        }

        public override void ExitRuleDecl(RuleDeclContext ctx)
        {
            var body = Get<RuleBody>(ctx.ruleBody());
            if (ctx.exception == null && body != null)
            {
                Run(() => Util.MakeAndAddRule(Get<string>(ctx.str()), body.Action, body.Context, body.Excluded, Get<ParamList>(ctx.paramList()), _phono.RuleSet, _phono.SymbolSet));
            }
        }

        public override void ExitSyllableDecl(SyllableDeclContext ctx)
        {
            if (ctx.exception == null)
            {
                var syll = new SyllableBuilder();
                Run(() =>
                {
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

        // a symbol string that can't be split into symbols is an empty list
        public override void ExitSymbolStr(SymbolStrContext ctx)
        {
            _values[ctx] = new List<Symbol>();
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
            _values[ctx] = new RuleBody
            {
                Action = Get<List<IRuleSegment>>(ctx.ruleAction()),
                Context = Get<RuleContext>(ctx.context),
                Excluded = Get<RuleContext>(ctx.excluded),
            };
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

            if (ctx.Parent is OptionalMatchTermContext || ctx.Parent is SyllableTermListContext)
            {
                AbortParentIfFailed(ctx);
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
            AbortParentIfFailed(ctx);
        }

        public override void ExitOptionalMatchTerm(OptionalMatchTermContext ctx)
        {
            _values[ctx] = ElementsBeforeFailure<IMatrixMatcher>(ctx.matchTerm());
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
            AbortParentIfFailed(ctx);
        }

        public override void ExitRuleContext(RuleContextContext ctx)
        {
            var context = new RuleContext();
            if (ctx.leftBoundary != null)
            {
                context.Left.Add(WordBoundary.Left);
            }
            foreach (var term in ctx._left)
            {
                context.Left.AddRange(Get<IEnumerable<IRuleSegment>>(term));
            }
            foreach (var term in ctx._right)
            {
                context.Right.AddRange(Get<IEnumerable<IRuleSegment>>(term));
            }
            if (ctx.rightBoundary != null)
            {
                context.Right.Add(WordBoundary.Right);
            }
            _values[ctx] = context;
        }

        // a context term that fails is an empty list
        public override void ExitContextTerm(ContextTermContext ctx)
        {
            _values[ctx] = new List<IRuleSegment>();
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
            Run(() =>
            {
                var inner = Get<List<IMatrixMatcher>>(ctx.optionalMatchTerm()).ConvertAll<IRuleSegment>(term => new ContextSegment(term));
                _values[ctx] = ctx.repeat?.Type switch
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
            var sequences = new List<List<IMatrixMatcher>> { new List<IMatrixMatcher>() };
            foreach (var child in ctx.GetRuleContexts<ParserRuleContext>())
            {
                if (child is OptionalMatchTermContext)
                {
                    var optional = Get<List<IMatrixMatcher>>(child);
                    var withOptional = sequences.ConvertAll(seq => seq.Concat(optional).ToList());
                    sequences.AddRange(withOptional);
                }
                else
                {
                    var terms = Get<IEnumerable<IMatrixMatcher>>(child);
                    if (terms == null)
                    {
                        break;
                    }
                    sequences.ForEach(seq => seq.AddRange(terms));
                }
            }
            _values[ctx] = sequences;
        }

#endregion

#region Feature matrices

        public override void ExitMatrix(MatrixContext ctx)
        {
            var values = ElementsBeforeFailure<object>(ctx.matrixElement());
            Set(ctx, () => SemanticContext.FeatureMatrix(values));
        }

        public override void ExitMatchableMatrix(MatchableMatrixContext ctx)
        {
            var values = ElementsBeforeFailure<object>(ctx.matrixElement());
            Set(ctx, () => SemanticContext.MatchableMatrix(values));
        }

        public override void ExitCombinableMatrix(CombinableMatrixContext ctx)
        {
            var values = ElementsBeforeFailure<object>(ctx.matrixElement());
            Set(ctx, () => SemanticContext.CombinableMatrix(values));
        }

        private List<T> ElementsBeforeFailure<T>(IEnumerable<ParserRuleContext> elements)
        {
            var list = new List<T>();
            foreach (var element in elements)
            {
                var values = Get<IEnumerable<T>>(element);
                if (values == null)
                {
                    break;
                }
                list.AddRange(values);
            }
            return list;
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
            AbortParentIfFailed(ctx);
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

        // The tier's value is set as soon as its name is read, so it's kept
        // even if the closing '>' is missing. An unknown tier name is reported
        // at once (see ExitStr).
        public override void ExitTierVal(TierValContext ctx)
        {
            if (ctx.tier != null)
            {
                Tier tier = ctx.tier.Type switch
                {
                    SYLLABLE => Tier.Syllable,
                    ONSET => Tier.Onset,
                    NUCLEUS => Tier.Nucleus,
                    _ => Tier.Coda,
                };
                _values[ctx] = ctx.nulled != null ? tier.NoAncestorMatcher : tier.AncestorMatcher;
            }
        }

#endregion

#region Parameters

        public override void EnterParamList(ParamListContext ctx)
        {
            _values[ctx] = new ParamList();
        }

        // Each parameter is added to the list as soon as it's read. A
        // parameter given twice is fatal (an ArgumentException).
        public override void ExitParam(ParamContext ctx)
        {
            if (ctx.exception == null)
            {
                var paramList = Get<ParamList>(ctx.Parent);
                Run(() => paramList.Add(Get<string>(ctx.label()), Get<object>(ctx.paramVal())));
            }
        }

        public override void ExitParamVal(ParamValContext ctx)
        {
            Set(ctx, () => Get<object>(ctx.GetChild(0)));
        }

#endregion

#region Strings

        public override void ExitStr(StrContext ctx)
        {
            if (ctx.exception != null)
            {
                return;
            }

            // quoted strings lose their quotes
            string text = ctx.QSTR() != null ? ctx.QSTR().GetText()[1..^1] : ctx.GetText();
            _values[ctx] = text;

            if (ctx.Parent is TierValContext tierVal)
            {
                Report(new TierNameException(text));
                _errors.AbortRule(_parser, tierVal);
            }
        }

        public override void ExitLabel(LabelContext ctx)
        {
            Set(ctx, () => ctx.GetText());
        }

#endregion
    }
}
