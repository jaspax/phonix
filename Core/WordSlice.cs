using System;

namespace Phonix
{
    public class WordSlice
    {
        private readonly IMatrixMatcher _filter;
        private readonly Word.Node _node;
        private readonly bool _afterNode;

        // A slice starting at `node`, or with `afterNode`, just after it
        internal WordSlice(Word.Node node, IMatrixMatcher filter, bool afterNode = false)
        {
            if (node == null)
            {
                throw new ArgumentNullException("node");
            }
            _node = node;
            _filter = filter;
            _afterNode = afterNode;
        }

        // Whether the slice starts after the last segment of the word
        internal bool AtEnd => _afterNode;

        public MutableSegmentEnumerator GetMutableEnumerator()
        {
            return new MutableSegmentEnumerator(_node, _filter, _afterNode);
        }

        public SegmentEnumerator GetEnumerator()
        {
            return GetMutableEnumerator();
        }
    }
}
