using Antlr4.Runtime;
using Antlr4.Runtime.Misc;
using Antlr4.Runtime.Tree;
using System;
using System.Collections.Generic;
using System.Linq;
using static Phonix.Parse.PhonixParser;

namespace Phonix.Parse
{
    // Words a syntax error in plain terms: what the parser expected, and what
    // it found instead. For example:
    //
    //     Expected '=>', but found '/'
    //     Expected ']' to close the '[' at line 3, column 8, but found '=>'
    //     Expected a declaration (import, feature, symbol, rule or syllable),
    //         but found 'rul'. Did you mean 'rule'?
    internal static class SyntaxErrorMessage
    {
        private static readonly (int Open, int Close)[] Brackets =
        {
            (LBRACE, RBRACE), (LPAREN, RPAREN), (LANGLE, RANGLE),
        };

        private static readonly int[] DeclarationKeywords = { IMPORT, FEATURE, SYMBOL, RULE, SYLLABLE };

        // `found` is the token where the error was found, and `e` the error
        // (or null). The parser is still in the rule where the error was found.
        public static string For(Parser parser, IToken found, RecognitionException e)
        {
            IntervalSet expected = ExpectedTokens(parser, e);

            string message;
            IToken opening = UnclosedBracket(parser.Context, expected);
            if (opening != null)
            {
                message = String.Format("Expected {0} to close the '{1}' at line {2}, column {3}, but found {4}",
                        Name(parser, Brackets.First(b => b.Open == opening.Type).Close),
                        opening.Text, opening.Line, opening.Column + 1, Describe(found));
            }
            else
            {
                message = String.Format("Expected {0}, but found {1}", DescribeExpected(parser, expected), Describe(found));
            }

            string keyword = SimilarKeyword(parser, found, expected);
            if (keyword != null)
            {
                message += String.Format(". Did you mean {0}?", keyword);
            }
            else if (IsKeyword(parser, found.Type) && (parser.Context is StrContext || parser.Context is PhonixDeclContext))
            {
                message += String.Format(". To use {0} as a name, put it in quotes", Describe(found));
            }
            return message;
        }

        // The tokens that could have come next. When the parser can't choose
        // between alternatives (e.g. `sc=` followed by something other than a
        // number), these are the tokens that would have let some alternative
        // continue at the point where they all failed.
        private static IntervalSet ExpectedTokens(Parser parser, RecognitionException e)
        {
            if (e is NoViableAltException noViableAlt && noViableAlt.StartToken != noViableAlt.OffendingToken
                    && noViableAlt.DeadEndConfigs != null)
            {
                var expected = new IntervalSet();
                foreach (var config in noViableAlt.DeadEndConfigs.configs)
                {
                    expected.AddAll(parser.Atn.NextTokens(config.state));
                }
                expected.Remove(TokenConstants.EPSILON);
                if (expected.Count > 0)
                {
                    return expected;
                }
            }
            return parser.GetExpectedTokens();
        }

        // If a closing bracket is expected, the opening bracket it would close,
        // which is in the rule being parsed
        private static IToken UnclosedBracket(ParserRuleContext ctx, IntervalSet expected)
        {
            foreach (var (open, close) in Brackets)
            {
                ITerminalNode node = ctx.GetToken(open, 0);
                if (expected.Contains(close) && node != null)
                {
                    return node.Symbol;
                }
            }
            return null;
        }

        private static string Describe(IToken token)
        {
            if (token.Type == TokenConstants.EOF)
            {
                return "the end of the file";
            }

            string text = token.Text.Replace("\r", "").Replace("\n", "\\n").Replace("\t", "\\t");
            if (text.Length > 30)
            {
                text = text.Substring(0, 27) + "...";
            }
            return "'" + text + "'";
        }

        private static string DescribeExpected(Parser parser, IntervalSet expected)
        {
            var words = new List<string>();
            var tokens = expected.ToList().ToList();

            // between declarations
            if (DeclarationKeywords.All(tokens.Contains))
            {
                words.Add("a declaration (import, feature, symbol, rule or syllable)");
                tokens.RemoveAll(t => DeclarationKeywords.Contains(t) || t == TokenConstants.EOF);
            }

            foreach (int token in tokens)
            {
                switch (token)
                {
                    case STR: case QSTR: case LABEL: case NUMBER:
                        break;
                    case TokenConstants.EOF:
                        words.Add("the end of the file");
                        break;
                    default:
                        words.Add(Name(parser, token));
                        break;
                }
            }

            if (tokens.Contains(STR) || tokens.Contains(QSTR))
            {
                words.Add(StringDescription(parser.Context));
            }
            else if (tokens.Contains(LABEL))
            {
                words.Add("a parameter name");
            }
            else if (tokens.Contains(NUMBER))
            {
                words.Add("a number");
            }

            if (words.Count <= 1)
            {
                return words.FirstOrDefault() ?? "something else";
            }
            return String.Join(", ", words.Take(words.Count - 1)) + " or " + words.Last();
        }

        // a keyword or punctuation, e.g. "'rule'" or "'=>'"
        private static string Name(Parser parser, int token)
        {
            return parser.Vocabulary.GetLiteralName(token);
        }

        // What a string means in the rule being parsed
        private static string StringDescription(ParserRuleContext ctx)
        {
            if (ctx is StrContext)
            {
                ctx = (ParserRuleContext) ctx.Parent;
            }

            switch (ctx)
            {
                case ImportDeclContext _:
                    return "a file name";
                case FeatureDeclContext _:
                case FeatureContext _:
                case BinaryFeatureContext _:
                case ScalarFeatureContext _:
                case MatrixValContext _:
                    return "a feature name";
                case FeatureValueGroupDeclContext _:
                case FeatureValueGroupContext _:
                    return "a feature value group name";
                case RuleDeclContext _:
                    return "a rule name";
                case SymbolDeclContext _:
                case SymbolStrContext _:
                case MatchTermContext _:
                case NullableMatchTermContext _:
                case ActionTermContext _:
                case ContextTermContext _:
                case SyllableTermListContext _:
                    return "a symbol";
                // only `feature` is followed by a choice: a name or a '['
                case PhonixDeclContext _:
                    return "a feature name";
                default:
                    return "a string";
            }
        }

        // A keyword that a mistyped word was probably meant to be, or null
        private static string SimilarKeyword(Parser parser, IToken found, IntervalSet expected)
        {
            if (found.Type != STR && found.Type != LABEL)
            {
                return null;
            }

            string word = found.Text.ToLowerInvariant();
            return expected.ToList()
                .Where(token => IsKeyword(parser, token))
                .Select(token => Name(parser, token))
                .Select(name => (name, distance: EditDistance(word, name.Trim('\''))))
                .Where(k => k.distance <= 2)
                .OrderBy(k => k.distance)
                .Select(k => k.name)
                .FirstOrDefault();
        }

        private static bool IsKeyword(Parser parser, int token)
        {
            string name = Name(parser, token);
            return name != null && Char.IsLetter(name[1]);
        }

        // The number of single-letter insertions, deletions and substitutions
        // that turn one word into the other
        private static int EditDistance(string a, string b)
        {
            var row = Enumerable.Range(0, b.Length + 1).ToArray();
            for (int i = 1; i <= a.Length; i++)
            {
                int diagonal = row[0];
                row[0] = i;
                for (int j = 1; j <= b.Length; j++)
                {
                    int above = row[j];
                    row[j] = Math.Min(Math.Min(row[j] + 1, row[j - 1] + 1), diagonal + (a[i - 1] == b[j - 1] ? 0 : 1));
                    diagonal = above;
                }
            }
            return row[b.Length];
        }
    }
}
