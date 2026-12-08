using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Phonix
{
    public partial class Word : IEnumerable<Segment>
    {
        public Word(IEnumerable<FeatureMatrix> fms)
        {
            using (var iter = fms.GetEnumerator())
            {
                if (iter.MoveNext())
                {
                    var node = new Word.Node(this, new MutableSegment(Tier.Segment, iter.Current, new Segment[] {}));
                    Last = First = node;
                }

                while (iter.MoveNext())
                {
                    Last.InsertAfter(new MutableSegment(Tier.Segment, iter.Current, new Segment[] {}));
                }
            }
        }

        internal Node First
        {
            get;
            private set;
        }

        internal Node Last
        {
            get;
            private set;
        }

        public IEnumerable<WordSlice> Slice(Direction dir)
        {
            return Slice(dir, MatrixMatcher.AlwaysMatches);
        }

        // A slice starting at each segment, in the order a rule scans the
        // word, and one starting after the last segment, where an insertion
        // at the end of the word goes (#47). Only the segments the word had
        // when the scan began start a slice: one a rule inserts while
        // scanning isn't scanned again, or an insertion that matches its own
        // result would go on forever (#38).
        public IEnumerable<WordSlice> Slice(Direction dir, IMatrixMatcher filter)
        {
            var scanned = new HashSet<Node>();
            for (var node = First; node != null; node = node.Next)
            {
                scanned.Add(node);
            }

            if (dir == Direction.Leftward)
            {
                var end = EndSlice(scanned, filter);
                if (end != null)
                {
                    yield return end;
                }
            }

            for (var currNode = (dir == Direction.Rightward ? First : Last);
                     currNode != null;
                     currNode = (dir == Direction.Rightward ? currNode.Next : currNode.Prev))
            {
                // skip over deleted and inserted segments
                if (currNode.Deleted || !scanned.Contains(currNode))
                {
                    continue;
                }

                if (Matches(filter, currNode))
                {
                    yield return new WordSlice(currNode, filter);
                }
            }

            if (dir == Direction.Rightward)
            {
                var end = EndSlice(scanned, filter);
                if (end != null)
                {
                    yield return end;
                }
            }

            yield break;
        }

        // The slice starting after the last of the `scanned` segments still
        // in the word (that the filter matches), or null if there are none.
        // Segments inserted after that one follow the start, so an insertion
        // at the end isn't made again after one made earlier in the scan.
        private WordSlice EndSlice(HashSet<Node> scanned, IMatrixMatcher filter)
        {
            for (var node = Last; node != null; node = node.Prev)
            {
                if (scanned.Contains(node) && Matches(filter, node))
                {
                    return new WordSlice(node, filter, afterNode: true);
                }
            }
            return null;
        }

        private static bool Matches(IMatrixMatcher filter, Node node)
        {
            return filter == null || filter.Matches(null, node.Segment);
        }

#region IEnumerable(T) members

        public IEnumerator<Segment> GetEnumerator()
        {
            for (var node = First; node != null; node = node.Next)
            {
                yield return node.Segment;
            }
            yield break;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

#endregion

        public override string ToString()
        {
            var str = new StringBuilder();
            foreach (var seg in this)
            {
                str.Append(seg.Matrix.ToString());
            }
            return str.ToString();
        }
    }
}
