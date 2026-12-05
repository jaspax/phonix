using Antlr4.Runtime;
using System;
using static Phonix.Parse.PhonixParser;

namespace Phonix.Parse
{
    // Recovers from a syntax error by skipping the rest of the declaration it's
    // in, and carrying on with the next one. Any further errors in a broken
    // declaration are usually just confusion caused by the first one, so this
    // reports each mistake once, and still finds mistakes in later
    // declarations. The errors themselves are printed by the parser's error
    // listener (ErrorReporter).
    internal class DeclarationErrorStrategy : DefaultErrorStrategy
    {
        private static readonly int[] DeclarationKeywords = { IMPORT, FEATURE, SYMBOL, RULE, SYLLABLE };

        // Don't try to repair the input by inserting or deleting a token:
        // report the error and recover.
        public override IToken RecoverInline(Parser recognizer)
        {
            throw new InputMismatchException(recognizer);
        }

        // Called before each loop or optional block. Inside a declaration,
        // errors are found when a token doesn't match. Between declarations,
        // skip anything that can't start one.
        public override void Sync(Parser recognizer)
        {
            if (recognizer.Context is ParseRootContext && !recognizer.GetExpectedTokens().Contains(recognizer.InputStream.LA(1)))
            {
                ReportError(recognizer, new InputMismatchException(recognizer));
                SkipToNextDeclaration(recognizer);
            }
        }

        // Called in the rule where the error was found, after reporting it.
        // Rethrowing the error ends that rule; the rule that called it catches
        // the error and calls Recover again (ReportError ignores it the second
        // time), until we're back at the declaration.
        public override void Recover(Parser recognizer, RecognitionException e)
        {
            if (!(recognizer.Context is PhonixDeclContext decl))
            {
                throw e;
            }

            // always make progress, even if the problem was right after the
            // declaration's keyword
            if (recognizer.CurrentToken.TokenIndex == decl.Start.TokenIndex)
            {
                recognizer.Consume();
            }
            SkipToNextDeclaration(recognizer);
        }

        // Skips to the next declaration, and ends error recovery, so that an
        // error in that declaration is reported even if it's in its first
        // tokens.
        private void SkipToNextDeclaration(Parser recognizer)
        {
            var input = recognizer.InputStream;
            while (input.LA(1) != TokenConstants.EOF && !IsDeclarationStart(input))
            {
                recognizer.Consume();
            }
            EndErrorCondition(recognizer);
        }

        // `syllable` also names a tier in a feature matrix, as in `[<syllable>]`
        private static bool IsDeclarationStart(IIntStream input)
        {
            return Array.IndexOf(DeclarationKeywords, input.LA(1)) >= 0 && !(input.LA(1) == SYLLABLE && input.LA(2) == RANGLE);
        }
    }
}
