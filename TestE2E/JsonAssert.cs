using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    // Helpers for the tests of Phonix's JSON output
    internal static class JsonAssert
    {
        private static readonly JsonSerializerOptions Readable = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        internal static void Equal(string expected, JsonNode actual)
        {
            var expectedNode = JsonNode.Parse(expected);
            Assert.That(JsonNode.DeepEquals(expectedNode, actual), Is.True,
                "expected\n" + expectedNode.ToJsonString(Readable) + "\nbut was\n" + actual?.ToJsonString(Readable));
        }

        // The run's own file is written with its full path: replace it with
        // its name, so that expectations needn't know the temp directory.
        internal static JsonNode FileNames(JsonNode node)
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
