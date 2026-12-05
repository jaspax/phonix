using System;
using System.Collections.Generic;
using System.Linq;
using Pidgin;
using static Pidgin.Parser;
using static Phonix.Parse.Decision;
using static Phonix.Parse.TokenType;

namespace Phonix.Parse
{
    // The grammar of a phonix file, as Pidgin parsers over the tokens from
    // PhonixLexer. One instance parses one file into a Phonology.
    //
    // The parsers build the Phonology as they go, as the old ANTLR3 grammar
    // did, rather than producing a syntax tree: the error messages for an
    // erroneous file depend on exactly when each part of the model is built
    // (see Recognizer), and we keep them unchanged. The model-building logic
    // lives in ordinary methods here and in Util.
    //
    // Each rule is commented with its definition in the old grammar's
    // notation. Rule names are the old grammar's, and a FollowedBy(...) on an
    // invocation lists the tokens that may follow it there, for error recovery.
    internal sealed class PhonixGrammar
    {
        private readonly Recognizer R;
        private readonly Phonology _phono;
        private readonly Action<string> _import;

        // feature value groups (`feature [name] [...]`) are local to the file
        private readonly Dictionary<string, IEnumerable<FeatureValue>> _featureValueGroups =
            new Dictionary<string, IEnumerable<FeatureValue>>();

        // the whole file
        public readonly GrammarRule<Unit> parseRoot;

        // strings
        private readonly GrammarRule<string> str;
        private readonly GrammarRule<string> label;

        // features
        private readonly GrammarRule<Feature> feature;
        private readonly GrammarRule<BinaryFeature> binaryFeature;
        private readonly GrammarRule<ScalarFeature> scalarFeature;

        // feature matrices and their values
        private readonly GrammarRule<FeatureValue> scalarVal;
        private readonly GrammarRule<IMatchable> scalarCmp;
        private readonly GrammarRule<ICombinable> scalarOp;
        private readonly GrammarRule<FeatureValue> binaryVal;
        private readonly GrammarRule<IFeatureValue> nullVal;
        private readonly GrammarRule<IFeatureValue> variableVal;
        private readonly GrammarRule<IMatchable> bareVal;
        private readonly GrammarRule<IMatchable> tierVal;
        private readonly GrammarRule<object> matrixVal;
        private readonly GrammarRule<IEnumerable<FeatureValue>> featureValueGroup;
        private readonly GrammarRule<FeatureMatrix> symbolMatrix;
        private readonly GrammarRule<IEnumerable<object>> matrixElement;
        private readonly GrammarRule<FeatureMatrix> matrix;
        private readonly GrammarRule<IEnumerable<IMatchable>> matchableMatrix;
        private readonly GrammarRule<IEnumerable<ICombinable>> combinableMatrix;

        // parameter lists
        private readonly GrammarRule<object> paramVal;
        private readonly GrammarRule<Param> param;
        private readonly GrammarRule<ParamList> paramList;

        // rules
        private readonly GrammarRule<List<Symbol>> symbolStr;
        private readonly GrammarRule<IEnumerable<IMatrixMatcher>> matchTerm;
        private readonly GrammarRule<IEnumerable<IMatrixMatcher>> nullableMatchTerm;
        private readonly GrammarRule<IEnumerable<IMatrixMatcher>> optionalMatchTerm;
        private readonly GrammarRule<IEnumerable<IMatrixCombiner>> actionTerm;
        private readonly GrammarRule<List<IRuleSegment>> ruleAction;
        private readonly GrammarRule<MultiSegment> multiTerm;
        private readonly GrammarRule<IEnumerable<IRuleSegment>> contextTerm;
        private readonly GrammarRule<RuleContext> ruleContext;
        private readonly GrammarRule<RuleParts> rule;

        // syllables
        private readonly GrammarRule<List<List<IMatrixMatcher>>> syllableTermList;

        // declarations
        private readonly GrammarRule<Unit> importDecl;
        private readonly GrammarRule<Feature> featureDecl;
        private readonly GrammarRule<Unit> featureValueGroupDecl;
        private readonly GrammarRule<Unit> symbolDecl;
        private readonly GrammarRule<Unit> ruleDecl;
        private readonly GrammarRule<Unit> syllableDecl;
        private readonly GrammarRule<Unit> phonixDecl;

        private static readonly TokenSet StrTokens = TokenSet.Of(NUMBER, LABEL, STR, QSTR);
        private static readonly TokenSet DeclTokens = TokenSet.Of(IMPORT, FEATURE, SYMBOL, RULE, SYLLABLE);

        private static Parser<Token, Token> Tok(TokenType type)
        {
            return Parser<Token>.Token(t => t.Type == type);
        }

        public sealed record Param(string Name, object Value);

        public sealed record RuleParts(List<IRuleSegment> Action, RuleContext Context, RuleContext Excluded);

        public PhonixGrammar(Recognizer recognizer, Phonology phono, Action<string> import)
        {
            R = recognizer;
            _phono = phono;
            _import = import;

            // The rules are defined bottom-up: each uses only rules defined
            // before it (the grammar has no recursion).

            /* Strings */

            // str: STR | QSTR | LABEL | NUMBER
            str = R.Rule("str", StrTokens, OneOf(
                Tok(STR).Select(t => t.Text),
                Tok(QSTR).Select(t => t.Text.Substring(1, t.Text.Length - 2)),
                Tok(LABEL).Select(t => t.Text),
                Tok(NUMBER).Select(t => t.Text)));

            // label: LABEL | NUMBER
            label = R.Rule("label", TokenSet.Of(LABEL, NUMBER),
                OneOf(Tok(LABEL), Tok(NUMBER)).Select(t => t.Text));

            // symbolStr: str  (split into symbols)
            symbolStr = R.Rule("symbolStr", StrTokens,
                from _ in R.Partial(() => new List<Symbol>())
                from s in str
                select _phono.SymbolSet.SplitSymbols(s));

            /* Features */

            // feature: str  (the feature of that name; likewise for its subtypes)
            feature = FeatureRef<Feature>("feature");
            binaryFeature = FeatureRef<BinaryFeature>("binaryFeature");
            scalarFeature = FeatureRef<ScalarFeature>("scalarFeature");

            /* Feature values */

            // scalarVal: scalarFeature EQ NUMBER
            scalarVal = R.Rule("scalarVal", StrTokens,
                from f in scalarFeature.FollowedBy(EQ)
                from n in Tok(EQ).Then(Tok(NUMBER))
                select f.Value(Int32.Parse(n.Text)));

            // scalarCmp: scalarFeature (LANGLE RANGLE | LANGLE | LANGLE EQ | RANGLE | RANGLE EQ) NUMBER
            scalarCmp = R.Rule("scalarCmp", StrTokens, Decide(PredictScalarCmp,
                ScalarCmp(LANGLE, Tok(LANGLE).Then(Tok(RANGLE)), (f, n) => f.NotEqual(n)),
                ScalarCmp(LANGLE, Tok(LANGLE), (f, n) => f.LessThan(n)),
                ScalarCmp(LANGLE, Tok(LANGLE).Then(Tok(EQ)), (f, n) => f.LessThanOrEqual(n)),
                ScalarCmp(RANGLE, Tok(RANGLE), (f, n) => f.GreaterThan(n)),
                ScalarCmp(RANGLE, Tok(RANGLE).Then(Tok(EQ)), (f, n) => f.GreaterThanOrEqual(n))));

            // scalarOp: scalarFeature EQ (PLUS | MINUS) NUMBER
            scalarOp = R.Rule("scalarOp", StrTokens,
                from f in scalarFeature.FollowedBy(EQ)
                from op in Tok(EQ).Then(OneOf(Tok(PLUS), Tok(MINUS)))
                from n in Tok(NUMBER)
                select op.Type == PLUS ? f.Add(Int32.Parse(n.Text)) : f.Subtract(Int32.Parse(n.Text)));

            // binaryVal: PLUS binaryFeature | MINUS binaryFeature
            binaryVal = R.Rule("binaryVal", TokenSet.Of(PLUS, MINUS), OneOf(
                Tok(PLUS).Then(binaryFeature).Select(f => f.PlusValue),
                Tok(MINUS).Then(binaryFeature).Select(f => f.MinusValue)));

            // nullVal: NULL feature
            nullVal = R.Rule("nullVal", TokenSet.Of(NULL),
                Tok(NULL).Then(feature).Select(f => f.NullValue));

            // variableVal: BOUNDARY feature
            variableVal = R.Rule("variableVal", TokenSet.Of(BOUNDARY),
                Tok(BOUNDARY).Then(feature).Select(f => f.VariableValue));

            // bareVal: feature  (a unary feature, or a node feature's existence)
            bareVal = R.Rule("bareVal", StrTokens,
                feature.Select(BareValue));

            // tierVal: LANGLE NULL? (SYLLABLE | ONSET | NUCLEUS | CODA | str) RANGLE
            tierVal = R.Rule("tierVal", TokenSet.Of(LANGLE),
                from nulled in Tok(LANGLE).Then(Opt(Tok(NULL))).Select(t => t != null)
                from tier in OneOf(
                    Tok(SYLLABLE).ThenReturn(Tier.Syllable),
                    Tok(ONSET).ThenReturn(Tier.Onset),
                    Tok(NUCLEUS).ThenReturn(Tier.Nucleus),
                    Tok(CODA).ThenReturn(Tier.Coda),
                    Alt<string, Tier>(str.FollowedBy(RANGLE), name => throw new TierNameException(name)))
                from matcher in R.Partial(() => nulled ? tier.NoAncestorMatcher : tier.AncestorMatcher)
                from _ in Tok(RANGLE)
                select matcher);

            // matrixVal: scalarVal | scalarCmp | scalarOp | binaryVal | bareVal | nullVal | variableVal | tierVal
            matrixVal = R.Rule("matrixVal", TokenSet.Of(PLUS, MINUS, NULL, LANGLE, BOUNDARY) | StrTokens,
                Decide(PredictMatrixVal,
                    scalarVal.Select(v => (object) v),
                    scalarCmp.Select(v => (object) v),
                    scalarOp.Select(v => (object) v),
                    binaryVal.Select(v => (object) v),
                    bareVal.Select(v => (object) v),
                    nullVal.Select(v => (object) v),
                    variableVal.Select(v => (object) v),
                    tierVal.Select(v => (object) v)));

            /* Feature matrices */

            // featureValueGroup: LBRACE str RBRACE
            featureValueGroup = R.Rule("featureValueGroup", TokenSet.Of(LBRACE),
                from name in Tok(LBRACE).Then(str.FollowedBy(RBRACE))
                from _ in Tok(RBRACE)
                select GetFeatureValueGroup(name));

            // symbolMatrix: LPAREN symbolStr RPAREN
            symbolMatrix = R.Rule("symbolMatrix", TokenSet.Of(LPAREN),
                from symbols in Tok(LPAREN).Then(symbolStr.FollowedBy(RPAREN))
                from _ in Tok(RPAREN)
                select GetSingleSymbol(symbols));

            // matrixElement: matrixVal | featureValueGroup | symbolMatrix
            matrixElement = R.Rule("matrixElement", matrixVal.First | LBRACE | LPAREN, OneOf(
                Alt(matrixVal, v => (IEnumerable<object>) new object[] { v }),
                Alt(featureValueGroup, values => values.OfType<object>()),
                Alt(symbolMatrix, values => values.OfType<object>())));

            // matrix: LBRACE matrixElement* RBRACE  (likewise matchableMatrix and
            // combinableMatrix, which allow other kinds of values)
            matrix = MatrixRule("matrix", SemanticContext.FeatureMatrix);
            matchableMatrix = MatrixRule("matchableMatrix", SemanticContext.MatchableMatrix);
            combinableMatrix = MatrixRule("combinableMatrix", SemanticContext.CombinableMatrix);

            /* Parameters */

            // paramVal: str | matrix
            paramVal = R.Rule("paramVal", StrTokens | LBRACE, OneOf(
                Alt(str, s => (object) s),
                Alt(matrix, m => (object) m)));

            // param: label (EQ paramVal)?
            param = R.Rule("param", TokenSet.Of(LABEL, NUMBER),
                from name in label.FollowedBy(EQ)
                from value in Opt(Tok(EQ).Then(paramVal))
                select new Param(name, value));

            // paramList: LPAREN param* RPAREN
            paramList = R.Rule("paramList", TokenSet.Of(LPAREN),
                from list in R.Partial(() => new ParamList())
                from _ in Tok(LPAREN)
                    .Then(Star(param.FollowedBy(RPAREN, NUMBER, LABEL), p => list.Add(p.Name, p.Value)))
                    .Then(Tok(RPAREN))
                select list);

            /* Rules */

            // matchTerm: matchableMatrix | symbolStr
            matchTerm = R.Rule("matchTerm", StrTokens | LBRACE, OneOf(
                Alt(matchableMatrix, m => (IEnumerable<IMatrixMatcher>) new IMatrixMatcher[] { new MatrixMatcher(m) }),
                Alt(symbolStr, symbols => (IEnumerable<IMatrixMatcher>) symbols.ConvertAll<IMatrixMatcher>(s => s))));

            // nullableMatchTerm: matchTerm | NULL
            nullableMatchTerm = R.Rule("nullableMatchTerm", matchTerm.First | NULL, OneOf(
                When(matchTerm),
                Tok(NULL).Select(_ => (IEnumerable<IMatrixMatcher>) new IMatrixMatcher[] { null })));

            // optionalMatchTerm: LPAREN matchTerm+ RPAREN
            optionalMatchTerm = R.Rule("optionalMatchTerm", TokenSet.Of(LPAREN),
                from terms in R.Partial(() => new List<IMatrixMatcher>())
                from _ in Tok(LPAREN)
                    .Then(Plus(matchTerm.FollowedBy(LBRACE, RPAREN, NUMBER, LABEL, STR, QSTR), terms.AddRange))
                    .Then(Tok(RPAREN))
                select (IEnumerable<IMatrixMatcher>) terms);

            // actionTerm: combinableMatrix | symbolStr | NULL
            actionTerm = R.Rule("actionTerm", StrTokens | LBRACE | NULL, OneOf(
                Alt(combinableMatrix, m => (IEnumerable<IMatrixCombiner>) new IMatrixCombiner[] { new MatrixCombiner(m) }),
                Alt(symbolStr, symbols => (IEnumerable<IMatrixCombiner>) symbols.ConvertAll<IMatrixCombiner>(s => s)),
                Tok(NULL).Select(_ => (IEnumerable<IMatrixCombiner>) new IMatrixCombiner[] { null })));

            // ruleAction: nullableMatchTerm+ ARROW actionTerm+
            ruleAction = R.Rule("ruleAction", nullableMatchTerm.First,
                from left in Recognizer.New(() => new List<IMatrixMatcher>())
                from right in Recognizer.New(() => new List<IMatrixCombiner>())
                from _ in Plus(nullableMatchTerm.FollowedBy(NULL, LBRACE, LPAREN, ARROW, NUMBER, LABEL, STR, QSTR), left.AddRange)
                    .Then(Tok(ARROW))
                    .Then(Plus(actionTerm.FollowedBy(NULL, LBRACE, NUMBER, LABEL, STR, QSTR), right.AddRange))
                select Util.MakeRuleAction(left, right));

            // multiTerm: optionalMatchTerm (NULL | PLUS)?
            multiTerm = R.Rule("multiTerm", TokenSet.Of(LPAREN),
                from terms in optionalMatchTerm.FollowedBy(PLUS, NULL)
                from repeat in Opt(OneOf(Tok(NULL), Tok(PLUS)))
                select MakeMultiSegment(terms, repeat));

            // contextTerm: matchableMatrix | symbolStr | multiTerm
            contextTerm = R.Rule("contextTerm", StrTokens | LBRACE | LPAREN,
                from _ in R.Partial<IEnumerable<IRuleSegment>>(() => new List<IRuleSegment>())
                from segments in OneOf(
                    Alt(matchableMatrix, m => (IEnumerable<IRuleSegment>) new IRuleSegment[] { new ContextSegment(new MatrixMatcher(m)) }),
                    Alt(symbolStr, symbols => (IEnumerable<IRuleSegment>) symbols.ConvertAll<IRuleSegment>(s => new ContextSegment(s))),
                    Alt(multiTerm, m => (IEnumerable<IRuleSegment>) new IRuleSegment[] { m }))
                select segments);

            // ruleContext: BOUNDARY? contextTerm* UNDERSCORE contextTerm* BOUNDARY?
            ruleContext = R.Rule("ruleContext", StrTokens | LBRACE | LPAREN | UNDERSCORE | BOUNDARY,
                from context in R.Partial(() => new RuleContext())
                from _ in Opt(Tok(BOUNDARY).Do(b => context.Left.Add(WordBoundary.Left)))
                    .Then(Star(contextTerm.FollowedBy(LBRACE, LPAREN, UNDERSCORE, NUMBER, LABEL, STR, QSTR), context.Left.AddRange))
                    .Then(Tok(UNDERSCORE))
                    .Then(Star(contextTerm.FollowedBy(LBRACE, LPAREN, BOUNDARY, NUMBER, LABEL, STR, QSTR), context.Right.AddRange))
                    .Then(Opt(Tok(BOUNDARY).Do(b => context.Right.Add(WordBoundary.Right))))
                select context);

            // rule: ruleAction (SLASH (ruleContext SLASH?)? (SLASH ruleContext)?)?
            //
            // The SLASH after the context is only taken if the exclusion follows
            // it (`a => b / _ c // d _`) or the rule ends there (`... / _ c /`).
            Prediction endOfContext = la => LA(la, 1) == SLASH
                && (LA(la, 2) == EOF || DeclTokens.Contains(LA(la, 2)) || LA(la, 2) == SLASH);
            rule = R.Rule("rule", ruleAction.First,
                from action in ruleAction.FollowedBy(SLASH)
                from contexts in Opt(
                    from context in Tok(SLASH).Then(Opt(When(ruleContext.FollowedBy(SLASH)).Before(Opt(When(endOfContext, Tok(SLASH))))))
                    from excluded in Opt(Tok(SLASH).Then(ruleContext))
                    select (context, excluded))
                select new RuleParts(action, contexts.context, contexts.excluded));

            /* Syllables */

            // syllableTermList: (matchTerm | optionalMatchTerm)+
            //
            // Returns every sequence of terms the list can match, with or
            // without each optional term.
            syllableTermList = R.Rule("syllableTermList", StrTokens | LBRACE | LPAREN,
                from lists in R.Partial(() => new List<List<IMatrixMatcher>> { new List<IMatrixMatcher>() })
                from _ in Plus(OneOf(
                    Alt(matchTerm.FollowedBy(LBRACE, LPAREN, NUMBER, LABEL, STR, QSTR),
                        term => Run(() => lists.ForEach(list => list.AddRange(term)))),
                    Alt(optionalMatchTerm.FollowedBy(LBRACE, LPAREN, NUMBER, LABEL, STR, QSTR),
                        term => Run(() => AddOptionalTerm(lists, term)))))
                select lists);

            /* Declarations */

            // importDecl: IMPORT str
            importDecl = R.Rule("importDecl", TokenSet.Of(IMPORT),
                from file in Tok(IMPORT).Then(str)
                select Run(() => _import(file)));

            // featureDecl: FEATURE str paramList?
            featureDecl = R.Rule("featureDecl", TokenSet.Of(FEATURE),
                from name in Tok(FEATURE).Then(str.FollowedBy(LPAREN))
                from plist in Opt(paramList)
                select Util.MakeFeature(name, plist, _phono))
                .PredictedBy(la => LA(la, 1) == FEATURE && StrTokens.Contains(LA(la, 2)));

            // featureValueGroupDecl: FEATURE LBRACE str RBRACE matrix
            featureValueGroupDecl = R.Rule("featureValueGroupDecl", TokenSet.Of(FEATURE),
                from name in Tok(FEATURE).Then(Tok(LBRACE)).Then(str.FollowedBy(RBRACE))
                from m in Tok(RBRACE).Then(matrix)
                select Run(() => _featureValueGroups[name] = m))
                .PredictedBy(la => LA(la, 1) == FEATURE && LA(la, 2) == LBRACE);

            // symbolDecl: SYMBOL str paramList? matrix
            symbolDecl = R.Rule("symbolDecl", TokenSet.Of(SYMBOL),
                from name in Tok(SYMBOL).Then(str.FollowedBy(LBRACE, LPAREN))
                from plist in Opt(paramList.FollowedBy(LBRACE))
                from m in matrix
                select Run(() => Util.MakeAndAddSymbol(name, m, plist, _phono.SymbolSet)));

            // ruleDecl: RULE str paramList? rule
            ruleDecl = R.Rule("ruleDecl", TokenSet.Of(RULE),
                from name in Tok(RULE).Then(str.FollowedBy(NULL, LBRACE, LPAREN, NUMBER, LABEL, STR, QSTR))
                from plist in Opt(paramList.FollowedBy(NULL, LBRACE, LPAREN, NUMBER, LABEL, STR, QSTR))
                from parts in rule
                select Run(() => Util.MakeAndAddRule(name, parts.Action, parts.Context, parts.Excluded, plist, _phono.RuleSet)));

            // syllableDecl: SYLLABLE paramList? (ONSET syllableTermList)* (NUCLEUS syllableTermList)+ (CODA syllableTermList)*
            syllableDecl = R.Rule("syllableDecl", TokenSet.Of(SYLLABLE),
                from syll in Recognizer.New(() => new SyllableBuilder())
                from plist in Tok(SYLLABLE).Then(Opt(paramList.FollowedBy(ONSET, NUCLEUS)))
                from _ in Star(Tok(ONSET).Then(syllableTermList.FollowedBy(ONSET, NUCLEUS)), lists => lists.ForEach(syll.Onsets.Add))
                    .Then(Plus(Tok(NUCLEUS).Then(syllableTermList.FollowedBy(NUCLEUS, CODA)), lists => lists.ForEach(syll.Nuclei.Add)))
                    .Then(Star(Tok(CODA).Then(syllableTermList.FollowedBy(CODA)), lists => lists.ForEach(syll.Codas.Add)))
                select Run(() => Util.MakeAndAddSyllable(syll, plist, _phono.RuleSet)));

            // phonixDecl: importDecl | featureDecl | featureValueGroupDecl | symbolDecl | ruleDecl | syllableDecl
            phonixDecl = R.Rule("phonixDecl", DeclTokens, OneOf(
                When(importDecl),
                Alt(featureDecl, f => Run(() => _phono.FeatureSet.Add(f))),
                When(featureValueGroupDecl),
                When(symbolDecl),
                When(ruleDecl),
                When(syllableDecl)));

            // parseRoot: phonixDecl* EOF
            parseRoot = R.Rule("parseRoot", DeclTokens | EOF,
                Star(phonixDecl.FollowedBy(IMPORT, FEATURE, SYMBOL, RULE, SYLLABLE)).Then(Tok(EOF)).ThenReturn(Unit.Value));
        }

        /* Helpers for the rules above */

        private GrammarRule<T> FeatureRef<T>(string name) where T : Feature
        {
            return R.Rule(name, StrTokens, str.Select(s => _phono.FeatureSet.Get<T>(s)));
        }

        // scalarFeature <op> NUMBER, where next is the first token of op
        private Parser<Token, IMatchable> ScalarCmp(
            TokenType next, Parser<Token, Token> op, Func<ScalarFeature, int, IMatchable> compare)
        {
            return
                from f in scalarFeature.FollowedBy(next)
                from n in op.Then(Tok(NUMBER))
                select compare(f, Int32.Parse(n.Text));
        }

        private GrammarRule<T> MatrixRule<T>(string name, Func<IEnumerable<object>, T> makeMatrix)
        {
            return R.Rule(name, TokenSet.Of(LBRACE),
                from values in Recognizer.New(() => new List<object>())
                from _ in Tok(LBRACE)
                    .Then(Star(matrixElement.FollowedBy(PLUS, MINUS, NULL, LBRACE, RBRACE, LPAREN, LANGLE, BOUNDARY, NUMBER, LABEL, STR, QSTR), values.AddRange))
                    .Then(Tok(RBRACE))
                select makeMatrix(values));
        }

        private static Unit Run(Action action)
        {
            action();
            return Unit.Value;
        }

        /* Semantic actions */

        private static IMatchable BareValue(Feature f)
        {
            if (f is NodeFeature node)
            {
                return node.ExistsValue;
            }
            else if (f is UnaryFeature unary)
            {
                return unary.Value;
            }
            throw new FeatureTypeException(f.Name, "unary or node");
        }

        private IEnumerable<FeatureValue> GetFeatureValueGroup(string name)
        {
            if (!_featureValueGroups.TryGetValue(name, out var values))
            {
                throw new FeatureValueGroupNotFoundException(name);
            }
            return values;
        }

        private static FeatureMatrix GetSingleSymbol(List<Symbol> symbols)
        {
            if (symbols.Count != 1)
            {
                string symbolStr = string.Join("", symbols.ConvertAll(s => s.ToString()).ToArray());
                throw new InvalidMultipleSymbolException(symbolStr);
            }
            return symbols[0].FeatureMatrix;
        }

        private static MultiSegment MakeMultiSegment(IEnumerable<IMatrixMatcher> terms, Token repeat)
        {
            var inner = terms.ToList().ConvertAll<IRuleSegment>(term => new ContextSegment(term));
            switch (repeat?.Type)
            {
                case NULL:
                    return new MultiSegment(inner, 0, null);
                case PLUS:
                    return new MultiSegment(inner, 1, null);
                default:
                    return new MultiSegment(inner, 0, 1);
            }
        }

        // Add an optional term to each possible sequence of syllable terms:
        // each sequence without the term is followed by each one with it.
        private static void AddOptionalTerm(List<List<IMatrixMatcher>> lists, IEnumerable<IMatrixMatcher> term)
        {
            var withTerm = lists.ConvertAll(list => new List<IMatrixMatcher>(list.Concat(term)));
            lists.AddRange(withTerm);
        }

        /* Predictions that need more than one token of lookahead */

        private enum MatrixValAlt { ScalarVal, ScalarCmp, ScalarOp, BinaryVal, BareVal, NullVal, VariableVal, TierVal }

        // Tokens that may follow a value in a matrix
        private static readonly TokenSet MatrixValFollow =
            TokenSet.Of(PLUS, MINUS, NULL, LBRACE, RBRACE, LPAREN, BOUNDARY) | StrTokens;

        // Which kind of value starts a matrix element. Values starting with a
        // feature name need up to four tokens to tell apart: `f` alone,
        // `f=1`, `f=+1`, `f>1`, `f<1`, but `f <coda>` and `f <1>` (sic).
        private static int PredictMatrixVal(ReadOnlySpan<Token> la)
        {
            MatrixValAlt alt;
            switch (LA(la, 1))
            {
                case PLUS:
                case MINUS:
                    alt = MatrixValAlt.BinaryVal;
                    break;

                case NULL:
                    alt = MatrixValAlt.NullVal;
                    break;

                case BOUNDARY:
                    alt = MatrixValAlt.VariableVal;
                    break;

                case LANGLE:
                    alt = MatrixValAlt.TierVal;
                    break;

                case NUMBER:
                case LABEL:
                case STR:
                case QSTR:
                    alt = PredictFeatureValue(la);
                    break;

                default:
                    return NoViableAlt(la, 1);
            }
            return (int) alt;
        }

        private static MatrixValAlt PredictFeatureValue(ReadOnlySpan<Token> la)
        {
            switch (LA(la, 2))
            {
                case EQ:
                    switch (LA(la, 3))
                    {
                        case NUMBER:
                            return MatrixValAlt.ScalarVal;
                        case PLUS:
                        case MINUS:
                            return MatrixValAlt.ScalarOp;
                        default:
                            NoViableAlt(la, 3);
                            break;
                    }
                    break;

                case RANGLE:
                    return MatrixValAlt.ScalarCmp;

                case LANGLE:
                    switch (LA(la, 3))
                    {
                        case EQ:
                        case RANGLE:
                            return MatrixValAlt.ScalarCmp;
                        case NULL:
                        case SYLLABLE:
                        case ONSET:
                        case NUCLEUS:
                        case CODA:
                        case LABEL:
                        case STR:
                        case QSTR:
                            // a bare feature followed by a tier value
                            return MatrixValAlt.BareVal;
                        case NUMBER:
                            if (LA(la, 4) == RANGLE)
                            {
                                // a bare feature followed by `<1>`
                                return MatrixValAlt.BareVal;
                            }
                            else if (MatrixValFollow.Contains(LA(la, 4)) || LA(la, 4) == LANGLE)
                            {
                                return MatrixValAlt.ScalarCmp;
                            }
                            NoViableAlt(la, 4);
                            break;
                        default:
                            NoViableAlt(la, 3);
                            break;
                    }
                    break;

                default:
                    if (MatrixValFollow.Contains(LA(la, 2)))
                    {
                        return MatrixValAlt.BareVal;
                    }
                    NoViableAlt(la, 2);
                    break;
            }
            throw new InvalidOperationException("unreachable");
        }

        // Which comparison a scalarCmp is: <>, <, <=, > or >=, in the order of
        // the alternatives above.
        private static int PredictScalarCmp(ReadOnlySpan<Token> la)
        {
            if (!StrTokens.Contains(LA(la, 1)))
            {
                return NoViableAlt(la, 1);
            }
            switch (LA(la, 2))
            {
                case LANGLE:
                    switch (LA(la, 3))
                    {
                        case RANGLE: return 0;
                        case NUMBER: return 1;
                        case EQ: return 2;
                        default: return NoViableAlt(la, 3);
                    }
                case RANGLE:
                    switch (LA(la, 3))
                    {
                        case NUMBER: return 3;
                        case EQ: return 4;
                        default: return NoViableAlt(la, 3);
                    }
                default:
                    return NoViableAlt(la, 2);
            }
        }
    }
}
