using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Phonix.Parse
{
    // The compiled phonology as JSON, for --dump-json: the features, symbols,
    // feature value groups and rules of a Phonix file and its imports. The
    // format is described in the manual (doc/src/json.md); bump SchemaVersion
    // when changing it incompatibly.
    //
    // Rules and feature value groups are described as they're parsed, by
    // DeclarationRecorder, since the model keeps neither how they were
    // written nor where. Features and symbols are taken from the finished
    // phonology, since a later declaration can replace an earlier one; only
    // where each was declared is recorded while parsing.
    internal class PhonologyListing
    {
        public const int SchemaVersion = 1;

        private readonly Phonology _phono;

        private readonly List<string> _files = new List<string>();
        private readonly Dictionary<string, List<string>> _imports = new Dictionary<string, List<string>>();
        private readonly Dictionary<Feature, (string File, int Line)> _featureSources = new Dictionary<Feature, (string, int)>();
        private readonly Dictionary<Symbol, (string File, int Line)> _symbolSources = new Dictionary<Symbol, (string, int)>();
        private readonly JsonArray _groups = new JsonArray();
        private readonly JsonArray _rules = new JsonArray();
        private readonly Dictionary<AbstractRule, int> _ruleIndexes = new Dictionary<AbstractRule, int>();
        private AbstractRule _definedRule;

        public PhonologyListing(Phonology phono)
        {
            _phono = phono;
            _phono.RuleSet.RuleDefined += rule => _definedRule = rule;
        }

        // A file imported more than once is listed once, with the imports of
        // one parse of it (every parse imports the same files).
        public void BeginFile(string file)
        {
            if (!_imports.ContainsKey(file))
            {
                _files.Add(file);
            }
            _imports[file] = new List<string>();
        }

        public void AddImport(string file, string imported)
        {
            _imports[file].Add(imported);
        }

        // Features keep their first declaration (FeatureSet ignores another
        // of the same type); a redefined symbol is a new Symbol.
        public void FeatureDeclared(Feature feature, string file, int line)
        {
            _featureSources.TryAdd(feature, (file, line));
        }

        public void SymbolDeclared(Symbol symbol, string file, int line)
        {
            _symbolSources[symbol] = (file, line);
        }

        public void AddFeatureValueGroup(JsonObject group)
        {
            _groups.Add((JsonNode) group);
        }

        // The rule added to the phonology since the last call, if any: the one
        // a rule or syllable declaration that has just been parsed defined.
        public AbstractRule TakeDefinedRule()
        {
            var rule = _definedRule;
            _definedRule = null;
            return rule;
        }

        // Rules are numbered in the order they're declared, imports included.
        public int NextRuleIndex
        {
            get { return _rules.Count; }
        }

        // Raised with the description of each rule as it's added
        public event Action<JsonObject> RuleDescribed;

        public void AddRule(AbstractRule rule, JsonObject description)
        {
            _ruleIndexes[rule] = _rules.Count;
            _rules.Add((JsonNode) description);
            RuleDescribed?.Invoke(description);
        }

        // Where a rule was declared, and its index in the rules array
        public bool TryGetRule(AbstractRule rule, out int index, out string file, out int line)
        {
            if (_ruleIndexes.TryGetValue(rule, out index))
            {
                file = (string) _rules[index]["file"];
                line = (int) _rules[index]["line"];
                return true;
            }
            file = null;
            line = 0;
            return false;
        }

        public void Write(Stream output)
        {
            var root = new JsonObject
            {
                ["schemaVersion"] = SchemaVersion,
                ["phonixVersion"] = Shell.Version,
                ["files"] = new JsonArray(_files.Select(file => (JsonNode) new JsonObject
                {
                    ["path"] = file,
                    ["imports"] = new JsonArray(_imports[file].Select(i => (JsonNode) i).ToArray()),
                }).ToArray()),
                ["features"] = new JsonArray(_phono.FeatureSet.Select(Describe).ToArray()),
                ["symbols"] = new JsonArray(_phono.SymbolSet.Select(Describe).ToArray()),
                ["featureValueGroups"] = _groups,
                ["rules"] = _rules,
            };

            var options = new JsonWriterOptions
            {
                Indented = true,
                // write symbols as themselves, not as \u escapes
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            };
            using (var writer = new Utf8JsonWriter(output, options))
            {
                root.WriteTo(writer);
            }
            output.WriteByte((byte) '\n');
        }

        private JsonNode Describe(Feature feature)
        {
            var obj = new JsonObject { ["name"] = feature.Name };
            switch (feature)
            {
                case BinaryFeature:
                    obj["type"] = "binary";
                    break;
                case UnaryFeature:
                    obj["type"] = "unary";
                    break;
                case ScalarFeature scalar:
                    obj["type"] = "scalar";
                    obj["min"] = scalar.Min;
                    obj["max"] = scalar.Max;
                    break;
                case NodeFeature node:
                    obj["type"] = "node";
                    obj["children"] = new JsonArray(node.Children.Select(c => (JsonNode) c.Name).ToArray());
                    break;
            }
            AddSource(obj, _featureSources, feature);
            return obj;
        }

        private JsonNode Describe(Symbol symbol)
        {
            var obj = new JsonObject
            {
                ["symbol"] = symbol.Label,
                ["diacritic"] = symbol is Diacritic,
                ["features"] = Features(symbol.FeatureMatrix),
            };
            AddSource(obj, _symbolSources, symbol);
            return obj;
        }

        private static void AddSource<T>(JsonObject obj, Dictionary<T, (string File, int Line)> sources, T key)
        {
            if (sources.TryGetValue(key, out var source))
            {
                obj["file"] = source.File;
                obj["line"] = source.Line;
            }
        }

        // A feature matrix as an object of feature names to values
        public static JsonObject Features(FeatureMatrix matrix)
        {
            var obj = new JsonObject();
            foreach (var fv in matrix)
            {
                obj[fv.Feature.Name] = Value(fv);
            }
            return obj;
        }

        // A concrete feature value: "+" or "-" for a binary feature, "present"
        // for a unary one, a number for a scalar one, or null for none
        public static JsonNode Value(FeatureValue fv)
        {
            var feature = fv.Feature;
            if (ReferenceEquals(fv, feature.NullValue))
            {
                return null;
            }
            switch (feature)
            {
                case BinaryFeature binary:
                    return ReferenceEquals(fv, binary.PlusValue) ? "+" : "-";
                case UnaryFeature:
                    return "present";
                case ScalarFeature:
                    return ScalarFeature.IntValue(fv);
                default:
                    throw new InvalidOperationException("Unexpected value " + fv + " of feature " + feature.Name);
            }
        }
    }
}
