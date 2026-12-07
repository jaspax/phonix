using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

namespace Phonix.Parse
{
    // For --check: finds the feature matrices in rules that can't match any
    // segment, because no symbol has the values they ask for (#34). The
    // usual cause is a value written as -f for segments that have no value
    // for f at all: a missing value isn't minus.
    //
    // A segment needn't be a symbol as declared: a diacritic or a rule can
    // give it a value no symbol has. So an element of a matrix counts as
    // matching anything if some diacritic or the action of some rule can
    // set the value it asks for.
    //
    // The matrices checked are those in each rule's match, context, excluded
    // context and filter, against the symbols the file finally declares, so
    // it's done once the whole file has been parsed. A warning is put where
    // it would have been had it been found as the rule was parsed.
    internal class UnmatchableTerms
    {
        private readonly Diagnostics _diagnostics;
        private readonly List<(JsonObject Rule, int Position)> _rules = new List<(JsonObject, int)>();

        private Dictionary<string, Feature> _features;
        private List<JsonObject> _symbols;
        // the values some diacritic or action can set, by feature
        private Dictionary<string, List<JsonNode>> _settable;
        // the features some action can set to any value
        private HashSet<string> _settableToAny;

        public UnmatchableTerms(PhonologyListing listing, Diagnostics diagnostics)
        {
            _diagnostics = diagnostics;
            listing.RuleDescribed += rule => _rules.Add((rule, diagnostics.Position((int) rule["line"])));
        }

        // Checks the rules described, now that `phono` is complete
        public void Check(Phonology phono)
        {
            _features = phono.FeatureSet.ToDictionary(f => f.Name);
            _symbols = phono.SymbolSet.Where(s => !(s is Diacritic))
                .Select(s => PhonologyListing.Features(s.FeatureMatrix)).ToList();
            _settable = new Dictionary<string, List<JsonNode>>();
            _settableToAny = new HashSet<string>();
            foreach (var diacritic in phono.SymbolSet.OfType<Diacritic>())
            {
                AddSettableFeatures(PhonologyListing.Features(diacritic.FeatureMatrix));
            }
            foreach (var (rule, _) in _rules.Where(r => (string) r.Rule["kind"] == "rule"))
            {
                AddSettable(rule["action"]);
            }

            // later positions first, so that inserting a warning doesn't move
            // the positions still to come
            var warnings = new List<(int Position, string File, int Line, string Message)>();
            foreach (var (rule, position) in _rules.Where(r => (string) r.Rule["kind"] == "rule"))
            {
                foreach (var message in Check(rule))
                {
                    warnings.Add((position, (string) rule["file"], (int) rule["line"], message));
                }
            }
            for (int i = warnings.Count - 1; i >= 0; i--)
            {
                var w = warnings[i];
                _diagnostics.InsertWarning(w.Position, w.File, w.Line, w.Message);
            }
        }

        private IEnumerable<string> Check(JsonObject rule)
        {
            var name = (string) rule["name"];
            if (rule["params"]?["filter"] is JsonObject filter && filter["elements"] is JsonArray)
            {
                var message = Unmatchable(filter);
                if (message != null)
                {
                    yield return $"In rule '{name}': the filter {message}";
                }
            }
            var terms = Terms(rule["match"])
                .Concat(Terms(rule["context"]?["left"])).Concat(Terms(rule["context"]?["right"]))
                .Concat(Terms(rule["excluded"]?["left"])).Concat(Terms(rule["excluded"]?["right"]));
            foreach (var term in terms)
            {
                var message = Unmatchable(term);
                if (message != null)
                {
                    yield return $"In rule '{name}': {message}";
                }
            }
        }

        // The matrices among these terms, including those in groups
        private static IEnumerable<JsonObject> Terms(JsonNode terms)
        {
            if (terms is not JsonArray array)
            {
                yield break;
            }
            foreach (var term in array.OfType<JsonObject>())
            {
                switch ((string) term["type"])
                {
                    case "matrix":
                        yield return term;
                        break;
                    case "group":
                        foreach (var inner in Terms(term["terms"]))
                        {
                            yield return inner;
                        }
                        break;
                }
            }
        }

        // Why a matrix can't match, or null if it can. The symbols are narrowed
        // down by each element in turn, and the element that leaves none is
        // the one named, with those before it.
        private string Unmatchable(JsonObject matrix)
        {
            var elements = matrix["elements"].AsArray().OfType<JsonObject>().ToList();
            IEnumerable<JsonObject> candidates = _symbols;
            for (int i = 0; i < elements.Count; i++)
            {
                var element = elements[i];
                if (Settable(element))
                {
                    continue;
                }
                candidates = candidates.Where(symbol => Matches(element, symbol)).ToList();
                if (!candidates.Any())
                {
                    var before = elements.Take(i).Where(e => !Settable(e)).Select(Written).ToList();
                    return string.Format("{0} matches no symbol, since no symbol {1}has {2}",
                        (string) matrix["written"],
                        before.Count > 0 ? "with " + string.Join(" ", before) + " " : "",
                        Written(element));
                }
            }
            return null;
        }

        // Whether `symbol` (its features) has the value `element` asks for
        private bool Matches(JsonObject element, JsonObject symbol)
        {
            if (element["tier"] != null || !_features.TryGetValue((string) element["feature"], out var feature))
            {
                // a syllable tier: not a feature of a symbol
                return true;
            }
            var value = element["value"];
            if (element["op"] is JsonNode op)
            {
                return Compare((string) op, symbol[feature.Name], (int) value);
            }
            if (value is JsonValue v && v.TryGetValue(out string str) && str == "$")
            {
                // a variable matches any value
                return true;
            }
            if (feature is NodeFeature node)
            {
                // a node is present if any of its features has a value
                var present = Leaves(node).Any(f => symbol[f.Name] != null);
                return value == null ? !present : present;
            }
            return JsonNode.DeepEquals(symbol[feature.Name], value);
        }

        // Whether a scalar `value` (null for none) satisfies `op` `cmp`. A
        // missing value satisfies only <>, as when a rule is applied.
        private static bool Compare(string op, JsonNode value, int cmp)
        {
            if (value == null)
            {
                return op == "<>";
            }
            int val = (int) value;
            return op switch
            {
                "<" => val < cmp,
                "<=" => val <= cmp,
                ">" => val > cmp,
                ">=" => val >= cmp,
                "<>" => val != cmp,
                _ => true,
            };
        }

        // Whether some diacritic or action can give a segment the value
        // `element` asks for
        private bool Settable(JsonObject element)
        {
            if (element["tier"] != null || !_features.TryGetValue((string) element["feature"], out var feature))
            {
                return false;
            }
            IEnumerable<Feature> features = feature is NodeFeature node ? Leaves(node) : new[] { feature };
            foreach (var f in features)
            {
                if (_settableToAny.Contains(f.Name))
                {
                    return true;
                }
                if (_settable.TryGetValue(f.Name, out var values))
                {
                    var settable = new JsonObject();
                    foreach (var value in values)
                    {
                        settable[f.Name] = value?.DeepClone();
                        if (feature is NodeFeature
                            ? (element["value"] == null) == (value == null)
                            : Matches(element, settable))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // Records the values that the terms of an action can set
        private void AddSettable(JsonNode terms)
        {
            foreach (var term in (terms as JsonArray ?? new JsonArray()).OfType<JsonObject>())
            {
                if (term["elements"] is JsonArray elements)
                {
                    foreach (var element in elements.OfType<JsonObject>())
                    {
                        AddSettableElement(element);
                    }
                }
                else if (term["features"] is JsonObject features)
                {
                    AddSettableFeatures(features);
                }
            }
        }

        // Records the values of a symbol or diacritic
        private void AddSettableFeatures(JsonObject features)
        {
            foreach (var (name, value) in features)
            {
                AddSettableValue(name, value);
            }
        }

        private void AddSettableElement(JsonObject element)
        {
            if (element["tier"] != null || !_features.TryGetValue((string) element["feature"], out var feature))
            {
                return;
            }
            var value = element["value"];
            bool any = element["op"] != null
                || (value is JsonValue v && v.TryGetValue(out string str) && str == "$");
            IEnumerable<Feature> features = feature is NodeFeature node ? Leaves(node) : new[] { feature };
            foreach (var f in features)
            {
                if (any)
                {
                    _settableToAny.Add(f.Name);
                }
                else
                {
                    // a node in an action can only be removed (*Node)
                    AddSettableValue(f.Name, feature is NodeFeature ? null : value);
                }
            }
        }

        private void AddSettableValue(string feature, JsonNode value)
        {
            if (!_settable.TryGetValue(feature, out var values))
            {
                _settable[feature] = values = new List<JsonNode>();
            }
            values.Add(value?.DeepClone());
        }

        // The features under a node, through any nodes beneath it
        private static IEnumerable<Feature> Leaves(NodeFeature node)
        {
            foreach (var child in node.Children)
            {
                if (child is NodeFeature inner)
                {
                    foreach (var leaf in Leaves(inner))
                    {
                        yield return leaf;
                    }
                }
                else
                {
                    yield return child;
                }
            }
        }

        // An element as it would be written in a matrix
        private static string Written(JsonObject element)
        {
            var name = (string) (element["feature"] ?? element["tier"]);
            var value = element["value"];
            if (element["op"] is JsonNode op)
            {
                var o = (string) op;
                return o == "+" || o == "-" ? $"{name}={o}{value}" : $"{name}{o}{value}";
            }
            if (element["tier"] != null)
            {
                return value == null ? $"<*{name}>" : $"<{name}>";
            }
            if (value == null)
            {
                return "*" + name;
            }
            var str = value.GetValueKind() == System.Text.Json.JsonValueKind.String ? (string) value : null;
            return str switch
            {
                "+" or "-" or "$" => str + name,
                "present" => name,
                _ => $"{name}={value.ToJsonString()}",
            };
        }
    }
}
