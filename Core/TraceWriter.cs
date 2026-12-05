using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Phonix.Parse;

namespace Phonix
{
    // The rule-application trace as JSON Lines, for --trace-json: one event
    // per line, for each input word in turn. The format is described in the
    // manual (doc/src/json.md); bump SchemaVersion when changing it
    // incompatibly.
    internal class TraceWriter : IDisposable
    {
        public const int SchemaVersion = 1;

        private readonly Stream _stream;
        private readonly Utf8JsonWriter _writer;
        private readonly Phonology _phono;
        private readonly PhonologyListing _listing;

        // the input line of the current word, and the word as of the last
        // event: each segment, with the matrix it had then (a segment's
        // matrix is replaced, never changed, when a rule changes it)
        private int _word;
        private List<(Segment Segment, FeatureMatrix Matrix)> _last;

        // For each syllable declaration being applied (they can nest, when
        // one is persistent): whether the word had syllables when it began,
        // and whether it has applied.
        private readonly Stack<(bool HadSyllables, bool Applied)> _syllabifying = new Stack<(bool, bool)>();

        public TraceWriter(Stream stream, Phonology phono, PhonologyListing listing)
        {
            _stream = stream;
            _writer = new Utf8JsonWriter(stream, new JsonWriterOptions
            {
                // write symbols as themselves, not as \u escapes
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            });
            _phono = phono;
            _listing = listing;

            Write(new JsonObject
            {
                ["event"] = "begin",
                ["schemaVersion"] = SchemaVersion,
                ["phonixVersion"] = Shell.Version,
            });
            _phono.RuleSet.RuleEntered += OnRuleEntered;
            _phono.RuleSet.RuleApplied += OnRuleApplied;
            _phono.RuleSet.RuleExited += OnRuleExited;
        }

        public void Input(int index, string text, Word word)
        {
            _word = index;
            _last = Snapshot(word);
            _syllabifying.Clear();
            var ev = Event("input");
            ev["text"] = text;
            ev["segments"] = Segments(_last);
            Write(ev);
        }

        public void Error(int index, string text, string message)
        {
            _word = index;
            _last = null;
            var ev = Event("error");
            ev["text"] = text;
            ev["message"] = message;
            Write(ev);
        }

        public void Output(string text, Word word)
        {
            var ev = Event("output");
            ev["text"] = text;
            ev["segments"] = Segments(Snapshot(word));
            Write(ev);
            _last = null;
        }

        private void OnRuleEntered(AbstractRule rule, Word word)
        {
            if (_last != null && !(rule is Rule))
            {
                _syllabifying.Push((word.Any(seg => seg.HasAncestor(Tier.Syllable)), false));
            }
        }

        private void OnRuleApplied(AbstractRule rule, Word word, WordSlice slice)
        {
            if (_last == null)
            {
                return;
            }

            if (rule is Rule)
            {
                var after = Snapshot(word);
                var ev = RuleEvent("applied", rule);
                ev["changed"] = Changed(_last, after);
                ev["before"] = Segments(_last);
                ev["after"] = Segments(after);
                Write(ev);
                _last = after;
            }
            else
            {
                _syllabifying.Push((_syllabifying.Pop().HadSyllables, true));
                Syllabified(rule, word);
            }
        }

        // A syllable declaration that finds no syllable doesn't apply, but it
        // still removes any syllables the word had.
        private void OnRuleExited(AbstractRule rule, Word word)
        {
            if (_last != null && !(rule is Rule))
            {
                var (hadSyllables, applied) = _syllabifying.Pop();
                if (hadSyllables && !applied)
                {
                    Syllabified(rule, word);
                }
            }
        }

        // syllabification changes no segment, only the syllables they belong to
        private void Syllabified(AbstractRule rule, Word word)
        {
            var ev = RuleEvent("syllabified", rule);
            ev["syllables"] = Syllables(word);
            Write(ev);
        }

        private JsonObject RuleEvent(string name, AbstractRule rule)
        {
            var ev = Event(name);
            ev["rule"] = rule.Name;
            if (_listing.TryGetRule(rule, out int index, out string file, out int line))
            {
                ev["ruleIndex"] = index;
                ev["file"] = file;
                ev["line"] = line;
            }
            return ev;
        }

        private JsonObject Event(string name)
        {
            return new JsonObject
            {
                ["word"] = _word,
                ["event"] = name,
            };
        }

        private void Write(JsonObject ev)
        {
            ev.WriteTo(_writer);
            _writer.Flush();
            _writer.Reset();
            _stream.WriteByte((byte) '\n');
        }

        private static List<(Segment, FeatureMatrix)> Snapshot(Word word)
        {
            return word.Select(seg => (seg, seg.Matrix)).ToList();
        }

        // The span that a rule application changed: segments [start,
        // beforeEnd) of the word before it became [start, afterEnd) after it.
        // A segment is unchanged if it's the same segment, with the same
        // features, so that deleting one of two identical segments shows
        // which one went.
        private static JsonObject Changed(List<(Segment Segment, FeatureMatrix Matrix)> before, List<(Segment Segment, FeatureMatrix Matrix)> after)
        {
            bool Same((Segment Segment, FeatureMatrix Matrix) a, (Segment Segment, FeatureMatrix Matrix) b)
            {
                return a.Segment == b.Segment && a.Matrix.Equals(b.Matrix);
            }

            int start = 0;
            while (start < before.Count && start < after.Count && Same(before[start], after[start]))
            {
                start++;
            }
            int beforeEnd = before.Count;
            int afterEnd = after.Count;
            while (beforeEnd > start && afterEnd > start && Same(before[beforeEnd - 1], after[afterEnd - 1]))
            {
                beforeEnd--;
                afterEnd--;
            }
            return new JsonObject
            {
                ["start"] = start,
                ["beforeEnd"] = beforeEnd,
                ["afterEnd"] = afterEnd,
            };
        }

        // Each segment's symbol, or null if none matches, and its features
        private JsonArray Segments(List<(Segment Segment, FeatureMatrix Matrix)> segments)
        {
            return new JsonArray(segments.Select(seg => (JsonNode) new JsonObject
            {
                ["symbol"] = _phono.SymbolSet.TrySpell(seg.Matrix)?.Label,
                ["features"] = PhonologyListing.Features(seg.Matrix),
            }).ToArray());
        }

        // The word's syllables, in order, each giving the indexes of the
        // segments in its onset, nucleus and coda
        private static JsonArray Syllables(Word word)
        {
            var syllables = new List<(Segment Syllable, JsonObject Json)>();
            int i = 0;
            foreach (var seg in word)
            {
                var syllable = seg.FindAncestors(Tier.Syllable).FirstOrDefault();
                if (syllable != null)
                {
                    if (syllables.Count == 0 || syllables[syllables.Count - 1].Syllable != syllable)
                    {
                        syllables.Add((syllable, new JsonObject
                        {
                            ["onset"] = new JsonArray(),
                            ["nucleus"] = new JsonArray(),
                            ["coda"] = new JsonArray(),
                        }));
                    }
                    var part = seg.HasAncestor(Tier.Onset) ? "onset"
                        : seg.HasAncestor(Tier.Nucleus) ? "nucleus"
                        : "coda";
                    ((JsonArray) syllables[syllables.Count - 1].Json[part]).Add((JsonNode) i);
                }
                i++;
            }
            return new JsonArray(syllables.Select(s => (JsonNode) s.Json).ToArray());
        }

        public void Dispose()
        {
            _phono.RuleSet.RuleEntered -= OnRuleEntered;
            _phono.RuleSet.RuleApplied -= OnRuleApplied;
            _phono.RuleSet.RuleExited -= OnRuleExited;
            _writer.Dispose();
            _stream.Dispose();
        }
    }
}
