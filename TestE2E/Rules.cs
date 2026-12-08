using System;
using System.Linq;

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    // Rules: manual §"Rules". Most tests are the manual's own examples, run
    // against std.features/std.symbols as the manual assumes.
    [TestFixture]
    public class RulesTest
    {
        private static PhonixRun Std(string rules, string input, params string[] args)
        {
            return PhonixRun.Program(PhonixRun.StdImports + rules + "\n", input, args);
        }

        // --- Basic transformations ---

        [Test]
        public void SymbolAndMatrixMatchesAndActions()
        {
            Std("""
                rule s-to-z s => z
                rule s-voicing f => [+vc]
                rule continuant-voicing [+cont] => [+vc]
                """, "sfx\n").ExpectOutput("zvG\n");
        }

        [Test]
        public void PostnasalVoicingWithException()
        {
            Std("rule pv [+cont] => [+vc] / [+nas] _ // N _", "anfa\nNfa\nafa\n")
                .ExpectOutput("anva\nNfa\nafa\n");
        }

        [Test]
        public void FinalPostnasalVoicing()
        {
            Std("rule fpv [+cont] => [+vc] / [+nas] _ $", "anf\nanfa\n").ExpectOutput("anv\nanfa\n");
        }

        [Test]
        public void ContextWithEmptyMatrix()
        {
            // manual: `/ [] _` voices every continuant except a word-initial one
            Std("rule vwe [+cont] => [+vc] / [] _", "fafa\n").ExpectOutput("fava\n");
        }

        [Test]
        public void ExcludedContextWithLeftBoundaryOnly()
        {
            // manual: `// $ _` is equivalent to `/ [] _` above
            Std("rule vwe [+cont] => [+vc] // $ _", "fafa\n").ExpectOutput("fava\n");
        }

        [Test]
        public void ExcludedContextWithRightBoundaryOnly()
        {
            Std("rule vwe [+cont] => [+vc] // _ $", "fafaf\n").ExpectOutput("vavaf\n");
        }

        // Word boundaries take up no segments, so they mustn't count when the
        // excluded context is aligned with the main context (#6).

        [Test]
        public void ExcludedContextWithLeftBoundaryAndSegment()
        {
            Std("rule r [+cont] => [+vc] // $ a _", "afafa\nfafa\n").ExpectOutput("afava\nvava\n");
        }

        [Test]
        public void ExcludedContextWithSegmentOnly()
        {
            Std("rule r [+cont] => [+vc] // a _", "afafa\nfafa\nsfa\n").ExpectOutput("afafa\nvafa\nzva\n");
        }

        [Test]
        public void ExcludedContextWithBothBoundaries()
        {
            Std("rule r [+cont] => [+vc] // $ _ $", "f\nfa\naf\n").ExpectOutput("f\nva\nav\n");
        }

        [Test]
        public void ExcludedLeftBoundaryWithMainLeftContext()
        {
            Std("rule r [+cont] => [+vc] / a _ // $ _", "afafa\n").ExpectOutput("avava\n");
        }

        [Test]
        public void ExcludedLeftBoundaryAndSegmentWithMainLeftContext()
        {
            Std("rule r [+cont] => [+vc] / a _ // $ a _", "afafa\nfafa\n").ExpectOutput("afava\nfava\n");
        }

        [Test]
        public void ExcludedLeftBoundaryWithMainRightContext()
        {
            Std("rule r [+cont] => [+vc] / _ a // $ _ a", "fafa\n").ExpectOutput("fava\n");
        }

        [Test]
        public void ExcludedLeftBoundaryWithMainContextOnBothSides()
        {
            Std("rule r [+cont] => [+vc] / a _ a // $ a _ a", "afafa\nafa\n").ExpectOutput("afava\nafa\n");
        }

        [Test]
        public void ExcludedContextWithMainLeftBoundary()
        {
            Std("rule r [+cont] => [+vc] / $ _ // [] _", "fafa\n").ExpectOutput("vafa\n");
        }

        [Test]
        public void ExcludedRightBoundaryWithMainLeftBoundary()
        {
            Std("rule r [+cont] => [+vc] / $ _ // _ $", "f\nfa\naf\n").ExpectOutput("f\nva\naf\n");
        }

        [Test]
        public void ExcludedLeftBoundaryWithLongerMainLeftContext()
        {
            Std("rule r [+cont] => [+vc] / $ a _ // $ _", "afa\n").ExpectOutput("ava\n");
        }

        // Optional and repeated elements make a context's width vary, so the
        // excluded context has to end where the action begins, however many
        // segments either context matched.

        [Test]
        public void ExcludedContextWithOptionalElementInMainContext()
        {
            // #39
            Std("rule r a => o / [+cons] ([+cons]) _ $ // l _", "kala\nkaka\n").ExpectOutput("kala\nkako\n");
        }

        [Test]
        public void ExcludedOptionalElementAfterLeftBoundary()
        {
            // #40: the optional consonant is absent in `aka`
            Std("rule r a => o / _ $ // $ ([+cons]) [+syll] [+cons] _", "aka\nkaka\nkalaka\n")
                .ExpectOutput("aka\nkaka\nkalako\n");
        }

        [Test]
        public void ExcludedOneOrMore()
        {
            // #41
            Std("rule r o => a / _ $ // $ l ([+cons])+ _", "lo\nlko\nlkko\n").ExpectOutput("la\nlko\nlkko\n");
        }

        [Test]
        public void ExcludedZeroOrMore()
        {
            Std("rule r o => a / _ $ // $ l ([+cons])* _", "lo\nlko\nlkko\nlao\n").ExpectOutput("lo\nlko\nlkko\nlaa\n");
        }

        [Test]
        public void ExcludedOptionalElementWithMainContextOnBothSides()
        {
            Std("rule r a => o / [+cons] _ [+cons] // l ([+cons]) _", "kakak\nlakak\nlkakak\nalkak\n")
                .ExpectOutput("kokok\nlakok\nlkakok\nalkak\n");
        }

        // The excluded context is matched against the word as the scan has
        // left it, in either direction: left to right, changing the first a
        // makes the o that excludes the second; right to left, the second a
        // changes before that o exists.
        [TestCase("", "oka\nokako\noa\n")]
        [TestCase("(direction=right-to-left) ", "oko\nokoko\noo\n")]
        public void ExcludedOptionalElementInEitherDirection(string direction, string output)
        {
            Std($"rule r {direction}a => o // o ([+cons]) _", "aka\nakaka\naa\n").ExpectOutput(output);
        }

        [TestCase("", "okka\nokkakko\n")]
        [TestCase("(direction=right-to-left) ", "okko\nokkokko\n")]
        public void ExcludedOneOrMoreInEitherDirection(string direction, string output)
        {
            Std($"rule r {direction}a => o // o ([+cons])+ _", "akka\nakkakka\n").ExpectOutput(output);
        }

        // --- Inserting and deleting ---

        [Test]
        public void EEpenthesis()
        {
            Std("rule ee * => e / $ _ s[-cont]", "spa\nsa\nasp\n").ExpectOutput("espa\nsa\nasp\n");
        }

        // An inserted segment takes up no input, so the right side of an
        // excluded context starts right at the insertion point (#25).

        [Test]
        public void InsertionWithExcludedRightContext()
        {
            Std("rule ins * => i / _ a // _ t", "kat\nkap\n").ExpectOutput("kiat\nkiap\n");
        }

        [Test]
        public void InsertionWithLongerExcludedRightContext()
        {
            Std("rule ins * => i / _ a // _ a t", "kat\nkap\n").ExpectOutput("kat\nkiap\n");
        }

        [Test]
        public void InsertionWithExcludedLeftContext()
        {
            Std("rule ins * => i / _ a // k _", "kat\nsat\n").ExpectOutput("kat\nsiat\n");
        }

        [Test]
        public void InsertionWithExcludedContextOnBothSides()
        {
            Std("rule ins * => i / _ a // k _ a t", "kat\nkap\nsat\n").ExpectOutput("kat\nkiap\nsiat\n");
        }

        // A rule doesn't scan the segments it inserts, so an insertion that
        // matches its own result applies once at each place, instead of
        // forever (#38).

        [Test]
        public void InsertionMatchingItsOwnResult()
        {
            Std("rule ins * => a / a _ b", "ab\naabab\n").ExpectOutput("aab\naaabaab\n");
        }

        [Test]
        public void InsertionMatchingItsOwnResultRightToLeft()
        {
            Std("rule ins (direction=right-to-left) * => a / _ a", "ba\naa\n").ExpectOutput("baa\naaaa\n");
        }

        [Test]
        public void InsertionInTheContextOfALaterMatch()
        {
            // the inserted segment can't begin a match, but can be part of one
            Std("rule ins * => a / a a _ b", "aab\n").ExpectOutput("aaaab\n");
        }

        [Test]
        public void InsertionAtTheEndWithExcludedLeftContext()
        {
            Std("rule ins * => i / t _ $ // a ([+cont]) t _", "at\nast\nut\n").ExpectOutput("at\nast\nuti\n");
        }

        // A rule also looks for a match that begins after the last segment,
        // so an insertion with nothing before it can go at the end (#47).
        // It inserts there once, even if it also gets there from a match
        // that begins earlier.

        [Test]
        public void InsertionAtTheEnd()
        {
            Std("rule ins * => i / _ $", "tulda\nkala\n").ExpectOutput("tuldai\nkalai\n");
        }

        [Test]
        public void InsertionAtTheEndRightToLeft()
        {
            Std("rule ins (direction=right-to-left) * => i / _ $", "tulda\nkala\n").ExpectOutput("tuldai\nkalai\n");
        }

        [Test]
        public void InsertionAtTheStartRightToLeft()
        {
            Std("rule ins (direction=right-to-left) * => i / $ _", "tulda\nkala\n").ExpectOutput("itulda\nikala\n");
        }

        [Test]
        public void InsertionAtTheEndWithExcludedContext()
        {
            Std("rule ins * => i / _ $ // a _", "tulda\nkalt\n").ExpectOutput("tulda\nkalti\n");
        }

        [Test]
        public void InsertionAtTheEndWithExcludedContextRightToLeft()
        {
            Std("rule ins (direction=right-to-left) * => i / _ $ // a _", "tulda\nkalt\n").ExpectOutput("tulda\nkalti\n");
        }

        [Test]
        public void InsertionAtTheEndAfterAnOptionalSegment()
        {
            // reaches the end from the match that begins at the last segment
            // (if it's a consonant) and from the one that begins after it
            Std("rule ins * => i / ([+cons]) _ $", "kalt\nkala\n").ExpectOutput("kalti\nkalai\n");
        }

        [Test]
        public void InsertionAtTheEndAfterAnOptionalSegmentRightToLeft()
        {
            Std("rule ins (direction=right-to-left) * => i / ([+cons]) _ $", "kalt\nkala\n").ExpectOutput("kalti\nkalai\n");
        }

        [Test]
        public void InsertionAtTheEndAfterAnySegment()
        {
            Std("rule ins * => i / [] _ $", "kalt\n").ExpectOutput("kalti\n");
        }

        [Test]
        public void InsertionAtTheEndWithAFilter()
        {
            // the filter hides the inserted `t` and the final consonants, so
            // the match that begins at the last vowel ends at the end too
            Std("rule ins (filter=[+syll]) * => t / ([+syll]) _ $", "kalt\n").ExpectOutput("katlt\n");
        }

        [Test]
        public void InsertionAtTheEndWithAFilterRightToLeft()
        {
            Std("rule ins (filter=[+syll] direction=right-to-left) * => t / ([+syll]) _ $", "kalt\n").ExpectOutput("katlt\n");
        }

        [Test]
        public void InsertionWithNoContext()
        {
            // goes before every segment and at the end
            Std("rule ins * => i", "ka\n").ExpectOutput("ikiai\n");
        }

        [Test]
        public void DeletionWithExcludedRightContext()
        {
            Std("rule del t => * / _ a // _ a p", "tap\ntat\n").ExpectOutput("tap\nat\n");
        }

        [Test]
        public void FinalConsonantDeletion()
        {
            Std("rule fcd [-son] => * / _ $", "pat\npa\n").ExpectOutput("pa\npa\n");
        }

        // --- Rule variables ---

        [Test]
        public void ClusterSpirantization()
        {
            Std("rule cluster-spirantization [$vc -son] => [+cont +str] / _ [$vc -son]", "apta\nabda\nabta\n")
                .ExpectOutput("afta\navda\nabta\n");
        }

        [Test]
        public void SpirantizationWithoutStridency()
        {
            // without +str, the results have no exact symbol in std.symbols
            // (its f and v are strident), so they're written as feature matrices
            Std("rule cs [$vc -son] => [+cont] / _ [$vc -son]", "apta\nabda\n").Expect(0,
                "a[+cons +cont -ro -son -vc]ta\n" +
                "a[+cons +cont -ro -son +vc]da\n",
                "Unable to match any symbol to [+cons +cont -ro -son -vc]\n" +
                "Unable to match any symbol to [+cons +cont -ro -son +vc]\n");
        }

        [Test]
        public void NasalAssimilationWithActionVariables()
        {
            // manual: d+m => an n-like segment, n+b => a d-like segment; neither is
            // an exact std symbol, so both are written as feature matrices
            Std("rule na [-cont] => [$nas $son] / _ [-cont $nas $son]", "adma\nanba\n").Expect(0,
                "a[+ant +cons -cont -dist +nas +son +vc]ma\n" +
                "a[+ant +cons -cont -dist -lat -son]ba\n",
                "Unable to match any symbol to [+ant +cons -cont -dist +nas +son +vc]\n" +
                "Unable to match any symbol to [+ant +cons -cont -dist -lat -son]\n");
        }

        [Test]
        public void UnusedContextVariableIsSilent()
        {
            // manual: an extra $son in the context "has no effect" and no warning
            Std("rule nam [-cont] => [$nas] / _ [-cont $nas $son]", "adma\n").Expect(0,
                "a[+ant +cons -cont -dist +nas -son +vc]ma\n",
                "Unable to match any symbol to [+ant +cons -cont -dist +nas -son +vc]\n");
        }

        [Test]
        public void UndefinedActionVariableWarns()
        {
            Std("rule nam2 [-cont] => [$nas $son] / _ [-cont $nas]", "adma\n").Expect(0, "adma\n",
                "In rule 'nam2': variable $son used without appearing in rule context; some parts of this rule may be skipped\n");
        }

        // An unbound variable of any kind leaves the segment whose action it's
        // in unchanged (here, not even +cont is set), and warns each time the
        // rule applies; the rule's other segments still change. A node
        // variable crashed instead (#48).
        private const string AllFeatureKinds = PhonixRun.StdImports + """
            feature u (type=unary)
            feature sc (type=scalar min=0 max=3)
            feature N (type=node children=u,sc)

            """;

        [TestCase("$vc")]   // binary
        [TestCase("$u")]    // unary
        [TestCase("$sc")]   // scalar
        [TestCase("$Place")]  // node
        [TestCase("$ROOT")] // node of nodes
        [TestCase("$N")]    // node of unary and scalar
        public void UnboundActionVariableLeavesSegmentUnchanged(string variable)
        {
            PhonixRun.Program(AllFeatureKinds + "rule r [+cons] a => [+cont " + variable + "] i\n", "pa\nka\nta\n").Expect(0,
                "pi\nki\nti\n",
                string.Concat(Enumerable.Repeat(
                    "In rule 'r': variable " + variable + " used without appearing in rule context; some parts of this rule may be skipped\n", 3)));
        }

        [TestCase("$vc")]
        [TestCase("$u")]
        [TestCase("$sc")]
        [TestCase("$ROOT")]
        public void UnboundVariableInInsertionInsertsNothing(string variable)
        {
            PhonixRun.Program(AllFeatureKinds + "rule r * => [+cons " + variable + "] / a _ e\n", "ae\no\n").Expect(0,
                "ae\no\n",
                "In rule 'r': variable " + variable + " used without appearing in rule context; some parts of this rule may be skipped\n");
        }

        [Test]
        public void UnboundNodeVariableIssue48()
        {
            // the rule from #48, which crashed when it applied
            Std("rule kl [-son +hi +bk] l => [$ROOT] j / [+syll] _", "kane\noklu\n").Expect(0,
                "kane\nokju\n",
                "In rule 'kl': variable $ROOT used without appearing in rule context; some parts of this rule may be skipped\n");
        }

        // --- Node feature values, assimilation, gemination ---

        [Test]
        public void NodePresenceInContext()
        {
            Std("rule pc [+fr -bk] => [-fr] / [Labial] _", "pi\nti\nui\n").ExpectOutput("p1\nti\nu1\n");
        }

        [Test]
        public void NodeAbsenceInContext()
        {
            Std("rule nc [+fr -bk] => [-fr] / [*Coronal] _", "pi\nti\nki\n").ExpectOutput("p1\nti\nk1\n");
        }

        [Test]
        public void NodeNullInAction()
        {
            Std("rule fg [-cont] => [*Place] / _ $", "pat\nak\n").ExpectOutput("pa?\na?\n");
        }

        [Test]
        public void NasalPlaceAssimilation()
        {
            Std("rule npa [+nas] => [$Place] / _ [+cons $Place]", "anpa\namka\nanta\n")
                .ExpectOutput("ampa\naNka\nanta\n");
        }

        [Test]
        public void IntervocalicGemination()
        {
            Std("rule ig * => [$ROOT] / [-cons][+cons $ROOT] _ [-cons]", "ata\nasa\n")
                .ExpectOutput("atta\nassa\n");
        }

        // --- Optional and repeated segments ---

        [Test]
        public void OptionalSegment()
        {
            Std("rule or a => i / k(r) _", "ka\nkra\nkrra\n").ExpectOutput("ki\nkri\nkrra\n");
        }

        [Test]
        public void ZeroOrMoreSegments()
        {
            Std("rule mr a => i / k(r)* _", "ka\nkra\nkrrrra\n").ExpectOutput("ki\nkri\nkrrrri\n");
        }

        [Test]
        public void OneOrMoreSegments()
        {
            Std("rule alr a => i / k(r)+ _", "ka\nkra\nkrra\n").ExpectOutput("ka\nkri\nkrri\n");
        }

        // --- Feature macros ---

        [Test]
        public void FeatureMacroInContext()
        {
            Std("""
                feature [V] [-cons +son +syll]
                rule m [+cons] => [+vc] / [[V]] _ [[V]]
                """, "apa\npa\n").ExpectOutput("aba\npa\n");
        }

        [Test]
        public void FeatureMacroLowerAllVowels()
        {
            // the manual's example, with a minimal inventory (std.symbols has no
            // symbols for lowered front or rounded vowels)
            PhonixRun.Program("""
                feature cons
                feature son
                feature syll
                feature hi
                feature lo
                symbol i [-cons +son +syll +hi -lo]
                symbol a [-cons +son +syll -hi +lo]
                symbol p [+cons -son -syll -hi -lo]
                feature [V] [-cons +son +syll]
                rule lower-all-vowels [[V]] => [-hi +lo]
                """, "pip\n").ExpectOutput("pap\n");
        }

        // --- Rule parameters ---

        [Test]
        public void DirectionAffectsReapplication()
        {
            Std("rule va [+cons] => [+vc] / _ [+cons +vc]", "astga\n").ExpectOutput("asdga\n");
            Std("rule va (direction=right-to-left) [+cons] => [+vc] / _ [+cons +vc]", "astga\n")
                .ExpectOutput("azdga\n");
        }

        [Test]
        public void FilterIgnoresNonMatchingSegments()
        {
            Std("rule vh (filter=[+syll]) [-fr] => [+fr -bk] / _ [+fr]", "otupi\nopuk\n")
                .ExpectOutput("otypi\nopuk\n");
        }

        [Test]
        public void FilterWithFeatureMacro()
        {
            Std("""
                feature [V] [-cons +son +syll]
                rule h (filter=[[V]]) [[V]] => [+fr -bk] / _ i
                """, "otpi\n").ExpectOutput("2tpi\n");
        }

        [Test]
        public void FilterWithSymbol()
        {
            // the manual allows a symbol as the filter; this crashed before #4 was fixed
            Std("rule vh (filter=a) [] => e / _ a", "kaka\nkata\n").ExpectOutput("keka\nketa\n");
        }

        [Test]
        public void FilterWithUndefinedSymbol()
        {
            Std("rule vh (filter=\"*\") [] => e / _ a", "").ExpectParseErrors("3: Couldn't find symbol to match '*'");
        }

        [Test]
        public void FilterWithMultipleSymbols()
        {
            Std("rule vh (filter=ab) [] => e / _ a", "")
                .ExpectParseErrors("3: Symbol string (ab) has multiple segments where only one segment is allowed");
        }

        [Test]
        public void FilterWithoutValue()
        {
            Std("rule vh (filter) [] => e / _ a", "").ExpectParseErrors("3: Invalid value for filter: <empty>");
        }

        [Test]
        public void MultipleRuleParameters()
        {
            Std("rule leftward-example (direction=right-to-left filter=[+cons]) s => z", "sas\n")
                .ExpectOutput("zaz\n");
        }

        [Test]
        public void ApplicationRateZeroAndOne()
        {
            Std("""
                rule never (applicationRate=0) a => b
                rule always (applicationRate=1) c => d
                """, "ac\n").ExpectOutput("ad\n");
        }

        [Test]
        public void FractionalApplicationRate()
        {
            // sporadic: the result is random, so only check it's one of the two
            var run = Std("rule sometimes (applicationRate=0.5) a => b", "a\n");
            Assert.That(run.ExitCode, Is.EqualTo(0));
            Assert.That(run.Stderr, Is.Empty);
            Assert.That(run.Stdout, Is.EqualTo("a\n").Or.EqualTo("b\n"));
        }

        [Test]
        public void PersistentRulesReapplyInDeclarationOrder()
        {
            // persistent rules run first and again after every change,
            // wherever they are declared
            Std("""
                rule r1 a => b
                rule p2 (persist) b => c
                rule p1 (persist) c => d
                """, "a\nb\n").ExpectOutput("d\nd\n");
        }

        [Test]
        public void RuleRedefinitionWarnsAndKeepsBoth()
        {
            Std("""
                rule r a => b
                rule r b => c
                """, "a\n").Expect(0, "c\n", "Rule r redefined\n");
        }

        [Test]
        public void InvalidDirection()
        {
            Std("rule r (direction=sideways) a => e", "")
                .ExpectParseErrors("3: Invalid value for direction: sideways");
        }

        [Test]
        public void PersistTakesNoValue()
        {
            Std("rule r (persist=yes) a => e", "").ExpectParseErrors("3: Invalid value for persist: yes");
        }

        [TestCase("abc")]
        [TestCase("NaN")]
        [TestCase("Infinity")]
        public void ApplicationRateNotADecimal(string rate)
        {
            Std($"rule r (applicationRate={rate}) a => e", "")
                .ExpectParseErrors($"3: Invalid value for applicationRate: {rate} (value was not a decimal)");
        }

        [Test]
        public void UnknownRuleParameter()
        {
            Std("rule r (bogus) a => e", "").ExpectParseErrors("3: Unknown parameter: 'bogus'");
        }

        [Test]
        public void ParameterErrorsDoNotStopParsing()
        {
            // unlike syntax errors, invalid parameters are reported line by line
            Std("""
                rule r1 (direction=sideways) a => e
                rule r2 (bogus) a => e
                feature f (type=weird)
                """, "").ExpectParseErrors(
                    "3: Invalid value for direction: sideways",
                    "4: Unknown parameter: 'bogus'",
                    "5: Invalid value for type: weird");
        }
    }
}
