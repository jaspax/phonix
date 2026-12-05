using System.Linq;

namespace Phonix.Parse
{
    // The token types. The names are those of the original ANTLR3 grammar,
    // which the grammar code (PhonixGrammar.cs) follows closely.
    internal enum TokenType
    {
        EOF,

        // punctuation
        PLUS,       // +
        MINUS,      // -
        NULL,       // *
        EQ,         // =
        LBRACE,     // [
        RBRACE,     // ]
        LPAREN,     // (
        RPAREN,     // )
        LANGLE,     // <
        RANGLE,     // >
        SLASH,      // /
        POUND,      // # (only ever seen as a lone '#' at the very end of a file)
        ARROW,      // =>
        UNDERSCORE, // _
        BOUNDARY,   // $

        // keywords
        IMPORT,
        FEATURE,
        SYMBOL,
        RULE,
        SYLLABLE,
        ONSET,
        NUCLEUS,
        CODA,

        // strings
        NUMBER,     // digits only
        LABEL,      // ASCII letters and digits
        STR,        // any other bare string
        QSTR,       // a quoted string; Text includes the quotes
    }

    internal sealed record Token(TokenType Type, string Text, int Line)
    {
        // ANTLR3 used a shared EOF token with no text and line 0, and error
        // messages for it show "line 0".
        public static readonly Token Eof = new Token(TokenType.EOF, null, 0);

        // How the token appears in "Unexpected ..." messages (ANTLR3's
        // GetTokenErrorDisplay).
        public string ErrorDisplay
        {
            get
            {
                string text = Text ?? "<EOF>";
                text = text.Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
                return "'" + text + "'";
            }
        }
    }

    // An immutable set of token types.
    internal readonly struct TokenSet
    {
        private readonly ulong _bits;

        private TokenSet(ulong bits)
        {
            _bits = bits;
        }

        public static readonly TokenSet Empty = new TokenSet(0);

        public static TokenSet Of(params TokenType[] types)
        {
            return new TokenSet(types.Aggregate(0UL, (bits, t) => bits | Bit(t)));
        }

        public bool Contains(TokenType type)
        {
            return (_bits & Bit(type)) != 0;
        }

        public static TokenSet operator |(TokenSet a, TokenSet b)
        {
            return new TokenSet(a._bits | b._bits);
        }

        public static TokenSet operator |(TokenSet a, TokenType b)
        {
            return new TokenSet(a._bits | Bit(b));
        }

        private static ulong Bit(TokenType type)
        {
            return 1UL << (int) type;
        }
    }
}
