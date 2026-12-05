using Antlr4.Runtime;
using Antlr4.Runtime.Atn;
using Antlr4.Runtime.Dfa;

namespace Phonix.Parse
{
    // ANTLR4's prediction, made to fail the way ANTLR3's did when none of a
    // decision's alternatives match the input:
    //
    // - A choice between alternatives fails at once. ANTLR4 would instead
    //   choose an alternative that has already reached the end of its rule
    //   (in `[f)]`, the bare feature value `f`), and let the error be found
    //   later, in an enclosing rule. That changes both the message and how
    //   the parser recovers.
    // - An optional block is skipped. ANTLR4 might enter it.
    //
    // Only decisions that need more than one token of lookahead get here;
    // the generated parser makes the others itself.
    public class StrictPredictionSimulator : ParserATNSimulator
    {
        private int _startIndex;
        private ParserRuleContext _outerContext;

        public StrictPredictionSimulator(Parser parser, ATN atn, DFA[] decisionToDFA, PredictionContextCache cache)
            : base(parser, atn, decisionToDFA, cache)
        {
        }

        public override int AdaptivePredict(ITokenStream input, int decision, ParserRuleContext outerContext)
        {
            _startIndex = input.Index;
            _outerContext = outerContext;
            try
            {
                return base.AdaptivePredict(input, decision, outerContext);
            }
            catch (NoViableAltException) when (EmptyAlternative(decision) is int skip)
            {
                return skip;
            }
        }

        // Called with the possible parses so far and the next token; null
        // means that none of them can continue.
        protected override ATNConfigSet ComputeReachSet(ATNConfigSet closure, int t, bool fullCtx)
        {
            var reach = base.ComputeReachSet(closure, t, fullCtx);
            if (reach == null)
            {
                var input = (ITokenStream) parser.InputStream;
                throw new NoViableAltException(parser, input, input.Get(_startIndex), input.LT(1), closure, _outerContext);
            }
            return reach;
        }

        // The number of the decision's alternative that matches nothing, as
        // in an optional block `( ... )?`, or null if it has none.
        private int? EmptyAlternative(int decision)
        {
            if (!(atn.GetDecisionState(decision) is BlockStartState block))
            {
                return null;
            }

            for (int i = 0; i < block.NumberOfTransitions; i++)
            {
                ATNState state = block.Transition(i).target;
                while (state != block.endState && state.NumberOfTransitions == 1 && state.Transition(0).IsEpsilon)
                {
                    state = state.Transition(0).target;
                }
                if (state == block.endState)
                {
                    return i + 1;
                }
            }
            return null;
        }
    }
}
