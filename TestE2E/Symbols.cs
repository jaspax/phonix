using System;
using System.Linq;

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    // Symbols, diacritics, symbol macros, and how input is pronounced and
    // output spelled: manual §"Symbols".
    [TestFixture]
    public class SymbolsTest
    {
        [Test]
        public void LongestSymbolMatchWins()
        {
            PhonixRun.Program(PhonixRun.StdImports + """
                symbol sk [+cons -son -cont +str -vc +ant -dist +lat]
                rule r sk => S
                """, "sk\nask\nsak\n").ExpectOutput("S\naS\nsak\n");
        }

        [Test]
        public void MultiSegmentMatchAndAction()
        {
            // "s k" is two symbols; "S *" coalesces them into one segment
            PhonixRun.Program(PhonixRun.StdImports + "rule c s k => S *\n", "ask\nsak\n")
                .ExpectOutput("aS\nsak\n");
        }

        [Test]
        public void SymbolStringSplitsIntoSegments()
        {
            // with no symbol "sk", the string "sk" is split into s + k
            PhonixRun.Program(PhonixRun.StdImports + "rule c sk => S *\n", "ask\nsak\n")
                .ExpectOutput("aS\nsak\n");
        }

        [Test]
        public void UnbalancedRuleAction()
        {
            PhonixRun.Program(PhonixRun.StdImports + "rule c s k => S\n", "")
                .ExpectParseErrors("3: Unbalanced rule action (2 segments before '=>', 1 segments after)");
        }

        [Test]
        public void CoalescenceExample()
        {
            // manual §"Inserting and deleting": two segments become one by deleting one
            PhonixRun.Program(PhonixRun.StdImports + "rule sk-coalescence sk => S *\n", "aska\n")
                .ExpectOutput("aSa\n");
        }

        [Test]
        public void CoalescenceWithoutSpaceBeforeDeletion()
        {
            // the manual notes that `S*` without a space is read as one symbol string
            PhonixRun.Program(PhonixRun.StdImports + "rule c sk => S*\n", "")
                .ExpectParseErrors(
                    "3: Couldn't find symbol to match '*'");
        }

        [Test]
        public void NumericSymbolFeatureAndRuleNames()
        {
            PhonixRun.Program("""
                feature 123
                symbol 7 [+123]
                symbol 8 [-123]
                rule 42 [+123] => [-123]
                """, "7\n").ExpectOutput("8\n");
        }

        [Test]
        public void QuotedSymbolWithReservedCharacters()
        {
            PhonixRun.Program("""
                feature f
                symbol "[x]" [+f]
                symbol 'y=$' [-f]
                rule r "[x]" => 'y=$'
                """, "[x]\n").ExpectOutput("y=$\n");
        }

        [Test]
        public void SymbolRedefinitionWarnings()
        {
            PhonixRun.Program("""
                feature f
                symbol a [+f]
                symbol a [-f]
                symbol b [-f]
                """, "ab\n").Expect(0, "bb\n",
                    "Symbol a changed from [+f] to [-f]\n" +
                    "Symbol b is identical to symbol a\n");
        }

        [Test]
        public void UnknownInputSymbol()
        {
            // the offending word gives a blank output line, keeping output lines
            // aligned with input lines; later words are still processed
            PhonixRun.Program(PhonixRun.StdImports, "a%a\nb\n").Expect(0, "\nb\n",
                "Couldn't find symbol to match '%a'\n");
        }

        [Test]
        public void UnreadableWordsKeepOutputAlignedWithInput()
        {
            // one output line per input line, wherever the unreadable words are
            PhonixRun.Program(PhonixRun.StdImports + "rule r a => e\n", "a b\na\n\nb%\nba\nq%\n").Expect(0,
                "\ne\n\n\nbe\n\n",
                "Couldn't find symbol to match ' b'\n" +
                "Couldn't find symbol to match '%'\n" +
                "Couldn't find symbol to match '%'\n");
        }

        [Test]
        public void UnspellableOutput()
        {
            // manual §"Basic symbols": an unspellable segment is written as its
            // feature matrix, with a warning
            PhonixRun.Program(PhonixRun.StdImports + "rule r a => [+cons +syll +nas +lat]\n", "ba\n").Expect(0,
                "b[-bk +cons -fr -hi +lat +lo +nas +son +str +syll]\n",
                "Unable to match any symbol to [-bk +cons -fr -hi +lat +lo +nas +son +str +syll]\n");
        }

        [Test]
        public void UnspellableOutputWithManyDiacritics()
        {
            // the time to find that a segment has no spelling used to grow
            // exponentially with the number of diacritics: with these 20, this
            // took minutes (#26)
            PhonixRun.Program("""
                import std.features
                import std.symbols.ipa
                import std.symbols.ipa.diacritics
                symbol ʰ (diacritic) [+sg]
                symbol ˀ (diacritic) [+cg]
                rule r d => [+cont -str]
                """, "ada\n").Expect(0,
                "a[+ant +cons +cont -dist -son -str +vc]a\n",
                "Unable to match any symbol to [+ant +cons +cont -dist -son -str +vc]\n");
        }

        [Test]
        public void OutputWithSeveralDiacritics()
        {
            // via -o so the test doesn't depend on the console encoding
            var run = new PhonixRun();
            run.Run("""
                import std.features
                import std.symbols.ipa
                import std.symbols.ipa.diacritics
                rule r a => [+nas -vc]
                """, "ata\n", "-o", "out.txt").Expect(0, "", "");
            Assert.That(run.ReadFile("out.txt"), Is.EqualTo("a\u0325\u0303ta\u0325\u0303\n"));
        }

        // In the standard symbols, -ro marks a labial consonant, and a rounded
        // vocoid is +ro (manual §"Rules", on the Labial node), so no vocoid is
        // -ro. ɶ and ɒ (& and Q) were.
        [TestCase("std.symbols")]
        [TestCase("std.symbols.ipa")]
        public void NoVocoidIsMinusRound(string symbols)
        {
            var run = new PhonixRun();
            run.Run($"import std.features\nimport {symbols}\n", "", "--dump-json");
            Assert.That(run.ExitCode, Is.EqualTo(0), run.Stderr);
            var minusRound = System.Text.Json.Nodes.JsonNode.Parse(run.Stdout)["symbols"].AsArray()
                .Where(s => (string) s["features"]["cons"] == "-" && (string) s["features"]["ro"] == "-")
                .Select(s => (string) s["symbol"]);
            Assert.That(minusRound, Is.Empty);
        }

        // the manual's §"Symbol Macros" example
        private const string SymbolMacroInventory = """
            feature cons
            feature son
            feature syll
            feature hi
            feature lo
            feature fr
            feature bk
            feature stress
            symbol a    [-cons +son +syll -hi +lo -fr +bk]
            symbol e    [-cons +son +syll -hi -lo +fr -bk]
            symbol "'" (diacritic) [+stress]

            """;

        [Test]
        public void SymbolMatchesStrictly()
        {
            PhonixRun.Program(SymbolMacroInventory + "rule match-strictly a => e\n", "a\na'\n")
                .ExpectOutput("e\na'\n");
        }

        [Test]
        public void SymbolMacroMatchesWithDiacritics()
        {
            PhonixRun.Program(SymbolMacroInventory + "rule match-with-macros [(a)] => [(e)]\n", "a\na'\n")
                .ExpectOutput("e\ne'\n");
        }

        [Test]
        public void SymbolMacroCombinedWithFeatureValues()
        {
            PhonixRun.Program(SymbolMacroInventory + "rule match-with-stress [(a) +stress] => [(e)]\n", "a\na'\n")
                .ExpectOutput("a\ne'\n");
        }

        [Test]
        public void DiacriticAddedToOutput()
        {
            PhonixRun.Program(PhonixRun.StdImports + """
                import std.symbols.diacritics
                rule nas [-cons] => [+nas] / _ [+nas]
                """, "am\n").ExpectOutput("a~m\n");
        }

        [Test]
        public void DiacriticWithoutBaseSymbol()
        {
            PhonixRun.Program(PhonixRun.StdImports + "import std.symbols.diacritics\n", "~a\na~\n")
                .Expect(0, "\na~\n", "Couldn't find symbol to match '~a'\n");
        }

        [Test]
        public void DiacriticParameterTakesNoValue()
        {
            PhonixRun.Program(PhonixRun.StdImports + "symbol ~ (diacritic=1) [+nas]\n", "")
                .ExpectParseErrors("3: Invalid value for diacritic: 1");
        }

        [Test]
        public void SymbolMatchIsStrictButSymbolMacroIsNot()
        {
            // manual §"Symbol Macros": `a` matches only exactly /a/, while `[(o)]`
            // matches /o/ with any diacritics and preserves them
            PhonixRun.Program(PhonixRun.StdImports + """
                import std.symbols.diacritics
                rule strict a => e
                rule macro [(o)] => [(u)]
                """, "a\na~\no\no~\n").ExpectOutput("e\na~\nu\nu~\n");
        }

        [Test]
        public void SymbolMacroCombinedWithFeatureValue()
        {
            PhonixRun.Program(PhonixRun.StdImports + """
                import std.symbols.diacritics
                rule m [(a) +nas] => [(e)]
                """, "a~\na\n").ExpectOutput("e~\na\n");
        }

        [Test]
        public void SymbolMacroInContext()
        {
            PhonixRun.Program(PhonixRun.StdImports + """
                import std.symbols.diacritics
                rule m [+cons] => [+vc] / [(a)] _
                """, "ap\na~p\nep\n").ExpectOutput("ab\na~b\nep\n");
        }

        [Test]
        public void SymbolMacroWithMultipleSegments()
        {
            PhonixRun.Program(PhonixRun.StdImports + "rule r [(ab)] => c\n", "")
                .ExpectParseErrors(
                    "3: Symbol string (ab) has multiple segments where only one segment is allowed");
        }

        [Test]
        public void UnicodeSymbols()
        {
            // via -i/-o files so the test doesn't depend on the console encoding
            var run = new PhonixRun();
            run.WriteFile("in.txt", "☃ö\n");
            run.Run("""
                feature f
                symbol ☃ [+f]
                symbol ö [-f]
                rule r ☃ => ö
                """, "", "-i", "in.txt", "-o", "out.txt").Expect(0, "", "");
            Assert.That(run.ReadFile("out.txt"), Is.EqualTo("öö\n"));
        }
    }
}
