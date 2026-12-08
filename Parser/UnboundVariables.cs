using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

namespace Phonix.Parse
{
    // For --check: finds the variables ($feature) in a rule's action that
    // appear in neither its match nor its context. A variable takes its
    // value where it's matched, so these have none, and the rule leaves the
    // segment whose action uses one unchanged (with a warning each time it
    // applies). The excluded
    // context doesn't count: the rule only applies when it doesn't match.
    internal static class UnboundVariables
    {
        // Checks each rule as the listing describes it
        public static void CheckEach(PhonologyListing listing, Diagnostics diagnostics)
        {
            listing.RuleDescribed += rule => Check(rule, diagnostics);
        }

        // Checks a rule's description, as --dump-json gives it
        private static void Check(JsonObject rule, Diagnostics diagnostics)
        {
            if ((string) rule["kind"] != "rule")
            {
                return;
            }
            var bound = new HashSet<string>(Variables(rule["match"]).Concat(Variables(rule["context"])));
            foreach (var name in Variables(rule["action"]).Distinct().Where(name => !bound.Contains(name)))
            {
                diagnostics.Warning((string) rule["file"], (int) rule["line"], string.Format(
                    "In rule '{0}': variable ${1} appears in the action but not in the match or context, so it has no value",
                    (string) rule["name"], name));
            }
        }

        // The features of the variables among the elements of these terms,
        // in order, including those in feature value groups
        private static IEnumerable<string> Variables(JsonNode node)
        {
            switch (node)
            {
                case JsonObject obj:
                    if (obj["value"] is JsonValue value && value.TryGetValue(out string str) && str == "$"
                        && obj["feature"] is JsonValue feature)
                    {
                        yield return (string) feature;
                    }
                    foreach (var child in obj.Select(pair => pair.Value))
                    {
                        foreach (var name in Variables(child))
                        {
                            yield return name;
                        }
                    }
                    break;

                case JsonArray array:
                    foreach (var item in array)
                    {
                        foreach (var name in Variables(item))
                        {
                            yield return name;
                        }
                    }
                    break;
            }
        }
    }
}
