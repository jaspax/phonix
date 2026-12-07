using System.Linq;
using System.Text.Json.Nodes;

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    // --check: errors and warnings as JSON (manual §"Machine-Readable
    // Output", #28)
    [TestFixture]
    public class CheckTest
    {
        // three lines, so the program's own declarations begin on line 4
        private const string Inventory = """
            feature cons
            feature vc
            symbol a [-cons]

            """;

        // runs --check on `program`, and returns its diagnostics, after
        // checking the exit status and that nothing else was printed
        private static JsonNode Check(PhonixRun run, string program, int exitCode)
        {
            run.Run(program, "", "--check");
            Assert.That(run.Stderr, Is.Empty);
            Assert.That(run.ExitCode, Is.EqualTo(exitCode));
            var result = JsonNode.Parse(run.Stdout);
            Assert.That((int) result["schemaVersion"], Is.EqualTo(1));
            Assert.That((string) result["phonixVersion"], Is.Not.Empty);
            Assert.That((bool) result["ok"], Is.EqualTo(exitCode == 0));
            return JsonAssert.FileNames(result["diagnostics"]);
        }

        private static JsonNode Check(string program, int exitCode)
        {
            return Check(new PhonixRun(), program, exitCode);
        }

        [Test]
        public void NoDiagnostics()
        {
            JsonAssert.Equal("[]", Check(Inventory + "rule r a => [+vc]\n", 0));
        }

        [Test]
        public void ErrorsAndWarningsInOrder()
        {
            JsonAssert.Equal("""
                [
                    {"severity": "warning", "file": "test.phonix", "line": 4, "message": "Symbol a changed from [-cons] to [+cons]"},
                    {"severity": "error", "file": "test.phonix", "line": 5, "message": "Feature 'nonesuch' not found"},
                    {"severity": "error", "file": "test.phonix", "line": 7, "column": 1, "message": "Expected '*', '[' or a symbol, but found 'rule'"},
                    {"severity": "warning", "file": "test.phonix", "line": 8, "message": "Symbol b is identical to symbol a"},
                    {"severity": "warning", "file": "test.phonix", "line": 9, "message": "Rule r redefined"}
                ]
                """, Check(Inventory + """
                symbol a [+cons]
                rule bad [+nonesuch] => a
                rule syntax a =>
                rule r a => a
                symbol b [+cons]
                rule r a => a
                """, 2));
        }

        [Test]
        public void WarningsAloneAreOk()
        {
            JsonAssert.Equal("""
                [{"severity": "warning", "file": "test.phonix", "line": 4, "message": "Symbol a changed from [-cons] to [+cons]"}]
                """, Check(Inventory + "symbol a [+cons]\n", 0));
        }

        [Test]
        public void WarningsAreNotFatal()
        {
            var run = new PhonixRun();
            run.Run(Inventory + "symbol a [+cons]\n", "", "--check", "-w");
            Assert.That(run.ExitCode, Is.EqualTo(0));
            Assert.That((bool) JsonNode.Parse(run.Stdout)["ok"], Is.True);
        }

        [Test]
        public void UnterminatedQuote()
        {
            JsonAssert.Equal("""
                [{"severity": "error", "file": "test.phonix", "line": 4, "column": 10, "message":
                  "Quoted string has no closing \". To use \" itself as a symbol, quote it with the other quote: '\"'"},
                 {"severity": "error", "file": "test.phonix", "line": 5, "column": 1, "message": "Expected '[', but found the end of the file"}]
                """, Check(Inventory + "symbol b \"\n", 2));
        }

        [Test]
        public void LexerErrorsInOrder()
        {
            // the lexer reads the whole file before the parser begins
            var run = new PhonixRun();
            run.WriteFile("inv.phonix", Inventory + "symbol a [+cons]\n");
            JsonAssert.Equal("""
                [
                    {"severity": "warning", "file": "inv.phonix", "line": 4, "message": "Symbol a changed from [-cons] to [+cons]"},
                    {"severity": "warning", "file": "test.phonix", "line": 2, "message": "Symbol b is identical to symbol a"},
                    {"severity": "error", "file": "test.phonix", "line": 3, "column": 10, "message":
                     "Quoted string has no closing \". To use \" itself as a symbol, quote it with the other quote: '\"'"},
                    {"severity": "error", "file": "test.phonix", "line": 4, "column": 1, "message": "Expected '[', but found the end of the file"}
                ]
                """, Check(run, "import inv.phonix\nsymbol b [+cons]\nsymbol c \"\n", 2));
        }

        [Test]
        public void DiagnosticsInImportsHaveTheirFile()
        {
            var run = new PhonixRun();
            run.WriteFile("inv.phonix", Inventory + "symbol a [+cons]\nrule r a => a\nrule bad a => [+nonesuch]\n");
            JsonAssert.Equal("""
                [
                    {"severity": "warning", "file": "inv.phonix", "line": 4, "message": "Symbol a changed from [-cons] to [+cons]"},
                    {"severity": "error", "file": "inv.phonix", "line": 6, "message": "Feature 'nonesuch' not found"},
                    {"severity": "warning", "file": "test.phonix", "line": 3, "message": "Rule r redefined"}
                ]
                """, Check(run, "# comment\nimport inv.phonix\nrule r a => a\n", 2));
        }

        [Test]
        public void MissingImportIsAnErrorAtTheImport()
        {
            // and the rest of the file is still checked
            JsonAssert.Equal("""
                [
                    {"severity": "error", "file": "test.phonix", "line": 4, "message": "Could not find file 'nonesuch.phonix'"},
                    {"severity": "error", "file": "test.phonix", "line": 5, "message": "Feature 'nonesuch' not found"}
                ]
                """, Check(Inventory + "import nonesuch.phonix\nrule r a => [+nonesuch]\n", 2));
        }

        [Test]
        public void MissingImportOnTwoLines()
        {
            JsonAssert.Equal("""
                [{"severity": "error", "file": "test.phonix", "line": 4, "message": "Could not find file 'nonesuch.phonix'"}]
                """, Check(Inventory + "import\n    nonesuch.phonix\n", 2));
        }

        [Test]
        public void MissingFile()
        {
            var run = new PhonixRun();
            run.RunArgs("", "nonesuch.phonix", "--check");
            Assert.That(run.ExitCode, Is.EqualTo(3));
            Assert.That(run.Stderr, Is.Empty);
            JsonAssert.Equal("""
                [{"severity": "error", "file": "nonesuch.phonix", "message": "Could not find file 'nonesuch.phonix'"}]
                """, JsonNode.Parse(run.Stdout)["diagnostics"]);
        }

        [TestCase("rule r [-cons] => [$vc]", "$vc")]
        [TestCase("rule r [-cons] => [$vc] // [$vc] _", "$vc")]
        [TestCase("rule r [$cons] => [$cons $vc] / _ [$cons]", "$vc")]
        [TestCase("rule r [-cons] [] => [$vc] [$cons]", "$vc $cons")]
        public void UnboundVariable(string rule, string variables)
        {
            var expected = variables.Split(' ').Select(v => $$"""
                {"severity": "warning", "file": "test.phonix", "line": 4, "message":
                 "In rule 'r': variable {{v}} appears in the action but not in the match or context, so it has no value"}
                """);
            JsonAssert.Equal("[" + string.Join(",", expected) + "]", Check(Inventory + rule + "\n", 0));
        }

        [TestCase("rule r [$vc] => [-vc]")]
        [TestCase("rule r [$vc] => [$vc]")]
        [TestCase("rule r [-cons] => [$vc] / [$vc] _")]
        [TestCase("rule r [-cons] => [$vc] / _ ([$vc])")]
        [TestCase("rule r * => [$vc] / [$vc] _")]
        [TestCase("rule r [-cons] [$vc] => [$vc] []")]
        public void BoundVariable(string rule)
        {
            JsonAssert.Equal("[]", Check(Inventory + rule + "\n", 0));
        }

        // a matrix that no symbol matches (#34)

        private static string Unmatchable(string matrix, string why, int line = 4, string where = "")
        {
            return $$"""
                {"severity": "warning", "file": "test.phonix", "line": {{line}}, "message":
                 "In rule 'r': {{where}}{{matrix}} matches no symbol, since no symbol {{why}}"}
                """;
        }

        [TestCase("rule r [-cons +vc] => *")]
        [TestCase("rule r a => * / [-cons +vc] _")]
        [TestCase("rule r a => * / _ ([-cons +vc])+ $")]
        [TestCase("rule r a => * // [-cons +vc] _")]
        public void UnmatchableMatrix(string rule)
        {
            JsonAssert.Equal("[" + Unmatchable("[-cons +vc]", "with -cons has +vc") + "]", Check(Inventory + rule + "\n", 0));
        }

        [Test]
        public void UnmatchableFilter()
        {
            JsonAssert.Equal("[" + Unmatchable("[+vc]", "has +vc", where: "the filter ") + "]",
                Check(Inventory + "rule r (filter=[+vc]) a => *\n", 0));
        }

        [Test]
        public void MissingValueIsNotMinus()
        {
            // a has no value for vc, and so matches *vc but not -vc
            JsonAssert.Equal("[" + Unmatchable("[-cons -vc]", "with -cons has -vc") + "]",
                Check(Inventory + "rule r [-cons -vc] => *\n", 0));
            JsonAssert.Equal("[]", Check(Inventory + "rule r [-cons *vc] => *\n", 0));
        }

        // a rule (before or after) or a diacritic can give a segment +vc
        [TestCase("rule s a => [+vc]\nrule r [+vc] => a")]
        [TestCase("rule r [+vc] => a\nrule s a => [+vc]")]
        [TestCase("rule r [+vc] => a\nrule s a => [$vc] / [$vc] _")]
        [TestCase("symbol ~ (diacritic) [+vc]\nrule r [+vc] => a")]
        [TestCase("rule r [+cons] => a\nsymbol t [+cons]")]
        public void ValueThatCanBeSetOrDeclaredLater(string program)
        {
            JsonAssert.Equal("[]", Check(Inventory + program + "\n", 0));
        }

        [Test]
        public void UnmatchableScalarComparison()
        {
            JsonAssert.Equal("[" + Unmatchable("[tone>1]", "has tone>1", line: 3) + "]",
                Check("feature tone (type=scalar)\nsymbol a [tone=1]\nrule r [tone>1] => [tone=1]\n", 0));
        }

        [Test]
        public void UnmatchableInOrder()
        {
            JsonAssert.Equal("[" + Unmatchable("[+cons]", "has +cons") + """
                , {"severity": "warning", "file": "test.phonix", "line": 5, "message": "Symbol b is identical to symbol a"}]
                """, Check(Inventory + "rule r [+cons] => a\nsymbol b [-cons]\n", 0));
        }

        [Test]
        public void UnmatchableNotCheckedWithErrors()
        {
            JsonAssert.Equal("""
                [{"severity": "error", "file": "test.phonix", "line": 5, "message": "Feature 'nonesuch' not found"}]
                """, Check(Inventory + "rule r [+cons] => a\nrule bad [+nonesuch] => a\n", 2));
        }

        [Test]
        public void ToOutputFile()
        {
            var run = new PhonixRun();
            run.Run(Inventory, "", "--check", "-o", "check.json");
            Assert.That(run.ExitCode, Is.EqualTo(0));
            Assert.That(run.Stdout, Is.Empty);
            Assert.That((bool) JsonNode.Parse(run.ReadFile("check.json"))["ok"], Is.True);
        }

        [TestCase("--dump-json")]
        [TestCase("--trace-json", "trace.jsonl")]
        public void NotWithOtherJson(params string[] other)
        {
            PhonixRun.Program(Inventory, "", new[] { "--check" }.Concat(other).ToArray())
                .Expect(1, "", "--check can't be combined with --dump-json or --trace-json\n");
        }
    }
}
