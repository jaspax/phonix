using System;
using System.Linq;
using System.Text.Json.Nodes;

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    // --dump-json: the compiled phonology as JSON (manual §"JSON output", #28)
    [TestFixture]
    public class DumpJsonTest
    {
        private const string Inventory = """
            feature cons
            feature syll
            feature vc
            feature nas (type=unary)
            feature tone (type=scalar min=1 max=3)
            feature len (type=scalar)
            feature Lar (type=node children=vc,nas)
            symbol a [-cons +syll tone=1]
            symbol t [+cons -syll -vc]
            symbol d [+cons -syll +vc]
            symbol ~ (diacritic) [nas]

            """;

        // runs --dump-json on `program`, which can import inv.phonix
        private static JsonNode Dump(string program)
        {
            var run = new PhonixRun();
            run.WriteFile("inv.phonix", Inventory);
            run.Run(program, "", "--dump-json");
            Assert.That(run.Stderr, Is.Empty);
            Assert.That(run.ExitCode, Is.EqualTo(0));
            return JsonNode.Parse(run.Stdout);
        }

        private static void AssertJson(string expected, JsonNode actual)
        {
            var expectedNode = JsonNode.Parse(expected);
            Assert.That(JsonNode.DeepEquals(expectedNode, actual), Is.True,
                "expected\n" + expectedNode.ToJsonString() + "\nbut was\n" + actual.ToJsonString());
        }

        [Test]
        public void FilesAndVersions()
        {
            var run = new PhonixRun();
            // (not Inventory, which declares nas with a type that std.features doesn't)
            run.WriteFile("tone.phonix", "feature tone (type=scalar min=1 max=3)\n");
            run.Run("import tone.phonix\nimport std.features\n", "", "--dump-json");
            var dump = JsonNode.Parse(run.Stdout);

            Assert.That((int) dump["schemaVersion"], Is.EqualTo(1));
            Assert.That((string) dump["phonixVersion"], Is.Not.Empty);
            AssertJson($$"""
                [
                    {"path": {{JsonValue.Create(run.PhonixFile).ToJsonString()}}, "imports": ["tone.phonix", "std.features"]},
                    {"path": "tone.phonix", "imports": []},
                    {"path": "std.features", "imports": []}
                ]
                """, dump["files"]);
        }

        [Test]
        public void FileImportedTwiceIsListedOnce()
        {
            var run = new PhonixRun();
            run.WriteFile("a.phonix", "import b.phonix\n");
            run.WriteFile("b.phonix", "feature f\n");
            run.Run("import a.phonix\nimport a.phonix\n", "", "--dump-json");
            AssertJson($$"""
                [
                    {"path": {{JsonValue.Create(run.PhonixFile).ToJsonString()}}, "imports": ["a.phonix", "a.phonix"]},
                    {"path": "a.phonix", "imports": ["b.phonix"]},
                    {"path": "b.phonix", "imports": []}
                ]
                """, JsonNode.Parse(run.Stdout)["files"]);
        }

        [Test]
        public void Features()
        {
            var features = Dump("import inv.phonix\n")["features"];
            AssertJson("""
                [
                    {"name": "cons", "type": "binary", "file": "inv.phonix", "line": 1},
                    {"name": "syll", "type": "binary", "file": "inv.phonix", "line": 2},
                    {"name": "vc", "type": "binary", "file": "inv.phonix", "line": 3},
                    {"name": "nas", "type": "unary", "file": "inv.phonix", "line": 4},
                    {"name": "tone", "type": "scalar", "min": 1, "max": 3, "file": "inv.phonix", "line": 5},
                    {"name": "len", "type": "scalar", "min": 0, "max": null, "file": "inv.phonix", "line": 6},
                    {"name": "Lar", "type": "node", "children": ["vc", "nas"], "file": "inv.phonix", "line": 7}
                ]
                """, features);
        }

        [Test]
        public void Symbols()
        {
            var symbols = Dump("import inv.phonix\nsymbol e [-cons +syll tone=2]\n")["symbols"];
            AssertJson("""
                [
                    {"symbol": "a", "diacritic": false, "features": {"cons": "-", "syll": "+", "tone": 1}, "file": "inv.phonix", "line": 8},
                    {"symbol": "t", "diacritic": false, "features": {"cons": "+", "syll": "-", "vc": "-"}, "file": "inv.phonix", "line": 9},
                    {"symbol": "d", "diacritic": false, "features": {"cons": "+", "syll": "-", "vc": "+"}, "file": "inv.phonix", "line": 10},
                    {"symbol": "e", "diacritic": false, "features": {"cons": "-", "syll": "+", "tone": 2}, "file": "test.phonix", "line": 2},
                    {"symbol": "~", "diacritic": true, "features": {"nas": "present"}, "file": "inv.phonix", "line": 11}
                ]
                """, FileNames(symbols));
        }

        [Test]
        public void FeatureValueGroups()
        {
            var groups = Dump("import inv.phonix\nfeature [V] [-cons +syll]\n")["featureValueGroups"];
            AssertJson("""
                [
                    {"name": "V", "file": "test.phonix", "line": 2, "written": "[-cons +syll]",
                     "elements": [{"feature": "cons", "value": "-"}, {"feature": "syll", "value": "+"}]}
                ]
                """, FileNames(groups));
        }

        [Test]
        public void RuleWithEveryPart()
        {
            var rules = Dump("""
                import inv.phonix
                feature [V] [-cons +syll]
                rule r1 (direction=right-to-left applicationRate=0.5 filter=a)
                    [[V] tone<3] => [tone=+1] / ([+cons])* _ (t)+ // $ (d) _ $
                """)["rules"];
            AssertJson("""
                [{
                    "index": 0, "kind": "rule", "name": "r1", "file": "test.phonix", "line": 3,
                    "written": "rule r1 (direction=right-to-left applicationRate=0.5 filter=a)\n    [[V] tone<3] => [tone=+1] / ([+cons])* _ (t)+ // $ (d) _ $",
                    "params": {
                        "direction": "right-to-left", "persist": false, "applicationRate": 0.5,
                        "filter": {"written": "a", "elements": [
                            {"feature": "cons", "value": "-", "symbol": "a"},
                            {"feature": "syll", "value": "+", "symbol": "a"},
                            {"feature": "tone", "value": 1, "symbol": "a"}]}
                    },
                    "match": [{"type": "matrix", "written": "[[V] tone<3]", "elements": [
                        {"feature": "cons", "value": "-", "group": "V"},
                        {"feature": "syll", "value": "+", "group": "V"},
                        {"feature": "tone", "op": "<", "value": 3}]}],
                    "action": [{"type": "matrix", "written": "[tone=+1]", "elements": [{"feature": "tone", "op": "+", "value": 1}]}],
                    "context": {
                        "leftBoundary": false,
                        "left": [{"type": "group", "repeat": "*", "terms": [
                            {"type": "matrix", "written": "[+cons]", "elements": [{"feature": "cons", "value": "+"}]}]}],
                        "right": [{"type": "group", "repeat": "+", "terms": [
                            {"type": "symbol", "written": "t", "features": {"cons": "+", "syll": "-", "vc": "-"}}]}],
                        "rightBoundary": false
                    },
                    "excluded": {
                        "leftBoundary": true,
                        "left": [{"type": "group", "repeat": "?", "terms": [
                            {"type": "symbol", "written": "d", "features": {"cons": "+", "syll": "-", "vc": "+"}}]}],
                        "right": [],
                        "rightBoundary": true
                    }
                }]
                """, FileNames(rules));
        }

        [Test]
        public void MatrixValues()
        {
            var rule = Dump("""
                import inv.phonix
                rule r * => [(t) $vc len=-1] / [$vc] _ [<*coda> <onset> Lar *nas tone>=2 tone<>1 tone<=3 tone>1 tone=2]
                """)["rules"][0];
            AssertJson("""
                [{"type": "null"}]
                """, rule["match"]);
            AssertJson("""
                [{"type": "matrix", "written": "[(t) $vc len=-1]", "elements": [
                    {"feature": "cons", "value": "+", "symbol": "t"},
                    {"feature": "syll", "value": "-", "symbol": "t"},
                    {"feature": "vc", "value": "-", "symbol": "t"},
                    {"feature": "vc", "value": "$"},
                    {"feature": "len", "op": "-", "value": 1}]}]
                """, rule["action"]);
            AssertJson("""
                [
                    {"tier": "coda", "value": null},
                    {"tier": "onset", "value": "present"},
                    {"feature": "Lar", "value": "present"},
                    {"feature": "nas", "value": null},
                    {"feature": "tone", "op": ">=", "value": 2},
                    {"feature": "tone", "op": "<>", "value": 1},
                    {"feature": "tone", "op": "<=", "value": 3},
                    {"feature": "tone", "op": ">", "value": 1},
                    {"feature": "tone", "value": 2}
                ]
                """, rule["context"]["right"][0]["elements"]);
        }

        [Test]
        public void SymbolStringsAreATermPerSymbol()
        {
            var rule = Dump("import inv.phonix\nrule r ta~ => d a\n")["rules"][0];
            AssertJson("""
                [
                    {"type": "symbol", "written": "t", "features": {"cons": "+", "syll": "-", "vc": "-"}},
                    {"type": "symbol", "written": "a~", "features": {"cons": "-", "syll": "+", "tone": 1, "nas": "present"}}
                ]
                """, rule["match"]);
            AssertJson("""
                [
                    {"type": "symbol", "written": "d", "features": {"cons": "+", "syll": "-", "vc": "+"}},
                    {"type": "symbol", "written": "a", "features": {"cons": "-", "syll": "+", "tone": 1}}
                ]
                """, rule["action"]);
        }

        [Test]
        public void RulesInDeclarationOrderWithPersistentRulesFlagged()
        {
            // a persistent rule applies throughout, wherever it's declared; a
            // redefined name is still a separate rule
            var run = new PhonixRun();
            run.WriteFile("inv.phonix", Inventory);
            run.WriteFile("more.phonix", "rule from-import t => d\n");
            run.Run("""
                import inv.phonix
                rule first t => d
                rule always (persist) d => t
                import more.phonix
                rule first d => t
                syllable onset [+cons] nucleus [+syll]
                """, "", "--dump-json");
            Assert.That(run.ExitCode, Is.EqualTo(0));
            Assert.That(run.Stderr, Is.EqualTo("Rule first redefined\n"));

            var rules = JsonNode.Parse(run.Stdout)["rules"].AsArray();
            Assert.That(rules.Select(r => (int) r["index"]), Is.EqualTo(new[] { 0, 1, 2, 3, 4 }));
            Assert.That(rules.Select(r => (string) r["name"]), Is.EqualTo(new[] { "first", "always", "from-import", "first", "syllabify" }));
            Assert.That(rules.Select(r => (string) r["kind"]), Is.EqualTo(new[] { "rule", "rule", "rule", "rule", "syllable" }));
            Assert.That(rules.Select(r => (bool) r["params"]["persist"]), Is.EqualTo(new[] { false, true, false, false, false }));
            Assert.That(rules.Select(r => System.IO.Path.GetFileName((string) r["file"])),
                Is.EqualTo(new[] { "test.phonix", "test.phonix", "more.phonix", "test.phonix", "test.phonix" }));
            Assert.That(rules.Select(r => (int) r["line"]), Is.EqualTo(new[] { 2, 3, 1, 5, 6 }));
        }

        [Test]
        public void Syllable()
        {
            var rule = Dump("""
                import inv.phonix
                syllable (onsetRequired nucleusPreference=left persist) onset [+cons] (t) onset d nucleus [+syll] coda [+cons]
                """)["rules"][0];
            AssertJson("""
                {
                    "index": 0, "kind": "syllable", "name": "syllabify", "file": "test.phonix", "line": 2,
                    "written": "syllable (onsetRequired nucleusPreference=left persist) onset [+cons] (t) onset d nucleus [+syll] coda [+cons]",
                    "params": {"onsetRequired": true, "codaRequired": false, "nucleusPreference": "left", "persist": true},
                    "onsets": [
                        [{"type": "matrix", "written": "[+cons]", "elements": [{"feature": "cons", "value": "+"}]},
                         {"type": "group", "repeat": "?", "terms": [{"type": "symbol", "written": "t", "features": {"cons": "+", "syll": "-", "vc": "-"}}]}],
                        [{"type": "symbol", "written": "d", "features": {"cons": "+", "syll": "-", "vc": "+"}}]
                    ],
                    "nuclei": [[{"type": "matrix", "written": "[+syll]", "elements": [{"feature": "syll", "value": "+"}]}]],
                    "codas": [[{"type": "matrix", "written": "[+cons]", "elements": [{"feature": "cons", "value": "+"}]}]]
                }
                """, FileNames(rule));
        }

        [Test]
        public void IpaSymbolsAreWrittenAsUtf8()
        {
            // via -o, so that the test doesn't depend on the console encoding
            var run = new PhonixRun();
            run.Run("import std.features\nimport std.symbols.ipa\nrule r ʃ => s\n", "", "--dump-json", "-o", "out.json")
                .Expect(0, "", "");
            var text = run.ReadFile("out.json");
            Assert.That(text, Does.Contain("\"written\": \"ʃ\""));
            Assert.That((string) JsonNode.Parse(text)["rules"][0]["match"][0]["written"], Is.EqualTo("ʃ"));
        }

        [Test]
        public void ReadsNoInput()
        {
            var run = PhonixRun.Program(PhonixRun.StdImports + "rule r a => b\n", "a\n", "--dump-json");
            Assert.That(run.ExitCode, Is.EqualTo(0));
            Assert.That(run.Stdout, Does.StartWith("{"));
            Assert.That(JsonNode.Parse(run.Stdout)["rules"].AsArray().Count, Is.EqualTo(1));
        }

        [Test]
        public void ParseErrorsGiveNoJson()
        {
            PhonixRun.Program(PhonixRun.StdImports + "rule r a => b c\n", "", "--dump-json")
                .ExpectParseErrors("3: Unbalanced rule action (1 segments before '=>', 2 segments after)");
        }

        [Test]
        public void RomanianExample()
        {
            var run = new PhonixRun();
            run.RunArgs("", System.IO.Path.Combine(PhonixWrapper.RepoRoot, "examples", "romanian.phonix"), "--dump-json");
            Assert.That(run.ExitCode, Is.EqualTo(0));
            var rules = JsonNode.Parse(run.Stdout)["rules"].AsArray();
            Assert.That(rules.Count, Is.EqualTo(26));
            Assert.That((string) rules[0]["name"], Is.EqualTo("make-semivowels"));
            Assert.That((string) rules[25]["name"], Is.EqualTo("drop-central-vocoids"));
        }

        // The run's own file is written with its full path: replace it with
        // its name, so that expectations needn't know the temp directory.
        private static JsonNode FileNames(JsonNode node)
        {
            switch (node)
            {
                case JsonObject obj:
                    foreach (var key in obj.Select(p => p.Key).ToList())
                    {
                        if (key == "file")
                        {
                            obj[key] = System.IO.Path.GetFileName((string) obj[key]);
                        }
                        else
                        {
                            FileNames(obj[key]);
                        }
                    }
                    break;
                case JsonArray array:
                    foreach (var item in array)
                    {
                        FileNames(item);
                    }
                    break;
            }
            return node;
        }
    }
}
