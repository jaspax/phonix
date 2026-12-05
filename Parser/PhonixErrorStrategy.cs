using Antlr4.Runtime;
using Antlr4.Runtime.Atn;
using Antlr4.Runtime.Misc;
using System;

namespace Phonix.Parse
{
    // Reports and recovers from errors in a Phonix file the way the original
    // ANTLR3 parser did, so that error messages and the errors found after the
    // first one are unchanged:
    //
    // - Every error is printed as "<file> line <n>: <message>"; syntax errors
    //   as "Unexpected '<token>'". All errors are printed, including repeats.
    // - No single-token insertion or deletion. A syntax error aborts the rule
    //   being parsed, which skips ahead to a token that can follow one of the
    //   rules still in progress (see Recover). The parse then carries on in
    //   the enclosing rule.
    // - Semantic errors, raised by PhonologyBuilder, are printed in the same
    //   format. They don't skip any input, but they can abort a rule: see
    //   AbortRule.
    //
    // Once any error has been reported, HasErrors is set and the parse fails.
    public class PhonixErrorStrategy : DefaultErrorStrategy
    {
        private readonly string _fileName;
        private int _lastErrorIndex = -1;

        public bool HasErrors { get; private set; }

        public PhonixErrorStrategy(string fileName)
        {
            _fileName = fileName;
        }

        public void ReportError(int line, string message)
        {
            HasErrors = true;
            Console.Error.WriteLine("{0} line {1}: {2}", _fileName, line, message);
        }

        // Thrown to stop parsing a rule, as though it had a syntax error, but
        // without reporting or skipping anything.
        private class RuleAbortedException : RecognitionException
        {
            public RuleAbortedException(Parser parser, ParserRuleContext ctx)
                : base(parser, parser.InputStream, ctx)
            {
            }
        }

        // Stops parsing `ctx` (which must be on the parser's rule stack) at the
        // current input position. The original grammar's actions built lists
        // as they went (`list.AddRange(element)`), which threw when an element
        // was null, i.e. when it had failed, ending the rule early.
        // PhonologyBuilder calls this to reproduce that: the parser throws when
        // `ctx` next tries to match a token or to make a decision. The context
        // also shows as failed if it ends before then.
        public void AbortRule(Parser parser, ParserRuleContext ctx)
        {
            ctx.exception ??= new RuleAbortedException(parser, ctx);
        }

        private static void ThrowIfAborted(Parser parser)
        {
            if (parser.Context.exception is RuleAbortedException aborted)
            {
                throw aborted;
            }
        }

        public override void ReportError(Parser recognizer, RecognitionException e)
        {
            if (e is RuleAbortedException)
            {
                return;
            }

            IToken token = e.OffendingToken;
            if (e is NoViableAltException nvae && !ReportsFailingToken(e.Context))
            {
                token = nvae.StartToken;
            }

            // ANTLR3's EOF token had no position
            int line = token.Type == TokenConstants.EOF ? 0 : token.Line;
            ReportError(line, "Unexpected " + GetTokenErrorDisplay(token));
        }

        // As ANTLR3 displayed tokens, escaping whitespace in quoted strings
        // with a doubled backslash
        protected override string GetTokenErrorDisplay(IToken t)
        {
            string text = t.Type == TokenConstants.EOF ? "<EOF>" : t.Text;
            return "'" + text.Replace("\n", "\\\\n").Replace("\r", "\\\\r").Replace("\t", "\\\\t") + "'";
        }

        // When none of a rule's alternatives match, ANTLR3 reported the token
        // where its prediction failed for the two decisions it compiled into
        // DFAs, and the first token of the decision for all others.
        private static bool ReportsFailingToken(Antlr4.Runtime.RuleContext ctx)
        {
            return ctx is PhonixParser.MatrixValContext || ctx is PhonixParser.ScalarCmpContext;
        }

        // Skip tokens until one that can follow any rule in progress. If the
        // last error was at this same token, skip it first, so that the parse
        // always makes progress. Skipped tokens are left out of the parse tree.
        public override void Recover(Parser recognizer, RecognitionException e)
        {
            if (e is RuleAbortedException)
            {
                return;
            }

            ITokenStream input = recognizer.InputStream as ITokenStream;
            if (_lastErrorIndex == input.Index && input.LA(1) != TokenConstants.EOF)
            {
                input.Consume();
            }
            _lastErrorIndex = input.Index;

            IntervalSet followSet = GetErrorRecoverySet(recognizer);
            while (input.LA(1) != TokenConstants.EOF && !followSet.Contains(input.LA(1)))
            {
                input.Consume();
            }
        }

        // The tokens that can follow the rules in progress. ANTLR3 computed
        // the same sets as ANTLR4, except that it had '(' as a possible start
        // of the terms before a rule declaration's `=>` (verified by comparing
        // all of its FOLLOW sets with ANTLR4's).
        protected override IntervalSet GetErrorRecoverySet(Parser recognizer)
        {
            var set = new IntervalSet(base.GetErrorRecoverySet(recognizer));
            for (var ctx = recognizer.Context; ctx != null; ctx = (ParserRuleContext) ctx.Parent)
            {
                if (ctx is PhonixParser.NullableMatchTermContext
                        || (ctx is PhonixParser.ParamListContext && ctx.Parent is PhonixParser.RuleDeclContext))
                {
                    set.Add(PhonixParser.LPAREN);
                }
            }
            return set;
        }

        // Called before each decision (entering or leaving a loop, or choosing
        // an alternative).
        public override void Sync(Parser recognizer)
        {
            ThrowIfAborted(recognizer);

            // a `(...)+` loop whose first iteration can't start is an error in
            // the loop's rule, not in the rule for the loop body
            ATNState state = recognizer.Interpreter.atn.states[recognizer.State];
            if (state.StateType == StateType.PlusBlockStart
                    && !recognizer.Interpreter.atn.NextTokens(state).Contains(recognizer.InputStream.LA(1)))
            {
                throw new InputMismatchException(recognizer);
            }
        }

        // Called before matching a token
        public override void ReportMatch(Parser recognizer)
        {
            ThrowIfAborted(recognizer);
        }

        // Called when the next token doesn't match the one expected
        public override IToken RecoverInline(Parser recognizer)
        {
            ThrowIfAborted(recognizer);
            throw new InputMismatchException(recognizer);
        }

        public override bool InErrorRecoveryMode(Parser recognizer)
        {
            return false;
        }
    }
}
