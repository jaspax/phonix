using Antlr4.Runtime;
using Antlr4.Runtime.Misc;
using System;
using System.IO;

namespace Phonix.Parse
{
    // Prints the errors found in one Phonix file to stderr: syntax errors from
    // the lexer and parser, for which it's their error listener, and semantic
    // errors from PhonologyBuilder. Each is printed as
    //
    //     <file> line <n>, column <c>: <message>
    //
    // or without the column for semantic errors, which only know their line.
    // With --check, they're added to Diagnostics instead.
    internal class ErrorReporter : BaseErrorListener, IAntlrErrorListener<int>
    {
        private readonly string _fileName;

        public bool HasErrors { get; private set; }

        public Diagnostics Diagnostics { get; set; }

        // An imported file had errors, which have been reported
        public void ImportFailed()
        {
            HasErrors = true;
        }

        public ErrorReporter(string fileName)
        {
            _fileName = fileName;
        }

        public void Report(int line, string message)
        {
            HasErrors = true;
            if (Diagnostics != null)
            {
                Diagnostics.Error(_fileName, line, null, message);
            }
            else
            {
                Console.Error.WriteLine("{0} line {1}: {2}", _fileName, line, message);
            }
        }

        private void Print(int line, int column, string message)
        {
            if (Diagnostics != null)
            {
                Diagnostics.Error(_fileName, line, column + 1, message);
            }
            else
            {
                Console.Error.WriteLine("{0} line {1}, column {2}: {3}", _fileName, line, column + 1, message);
            }
        }

        // The only text the lexer can't turn into tokens is a quoted string
        // with no closing quote. (Every other character is either punctuation
        // or can start a bare string.) The rest of the file is dropped.
        //
        // This alone doesn't fail the parse, as it didn't with the original
        // ANTLR3 parser: if what came before the quote is a complete program,
        // it's accepted. Usually the parser reports the end of the file as
        // unexpected, though.
        public void SyntaxError(TextWriter output, IRecognizer recognizer, int offendingSymbol,
                int line, int column, string msg, RecognitionException e)
        {
            var input = (ICharStream) recognizer.InputStream;
            int start = ((LexerNoViableAltException) e).StartIndex;
            string text = input.GetText(Interval.Of(start, start));
            if (text == "'" || text == "\"")
            {
                string otherQuote = text == "'" ? "\"" : "'";
                LexerError(line, column, String.Format(
                    "Quoted string has no closing {0}. To use {0} itself as a symbol, quote it with the other quote: {1}{0}{1}",
                    text, otherQuote));
            }
            else
            {
                LexerError(line, column, String.Format("Unexpected character '{0}'", text));
            }
        }

        private void LexerError(int line, int column, string message)
        {
            if (Diagnostics != null)
            {
                Diagnostics.LexerError(line, column + 1, message);
            }
            else
            {
                Print(line, column, message);
            }
        }

        public override void SyntaxError(TextWriter output, IRecognizer recognizer, IToken offendingSymbol,
                int line, int column, string msg, RecognitionException e)
        {
            HasErrors = true;
            Print(line, column, SyntaxErrorMessage.For((Parser) recognizer, offendingSymbol, e));
        }
    }
}
