using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    // --trace-json: the rule-application trace as JSON Lines (manual
    // §"Machine-Readable Output", #28)
    [TestFixture]
    public class TraceJsonTest
    {
        // seven lines, so the program's own declarations begin on line 8
        private const string Inventory = """
            feature cons
            feature vc
            feature hi
            symbol a [-cons -hi]
            symbol i [-cons +hi]
            symbol t [+cons -vc]
            symbol d [+cons +vc]

            """;

        private const string A = """{"symbol": "a", "features": {"cons": "-", "hi": "-"}}""";
        private const string T = """{"symbol": "t", "features": {"cons": "+", "vc": "-"}}""";
        private const string D = """{"symbol": "d", "features": {"cons": "+", "vc": "+"}}""";

        // runs `program` on `input` with --trace-json, and returns the events
        // after the first line, the header
        private static List<JsonNode> Trace(string program, string input, out PhonixRun run)
        {
            run = new PhonixRun();
            run.Run(program, input, "--trace-json", "trace.jsonl");
            Assert.That(run.ExitCode, Is.EqualTo(0), run.Stderr);
            var lines = Lines(run);
            Assert.That((string) lines[0]["event"], Is.EqualTo("begin"));
            return lines.Skip(1).Select(JsonAssert.FileNames).ToList();
        }

        private static List<JsonNode> Trace(string program, string input)
        {
            return Trace(program, input, out _);
        }

        private static List<JsonNode> Lines(PhonixRun run)
        {
            return run.ReadFile("trace.jsonl")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(line => JsonNode.Parse(line))
                .ToList();
        }

        private static IEnumerable<string> Strings(IEnumerable<JsonNode> events, string key)
        {
            return events.Select(e => e[key]?.ToJsonString());
        }

        [Test]
        public void Header()
        {
            var run = new PhonixRun();
            run.Run(Inventory, "a\n", "--trace-json", "trace.jsonl");
            var header = Lines(run)[0];
            Assert.That((int) header["schemaVersion"], Is.EqualTo(1));
            Assert.That((string) header["phonixVersion"], Is.Not.Empty);
        }

        [Test]
        public void EachWordAndRuleApplication()
        {
            var events = Trace(Inventory + "rule voice t => d / a _ a\n", "ata\nta\n", out var run);
            Assert.That(run.Stdout, Is.EqualTo("ada\nta\n"));
            JsonAssert.Equal($$"""
                [
                    {"word": 0, "event": "input", "text": "ata", "segments": [{{A}}, {{T}}, {{A}}]},
                    {"word": 0, "event": "applied", "rule": "voice", "ruleIndex": 0, "file": "test.phonix", "line": 8,
                     "changed": {"start": 1, "beforeEnd": 2, "afterEnd": 2},
                     "before": [{{A}}, {{T}}, {{A}}], "after": [{{A}}, {{D}}, {{A}}]},
                    {"word": 0, "event": "output", "text": "ada", "segments": [{{A}}, {{D}}, {{A}}]},
                    {"word": 1, "event": "input", "text": "ta", "segments": [{{T}}, {{A}}]},
                    {"word": 1, "event": "output", "text": "ta", "segments": [{{T}}, {{A}}]}
                ]
                """, new JsonArray(events.ToArray()));
        }

        [Test]
        public void ChangedSpans()
        {
            var events = Trace(Inventory + """
                rule insert * => i / t _ $
                rule delete a => * / _ a
                rule same a => a
                """, "aat\n").Where(e => (string) e["event"] == "applied");
            Assert.That(Strings(events, "rule"), Is.EqualTo(new[] { "\"insert\"", "\"delete\"", "\"same\"" }));
            Assert.That(Strings(events, "changed"), Is.EqualTo(new[]
            {
                // aat -> aati: inserted at the end
                """{"start":3,"beforeEnd":3,"afterEnd":4}""",
                // aati -> ati: the first of the two a's is the one deleted
                """{"start":0,"beforeEnd":1,"afterEnd":0}""",
                // a rule that applies without changing anything
                """{"start":3,"beforeEnd":3,"afterEnd":3}""",
            }));
        }

        [Test]
        public void UnreadableWordIsAnError()
        {
            var events = Trace(Inventory, "a\n%\nt\n", out var run);
            Assert.That(run.Stdout, Is.EqualTo("a\n\nt\n"));
            Assert.That(events.Select(e => $"{e["word"]} {e["event"]}"),
                Is.EqualTo(new[] { "0 input", "0 output", "1 error", "2 input", "2 output" }));
            JsonAssert.Equal("""
                {"word": 1, "event": "error", "text": "%", "message": "Couldn't find symbol to match '%'"}
                """, events[2]);
            Assert.That(run.Stderr, Is.EqualTo("Couldn't find symbol to match '%'\n"));
        }

        [Test]
        public void Syllabified()
        {
            var events = Trace(Inventory + "syllable onset [+cons] nucleus [-cons] coda [+cons]\n", "tatat\n");
            JsonAssert.Equal("""
                {"word": 0, "event": "syllabified", "rule": "syllabify", "ruleIndex": 0, "file": "test.phonix", "line": 8,
                 "syllables": [{"onset": [0], "nucleus": [1], "coda": []}, {"onset": [2], "nucleus": [3], "coda": [4]}]}
                """, events[1]);
        }

        [Test]
        public void SyllablesRemoved()
        {
            // the second declaration finds no syllable, and so removes the first's
            var events = Trace(Inventory + "syllable nucleus a\nsyllable nucleus i\n", "a\n");
            JsonAssert.Equal("""
                [
                    {"word": 0, "event": "syllabified", "rule": "syllabify", "ruleIndex": 0, "file": "test.phonix", "line": 8,
                     "syllables": [{"onset": [], "nucleus": [0], "coda": []}]},
                    {"word": 0, "event": "syllabified", "rule": "syllabify", "ruleIndex": 1, "file": "test.phonix", "line": 9,
                     "syllables": []}
                ]
                """, new JsonArray(events.Skip(1).Take(2).ToArray()));
            Assert.That((string) events[3]["event"], Is.EqualTo("output"));
        }

        [Test]
        public void NoSyllablesFoundOrRemoved()
        {
            var events = Trace(Inventory + "syllable nucleus i\n", "a\n");
            Assert.That(events.Select(e => (string) e["event"]), Is.EqualTo(new[] { "input", "output" }));
        }

        [Test]
        public void PersistentRulesAreTracedWhereTheyApply()
        {
            var events = Trace(Inventory + """
                rule devoice (persist) d => t
                rule voice t => d / a _ a
                """, "ata\n").Where(e => (string) e["event"] == "applied");
            // the persistent rule undoes each application of the other
            Assert.That(Strings(events, "rule"), Is.EqualTo(new[] { "\"voice\"", "\"devoice\"" }));
            Assert.That(Strings(events, "ruleIndex"), Is.EqualTo(new[] { "1", "0" }));
        }

        [Test]
        public void UnspellableSegmentHasNoSymbol()
        {
            var events = Trace(Inventory + "rule r a => [+vc]\n", "a\n", out var run);
            JsonAssert.Equal("""
                {"word": 0, "event": "output", "text": "[-cons -hi +vc]",
                 "segments": [{"symbol": null, "features": {"cons": "-", "vc": "+", "hi": "-"}}]}
                """, events[2]);
            Assert.That(run.Stderr, Is.EqualTo("Unable to match any symbol to [-cons -hi +vc]\n"));
        }

        [Test]
        public void RulesFromImports()
        {
            var run = new PhonixRun();
            run.WriteFile("inv.phonix", Inventory + "rule voice t => d\n");
            run.Run("import inv.phonix\nrule raise a => i\n", "ta\n", "--trace-json", "trace.jsonl");
            var events = Lines(run).Select(JsonAssert.FileNames).Where(e => (string) e["event"] == "applied").ToList();
            Assert.That(events.Select(e => $"{e["rule"]} {e["ruleIndex"]} {e["file"]} {e["line"]}"),
                Is.EqualTo(new[] { "voice 0 inv.phonix 8", "raise 1 test.phonix 2" }));
        }

        [Test]
        public void IpaSymbolsAreWrittenAsUtf8()
        {
            var events = Trace(PhonixRun.StdImports + "import std.symbols.ipa\nrule r s => ʃ\n", "sa\n");
            Assert.That((string) events.Last()["text"], Is.EqualTo("ʃa"));
            Assert.That((string) events.Last()["segments"][0]["symbol"], Is.EqualTo("ʃ"));
        }

        [Test]
        public void TheOutputIsUnchanged()
        {
            var examples = Path.Combine(PhonixWrapper.RepoRoot, "examples");
            var input = File.ReadAllText(Path.Combine(examples, "romanian.input"));
            var run = new PhonixRun();
            run.RunArgs(input, Path.Combine(examples, "romanian.phonix"), "--trace-json", "trace.jsonl");
            var expected = new PhonixRun().RunArgs(input, Path.Combine(examples, "romanian.phonix"));
            Assert.That(run.Stdout, Is.EqualTo(expected.Stdout));
            Assert.That(run.Stderr, Is.EqualTo(expected.Stderr));

            var outputs = Lines(run).Where(e => (string) e["event"] == "output").Select(e => (string) e["text"]);
            Assert.That(outputs, Is.EqualTo(run.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries)));
        }

        [Test]
        public void ParseErrorsGiveNoEvents()
        {
            var run = new PhonixRun();
            run.Run("rule r a => \n", "a\n", "--trace-json", "trace.jsonl");
            Assert.That(run.ExitCode, Is.EqualTo(2));
            Assert.That(run.ReadFile("trace.jsonl"), Is.Empty);
        }

        [Test]
        public void FileIsRequired()
        {
            PhonixRun.Program(Inventory, "", "--trace-json")
                .Expect(1, "", "Argument required for --trace-json\n");
        }

        [TestCase("test.phonix", "Phonix file")]
        [TestCase("words.txt", "input file")]
        [TestCase("out.txt", "output file")]
        public void WouldOverwriteAnotherFile(string trace, string what)
        {
            var run = new PhonixRun();
            run.WriteFile("words.txt", "ta\n");
            run.Run(Inventory, "", "-i", "words.txt", "-o", "out.txt", "--trace-json", trace)
                .Expect(1, "", $"--trace-json {trace} would overwrite the {what}\n");
            Assert.That(run.ReadFile("test.phonix"), Is.EqualTo(Inventory));
            Assert.That(run.ReadFile("words.txt"), Is.EqualTo("ta\n"));
        }

        [Test]
        public void NotWithDumpJson()
        {
            PhonixRun.Program(Inventory, "", "--dump-json", "--trace-json", "trace.jsonl")
                .Expect(1, "", "--dump-json reads no words, so it can't be combined with --trace-json\n");
        }
    }
}
