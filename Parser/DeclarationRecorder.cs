using Antlr4.Runtime;
using Antlr4.Runtime.Misc;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using static Phonix.Parse.PhonixParser;

namespace Phonix.Parse
{
    // Describes each declaration of one file in a PhonologyListing, for
    // --dump-json. Its exit methods run after PhonologyBuilder's, so each
    // declaration has been added to the phonology when it's described here;
    // the resolved parts of the description (the symbols a string spells, the
    // values of a feature value group) are the builder's values for the
    // corresponding parse tree nodes. A declaration with an error isn't
    // described: the parse fails anyway.
    internal class DeclarationRecorder : PhonixBaseListener
    {
        private readonly string _file;
        private readonly PhonologyBuilder _builder;
        private readonly PhonologyListing _listing;
        private readonly Phonology _phono;

        public DeclarationRecorder(string file, PhonologyBuilder builder, PhonologyListing listing, Phonology phono)
        {
            _file = file;
            _builder = builder;
            _listing = listing;
            _phono = phono;
        }

#region Declarations

        public override void ExitFeatureDecl(FeatureDeclContext ctx)
        {
            var name = Str(ctx.str());
            if (ctx.exception == null && name != null && _phono.FeatureSet.Has<Feature>(name))
            {
                _listing.FeatureDeclared(_phono.FeatureSet.Get<Feature>(name), _file, ctx.Start.Line);
            }
        }

        public override void ExitSymbolDecl(SymbolDeclContext ctx)
        {
            var label = Str(ctx.str());
            var table = _builder.ValueOf<ParamList>(ctx.paramList())?.ContainsKey("diacritic") == true
                ? _phono.SymbolSet.Diacritics
                : _phono.SymbolSet.BaseSymbols;
            if (ctx.exception == null && label != null && table.TryGetValue(label, out Symbol symbol))
            {
                _listing.SymbolDeclared(symbol, _file, ctx.Start.Line);
            }
        }

        public override void ExitFeatureValueGroupDecl(FeatureValueGroupDeclContext ctx)
        {
            if (ctx.exception != null || _builder.ValueOf<FeatureMatrix>(ctx.matrix()) == null)
            {
                return;
            }
            _listing.AddFeatureValueGroup(new JsonObject
            {
                ["name"] = Str(ctx.str()),
                ["file"] = _file,
                ["line"] = ctx.Start.Line,
                ["written"] = Text(ctx.matrix()),
                ["elements"] = Elements(ctx.matrix().matrixElement()),
            });
        }

        public override void ExitRuleDecl(RuleDeclContext ctx)
        {
            if (!(_listing.TakeDefinedRule() is Rule rule) || ctx.exception != null)
            {
                return;
            }

            var body = ctx.ruleBody();
            var desc = Declaration(ctx, "rule", rule);
            desc["params"] = new JsonObject
            {
                ["direction"] = rule.Direction == Direction.Leftward ? "right-to-left" : "left-to-right",
                ["persist"] = _phono.RuleSet.PersistentRules.Contains(rule),
                ["applicationRate"] = rule.ApplicationRate,
                ["filter"] = Filter(ctx.paramList()),
            };
            desc["match"] = Terms(body.ruleAction().nullableMatchTerm().SelectMany(NullableMatchTerm));
            desc["action"] = Terms(body.ruleAction().actionTerm().SelectMany(ActionTerm));
            desc["context"] = Context(body.context);
            desc["excluded"] = Context(body.excluded);
            _listing.AddRule(rule, desc);
        }

        public override void ExitSyllableDecl(SyllableDeclContext ctx)
        {
            var rule = _listing.TakeDefinedRule();
            if (rule == null || ctx.exception != null)
            {
                return;
            }

            var plist = _builder.ValueOf<ParamList>(ctx.paramList()) ?? new ParamList();
            var desc = Declaration(ctx, "syllable", rule);
            desc["params"] = new JsonObject
            {
                ["onsetRequired"] = plist.ContainsKey("onsetRequired"),
                ["codaRequired"] = plist.ContainsKey("codaRequired"),
                ["nucleusPreference"] = plist.TryGetValue("nucleusPreference", out object pref) ? (string) pref : "neutral",
                ["persist"] = plist.ContainsKey("persist"),
            };
            desc["onsets"] = SyllableTerms(ctx._onsets);
            desc["nuclei"] = SyllableTerms(ctx._nuclei);
            desc["codas"] = SyllableTerms(ctx._codas);
            _listing.AddRule(rule, desc);
        }

        private JsonObject Declaration(ParserRuleContext ctx, string kind, AbstractRule rule)
        {
            return new JsonObject
            {
                ["index"] = _listing.NextRuleIndex,
                ["kind"] = kind,
                ["name"] = rule.Name,
                ["file"] = _file,
                ["line"] = ctx.Start.Line,
                ["written"] = Text(ctx),
            };
        }

        private JsonNode Filter(ParamListContext plist)
        {
            var param = plist?.param().FirstOrDefault(p => Str(p.label()) == "filter");
            var val = param?.paramVal();
            if (val == null)
            {
                return null;
            }
            if (val.matrix() != null)
            {
                return new JsonObject
                {
                    ["written"] = Text(val.matrix()),
                    ["elements"] = Elements(val.matrix().matrixElement()),
                };
            }
            var symbol = _phono.SymbolSet.SplitSymbols(Str(val.str())).Single();
            return new JsonObject
            {
                ["written"] = Text(val.str()),
                ["elements"] = new JsonArray(SymbolElements(symbol).ToArray()),
            };
        }

#endregion

#region Terms

        private static JsonArray Terms(IEnumerable<JsonNode> terms)
        {
            return new JsonArray(terms.ToArray());
        }

        private JsonNode Context(RuleContextContext ctx)
        {
            if (ctx == null)
            {
                return null;
            }
            return new JsonObject
            {
                ["leftBoundary"] = ctx.leftBoundary != null,
                ["left"] = Terms(ctx._left.SelectMany(ContextTerm)),
                ["right"] = Terms(ctx._right.SelectMany(ContextTerm)),
                ["rightBoundary"] = ctx.rightBoundary != null,
            };
        }

        // each list is a sequence of terms, of which some may be optional
        private JsonArray SyllableTerms(IEnumerable<SyllableTermListContext> lists)
        {
            return new JsonArray(lists.Select(list => (JsonNode) Terms(
                list.GetRuleContexts<ParserRuleContext>().SelectMany(term => term is OptionalMatchTermContext opt
                    ? new[] { Group("?", opt) }
                    : MatchTerm((MatchTermContext) term)))).ToArray());
        }

        private IEnumerable<JsonNode> MatchTerm(MatchTermContext ctx)
        {
            if (ctx.matchableMatrix() != null)
            {
                return new[] { Matrix(ctx.matchableMatrix(), ctx.matchableMatrix().matrixElement()) };
            }
            return Symbols(ctx.symbolStr());
        }

        private IEnumerable<JsonNode> NullableMatchTerm(NullableMatchTermContext ctx)
        {
            return ctx.NULL() != null ? new[] { NullTerm() } : MatchTerm(ctx.matchTerm());
        }

        private IEnumerable<JsonNode> ActionTerm(ActionTermContext ctx)
        {
            if (ctx.combinableMatrix() != null)
            {
                return new[] { Matrix(ctx.combinableMatrix(), ctx.combinableMatrix().matrixElement()) };
            }
            if (ctx.symbolStr() != null)
            {
                return Symbols(ctx.symbolStr());
            }
            return new[] { NullTerm() };
        }

        private IEnumerable<JsonNode> ContextTerm(ContextTermContext ctx)
        {
            if (ctx.matchableMatrix() != null)
            {
                return new[] { Matrix(ctx.matchableMatrix(), ctx.matchableMatrix().matrixElement()) };
            }
            if (ctx.symbolStr() != null)
            {
                return Symbols(ctx.symbolStr());
            }
            var multi = ctx.multiTerm();
            string repeat = multi.repeat?.Type switch
            {
                NULL => "*",
                PLUS => "+",
                _ => "?",
            };
            return new[] { Group(repeat, multi.optionalMatchTerm()) };
        }

        private JsonNode Group(string repeat, OptionalMatchTermContext ctx)
        {
            return new JsonObject
            {
                ["type"] = "group",
                ["repeat"] = repeat,
                ["terms"] = Terms(ctx.matchTerm().SelectMany(MatchTerm)),
            };
        }

        private JsonNode Matrix(ParserRuleContext ctx, IEnumerable<MatrixElementContext> elements)
        {
            return new JsonObject
            {
                ["type"] = "matrix",
                ["written"] = Text(ctx),
                ["elements"] = Elements(elements),
            };
        }

        // a string of symbols is a term for each symbol
        private IEnumerable<JsonNode> Symbols(SymbolStrContext ctx)
        {
            return _builder.ValueOf<List<Symbol>>(ctx).Select(symbol => (JsonNode) new JsonObject
            {
                ["type"] = "symbol",
                ["written"] = symbol.Label,
                ["features"] = PhonologyListing.Features(symbol.FeatureMatrix),
            });
        }

        private static JsonNode NullTerm()
        {
            return new JsonObject { ["type"] = "null" };
        }

#endregion

#region Matrix elements

        // The values in a matrix, with feature value groups and symbol macros
        // replaced by their values (marked with the group or symbol)
        private JsonArray Elements(IEnumerable<MatrixElementContext> elements)
        {
            var array = new JsonArray();
            foreach (var element in elements)
            {
                if (element.matrixVal() != null)
                {
                    array.Add(MatrixVal(element.matrixVal()));
                }
                else if (element.featureValueGroup() != null)
                {
                    var name = Str(element.featureValueGroup().str());
                    foreach (var fv in _builder.ValueOf<IEnumerable<FeatureValue>>(element.featureValueGroup()))
                    {
                        var obj = Element(fv.Feature.Name, PhonologyListing.Value(fv));
                        obj["group"] = name;
                        array.Add((JsonNode) obj);
                    }
                }
                else
                {
                    var symbol = _builder.ValueOf<List<Symbol>>(element.symbolMatrix().symbolStr()).Single();
                    foreach (var obj in SymbolElements(symbol))
                    {
                        array.Add((JsonNode) obj);
                    }
                }
            }
            return array;
        }

        private static IEnumerable<JsonObject> SymbolElements(Symbol symbol)
        {
            foreach (var fv in symbol.FeatureMatrix)
            {
                var obj = Element(fv.Feature.Name, PhonologyListing.Value(fv));
                obj["symbol"] = symbol.Label;
                yield return obj;
            }
        }

        private static JsonObject Element(string feature, JsonNode value)
        {
            return new JsonObject { ["feature"] = feature, ["value"] = value };
        }

        private static JsonObject Element(string feature, string op, int value)
        {
            return new JsonObject { ["feature"] = feature, ["op"] = op, ["value"] = value };
        }

        private JsonNode MatrixVal(MatrixValContext ctx)
        {
            switch (ctx.GetChild(0))
            {
                case ScalarValContext val:
                    return Element(Str(val.scalarFeature().str()), Number(val.NUMBER().GetText()));
                case ScalarNotEqualContext cmp:
                    return Element(Str(cmp.scalarFeature().str()), "<>", Number(cmp.NUMBER().GetText()));
                case ScalarLessThanContext cmp:
                    return Element(Str(cmp.scalarFeature().str()), "<", Number(cmp.NUMBER().GetText()));
                case ScalarLessThanOrEqualContext cmp:
                    return Element(Str(cmp.scalarFeature().str()), "<=", Number(cmp.NUMBER().GetText()));
                case ScalarGreaterThanContext cmp:
                    return Element(Str(cmp.scalarFeature().str()), ">", Number(cmp.NUMBER().GetText()));
                case ScalarGreaterThanOrEqualContext cmp:
                    return Element(Str(cmp.scalarFeature().str()), ">=", Number(cmp.NUMBER().GetText()));
                case ScalarAddContext op:
                    return Element(Str(op.scalarFeature().str()), "+", Number(op.NUMBER().GetText()));
                case ScalarSubtractContext op:
                    return Element(Str(op.scalarFeature().str()), "-", Number(op.NUMBER().GetText()));
                case BinaryValContext val:
                    return Element(Str(val.binaryFeature().str()), val.sign.Type == PLUS ? "+" : "-");
                case BareValContext val:
                    return Element(Str(val.feature().str()), "present");
                case NullValContext val:
                    return Element(Str(val.feature().str()), null);
                case VariableValContext val:
                    return Element(Str(val.feature().str()), "$");
                case TierValContext val:
                    return new JsonObject { ["tier"] = val.tier.Text, ["value"] = val.nulled == null ? "present" : null };
                default:
                    throw new System.InvalidOperationException("Unexpected matrix value " + ctx.GetText());
            }
        }

        private static int Number(string text)
        {
            return int.Parse(text);
        }

#endregion

        private string Str(ParserRuleContext ctx)
        {
            return _builder.ValueOf<string>(ctx);
        }

        // the source text of a parse tree node, as written
        private static string Text(ParserRuleContext ctx)
        {
            return ctx.Start.InputStream.GetText(Interval.Of(ctx.Start.StartIndex, ctx.Stop.StopIndex));
        }
    }
}
