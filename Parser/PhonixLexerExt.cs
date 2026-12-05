using Antlr4.Runtime;
using Antlr4.Runtime.Misc;

namespace Phonix.Parse
{
    public partial class PhonixLexer
    {
        // The only text the lexer can't tokenize is a quoted string with no
        // closing quote, which runs to the end of the file. Report it in the
        // words the ANTLR3 lexer used, rather than echoing the rest of the
        // file. The rest of the file is skipped, and the parser will most
        // likely report an unexpected end of file.
        public override void NotifyListeners(LexerNoViableAltException e)
        {
            if (InputStream.LA(1) != IntStreamConstants.EOF)
            {
                base.NotifyListeners(e);
                return;
            }

            var input = (ICharStream) InputStream;
            string quote = input.GetText(Interval.Of(TokenStartCharIndex, TokenStartCharIndex));
            ErrorOutput.WriteLine("line {0}:{1} mismatched character '<EOF>' expecting '{2}'", Line, Column, quote);
        }
    }
}
