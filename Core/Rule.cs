using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Phonix
{
    public enum Direction
    {
        Rightward,
        Leftward
    }

    public sealed class Rule : AbstractRule
    {
        // A rule matches `segments`: its left context, then its action (the
        // segments that aren't match-only), then its right context. It
        // doesn't apply where its excluded context matches: `excludedLeft`
        // ending just before the action, and `excludedRight` beginning just
        // after it. With neither, there is no excluded context.
        public Rule(string name, IEnumerable<IRuleSegment> segments,
                IEnumerable<IRuleSegment> excludedLeft = null, IEnumerable<IRuleSegment> excludedRight = null)
            : base(name)
        {
            if (segments == null)
            {
                throw new ArgumentNullException(nameof(segments));
            }

            Segments = new List<IRuleSegment>(segments);
            _hasExcluded = excludedLeft != null || excludedRight != null;
            ExcludedLeft = new List<IRuleSegment>(excludedLeft ?? Enumerable.Empty<IRuleSegment>());
            ExcludedRight = new List<IRuleSegment>(excludedRight ?? Enumerable.Empty<IRuleSegment>());

            var leftContext = Segments.TakeWhile(seg => seg.IsMatchOnlySegment).ToList();
            _leftContext = leftContext;
            _rest = Segments.Skip(leftContext.Count).ToList();
            // an inserting segment consumes no input (#25)
            _actionWidth = _rest.TakeWhile(seg => !seg.IsMatchOnlySegment).Count(seg => !(seg is InsertingSegment));

            UndefinedVariableUsed += (r, v) => {};
            ScalarValueRangeViolation += (r, f, v) => {};
            InvalidScalarValueOp += (r, f, s) => {};
        }

        public readonly IEnumerable<IRuleSegment> Segments;
        public readonly IEnumerable<IRuleSegment> ExcludedLeft;
        public readonly IEnumerable<IRuleSegment> ExcludedRight;
        private readonly bool _hasExcluded;
        private readonly IEnumerable<IRuleSegment> _leftContext;
        private readonly IEnumerable<IRuleSegment> _rest;
        private readonly int _actionWidth;
        private Random _random = new Random();

        public IMatrixMatcher Filter { get; set; }
        public Direction Direction { get; set; }

        public event Action<Rule, IFeatureValue> UndefinedVariableUsed;
        public event Action<Rule, ScalarFeature, int> ScalarValueRangeViolation;
        public event Action<Rule, ScalarFeature, string> InvalidScalarValueOp;

        private double _applicationRate = 1.0;
        public double ApplicationRate
        {
            get { return _applicationRate; }
            set 
            { 
                // written so as to reject NaN
                if (!(value >= 0 && value <= 1))
                {
                    throw new ArgumentException("ApplicationRate must be between zero and one");
                }
                _applicationRate = value;
            }
        }

        private string _description;
        public override string Description
        {
            get
            {
                if (_description == null)
                {

                    // build the description string. this is kinda complicated,
                    // which is why we don't do it until we're asked (and we
                    // save the result)
                    
                    var leftCtx = new StringBuilder();
                    var rightCtx = new StringBuilder();
                    var leftAct = new StringBuilder();
                    var rightAct = new StringBuilder();
                    bool leftSide = true;

                    // iterate over all of the segments here, and append their
                    // strings to the left or right context or left/right action as
                    // necessary. We start by putting match segments on the left
                    // context, then switch to the right context as soon as we've
                    // encountered any action segments.
                    
                    foreach (var seg in Segments)
                    {
                        if (seg.IsMatchOnlySegment)
                        {
                            if (leftSide)
                            {
                                leftCtx.Append(seg.MatchString);
                            }
                            else
                            {
                                rightCtx.Append(seg.MatchString);
                            }
                        }
                        else
                        {
                            leftAct.Append(seg.MatchString);
                            rightAct.Append(seg.CombineString);
                            leftSide = false;
                        }
                    }

                    _description = String.Format("{0} => {1} / {2} _ {3}", 
                            leftAct.ToString(), 
                            rightAct.ToString(), 
                            leftCtx.ToString(), 
                            rightCtx.ToString());
                }
                return _description;
            }
        }

        public override void Apply(Word word)
        {
            OnEntered(word);
            try
            {
                foreach (var slice in AppliedEnumeration(word))
                {
                    OnApplied(word, slice);
                }
            }
            finally
            {
                OnExited(word);
            }
        }

        internal IEnumerable<WordSlice> AppliedEnumeration(Word word)
        {
            // whether the rule has inserted at the end of the word: it can
            // get there from more than one start, but inserts there once
            bool insertedAtEnd = false;
            foreach (var slice in word.Slice(Direction, Filter))
            {
                if (_applicationRate < 1.0)
                {
                    if (_random.NextDouble() > _applicationRate)
                    {
                        // skip this potential application of the rule
                        continue;
                    }
                }

                var ctx = new RuleContext();
                if (!Matches(slice, ctx, out bool atEnd) || (atEnd && insertedAtEnd))
                {
                    continue;
                }
                insertedAtEnd |= atEnd;

                // apply all of the segments
                using (var mutableSegment = slice.GetMutableEnumerator())
                {
                    foreach (var ruleSegment in Segments)
                    {
                        try
                        {
                            ruleSegment.Combine(ctx, mutableSegment);
                        }
                        catch (UndefinedFeatureVariableException ex)
                        {
                            UndefinedVariableUsed(this, ex.Variable);
                        }
                        catch (ScalarValueRangeException ex)
                        {
                            ScalarValueRangeViolation(this, ex.Feature, ex.Value);
                        }
                        catch (InvalidScalarOpException ex)
                        {
                            InvalidScalarValueOp(this, ex.Feature, ex.Message);
                        }
                    }
                    yield return slice;
                }
            }
            yield break;
        }

        // Whether the rule applies at `slice`: its segments match there,
        // binding the variables in `ctx`, and its excluded context doesn't.
        // `atEnd` says whether its action is an insertion at the end of the
        // word.
        private bool Matches(WordSlice slice, RuleContext ctx, out bool atEnd)
        {
            atEnd = false;
            // At the end of the word, only an insertion applies, with a left
            // context that takes up no segments. What follows the start
            // there was inserted earlier in the scan, and an inserted segment
            // can't begin a match (#38, #47).
            if (slice.AtEnd && _actionWidth > 0)
            {
                return false;
            }
            using (var pos = slice.GetEnumerator())
            {
                var start = pos.NextNode;
                if (!MatchesSegments(pos, _leftContext, ctx))
                {
                    return false;
                }
                if (slice.AtEnd && pos.NextNode != start)
                {
                    return false;
                }
                atEnd = _actionWidth == 0 && (slice.AtEnd || pos.NextNode == null);
                var actionStart = pos.Mark();
                if (!MatchesSegments(pos, _rest, ctx))
                {
                    return false;
                }
                pos.Revert(actionStart);
                return !(_hasExcluded && MatchesExcluded(pos, ctx));
            }
        }

        // Whether the excluded context matches around the action that
        // begins at `actionStart`. Its left side can be longer or shorter
        // than the rule's, and optional and repeated elements make its width
        // vary (#39, #40, #41), so it's tried from each position before the
        // action that it might begin at, and has to end at the action.
        private bool MatchesExcluded(SegmentEnumerator actionStart, RuleContext ctx)
        {
            var action = actionStart.NextNode;
            var starts = actionStart.EarlierPositions();
            starts.Insert(0, actionStart);
            foreach (var pos in starts)
            {
                // the excluded context binds no variables for the action
                var excludedCtx = ctx.Clone();
                if (MatchesSegments(pos, ExcludedLeft, excludedCtx)
                    && pos.NextNode == action
                    && Step(pos, _actionWidth)
                    && MatchesSegments(pos, ExcludedRight, excludedCtx))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool Step(SegmentEnumerator pos, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (!pos.MoveNext())
                {
                    return false;
                }
            }
            return true;
        }

        private static bool MatchesSegments(SegmentEnumerator pos, IEnumerable<IRuleSegment> segments, RuleContext ctx)
        {
            foreach (var ruleSeg in segments)
            {
                if (!ruleSeg.Matches(ctx, pos))
                {
                    return false;
                }
            }
            return true;
        }

        public override string ShowApplication(Word word, WordSlice slice, SymbolSet symbolSet)
        {
            FeatureMatrix current = null;
            Segment firstSliceSeg = null;
            try
            {
                var ctx = new RuleContext();
                var seg = Segments.GetEnumerator();
                var pos = slice.GetEnumerator();

                // get the first segment in the slice (none, if it starts at
                // the end of the word)
                firstSliceSeg = pos.MoveNext() ? pos.Current : null;
                pos = slice.GetEnumerator(); // reset the pos

                // match until we get to the current segment, so that we can
                // display which segment was acted upon
                while (seg.MoveNext() && seg.Current.IsMatchOnlySegment)
                {
                    // we call Matches() but throw away the value, since we're
                    // only calling this in order to move the enumerator
                    seg.Current.Matches(ctx, pos);
                }
                current = pos.MoveNext() ? pos.Current.Matrix : null;
            }
            catch (SegmentDeletedException)
            {
                // this occurs when we try to get the enumerator for a deleted
                // segment. this exception (and only this exception) can be
                // safely swallowed
            }

            var str = new StringBuilder();
            bool inSlice = false;
            foreach (var seg in word)
            {
                string marker = " ";
                Symbol symbol;
                if (seg == firstSliceSeg)
                {
                    inSlice = true;
                }

                if (current != null && inSlice && seg.Matrix == current)
                {
                    marker = ">";
                }

                try
                {
                    symbol = symbolSet.Spell(seg.Matrix);
                }
                catch (SpellingException)
                {
                    symbol = Symbol.Unknown;
                }

                str.AppendLine(String.Format("{0} {1} : {2}", marker, symbol, seg.Matrix));
            }

            return str.ToString();
        }
    }
}
