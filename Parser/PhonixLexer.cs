using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Pidgin;
using static Pidgin.Parser;
using static Pidgin.Parser<char>;

namespace Phonix.Parse
{
    // Splits a phonix file into tokens. The token rules are those of the
    // original ANTLR3 grammar, including its quirks:
    //
    //  - A bare string is a run of characters starting with a CharStart and
    //    continuing with CharMids, so `S*` and `a-b` are single strings while
    //    `foo(` is `foo` then `(`. A run that is all ASCII letters and digits
    //    is a Label (or a Number if all digits, or a keyword if it is one);
    //    anything else is a Str.
    //  - A quoted string runs to the matching quote, across lines if need be.
    //  - A comment runs from '#' to the end of the line and must end with a
    //    newline; a lone '#' at the very end of the file is a Pound token.
    //
    // Lexical errors (an unterminated quoted string or a comment at the end
    // of the file without a newline) are written to stderr in ANTLR3's format
    // and do not by themselves fail the parse, as before.
    internal static class PhonixLexer
    {
        public static List<Token> Tokenize(string text, TextWriter errors)
        {
            var lines = new LineCounter(text);
            var tokens = new List<Token>();

            foreach (var (offset, lex) in Lexemes.ParseOrThrow(text))
            {
                if (lex.ErrorExpecting != null)
                {
                    // lexical errors can only happen at the end of the input
                    var (line, col) = lines.At(text.Length);
                    errors.WriteLine("line {0}:{1} mismatched character '<EOF>' expecting {2}", line, col, lex.ErrorExpecting);
                }
                else if (lex.Type.HasValue)
                {
                    tokens.Add(new Token(lex.Type.Value, lex.Text, lines.At(offset).Line));
                }
            }

            tokens.Add(Token.Eof);
            return tokens;
        }

        // A piece of the input: a token, skipped text (no Type), or a lexical
        // error (ErrorExpecting says what was expected instead of the end of
        // the input).
        private sealed record Lexeme(TokenType? Type, string Text, string ErrorExpecting = null);

        private static readonly Lexeme Skipped = new Lexeme(null, null);

        private static Lexeme Error(string expecting) => new Lexeme(null, null, expecting);

        // character classes
        private const string ReservedStart = "+-*=[]()<>/#_$\"'";
        private const string ReservedMid = "[]()<>=$";

        private static bool IsSpace(char c) => c == ' ' || c == '\t';
        private static bool IsEol(char c) => c == '\r' || c == '\n';
        private static bool IsCharStart(char c) => !IsSpace(c) && !IsEol(c) && ReservedStart.IndexOf(c) < 0;
        private static bool IsCharMid(char c) => !IsSpace(c) && !IsEol(c) && ReservedMid.IndexOf(c) < 0;
        private static bool IsDigit(char c) => c >= '0' && c <= '9';
        private static bool IsAlnum(char c) => IsDigit(c) || (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');

        private static readonly Dictionary<string, TokenType> Keywords = new Dictionary<string, TokenType>
        {
            { "import", TokenType.IMPORT },
            { "feature", TokenType.FEATURE },
            { "symbol", TokenType.SYMBOL },
            { "rule", TokenType.RULE },
            { "syllable", TokenType.SYLLABLE },
            { "onset", TokenType.ONSET },
            { "nucleus", TokenType.NUCLEUS },
            { "coda", TokenType.CODA },
        };

        private static readonly Dictionary<char, TokenType> Punctuation = new Dictionary<char, TokenType>
        {
            { '+', TokenType.PLUS },
            { '-', TokenType.MINUS },
            { '*', TokenType.NULL },
            { '[', TokenType.LBRACE },
            { ']', TokenType.RBRACE },
            { '(', TokenType.LPAREN },
            { ')', TokenType.RPAREN },
            { '<', TokenType.LANGLE },
            { '>', TokenType.RANGLE },
            { '/', TokenType.SLASH },
            { '_', TokenType.UNDERSCORE },
            { '$', TokenType.BOUNDARY },
        };

        private static TokenType ClassifyWord(string word)
        {
            if (Keywords.TryGetValue(word, out var keyword))
            {
                return keyword;
            }
            if (word.All(IsDigit))
            {
                return TokenType.NUMBER;
            }
            if (word.All(IsAlnum))
            {
                return TokenType.LABEL;
            }
            return TokenType.STR;
        }

        private static readonly Parser<char, Lexeme> Whitespace =
            Token(c => IsSpace(c) || IsEol(c)).SkipAtLeastOnce().ThenReturn(Skipped);

        private static readonly Parser<char, Lexeme> Comment =
            Char('#').Then(OneOf(
                End.ThenReturn(new Lexeme(TokenType.POUND, "#")),
                Token(c => !IsEol(c)).SkipMany().Then(OneOf(
                    Token(IsEol).ThenReturn(Skipped),
                    End.ThenReturn(Error("set "))))));  // sic: ANTLR3 printed a trailing space

        private static Parser<char, Lexeme> Quoted(char quote) =>
            Char(quote).Then(AnyCharExcept(quote).ManyString()).Then(
                OneOf(Char(quote).ThenReturn(true), End.ThenReturn(false)),
                (body, closed) => closed
                    ? new Lexeme(TokenType.QSTR, quote + body + quote)
                    : Error("'" + quote + "'"));

        private static readonly Parser<char, Lexeme> Punct =
            OneOf(
                Char('=').Then(Char('>').Optional(), (_, gt) => gt.HasValue
                    ? new Lexeme(TokenType.ARROW, "=>")
                    : new Lexeme(TokenType.EQ, "=")),
                Token(Punctuation.ContainsKey).Select(c => new Lexeme(Punctuation[c], c.ToString())));

        private static readonly Parser<char, Lexeme> Word =
            Map((first, rest) => first + rest, Token(IsCharStart), Token(IsCharMid).ManyString())
                .Select(word => new Lexeme(ClassifyWord(word), word));

        private static readonly Parser<char, IEnumerable<(int Offset, Lexeme Lexeme)>> Lexemes =
            Map((offset, lex) => (offset, lex),
                CurrentOffset,
                OneOf(Whitespace, Comment, Quoted('\''), Quoted('"'), Punct, Word))
            .Many()
            .Before(End);

        // Converts offsets (visited in increasing order) to ANTLR3-style
        // 1-based line and 0-based column numbers. Only '\n' starts a line.
        private sealed class LineCounter
        {
            private readonly string _text;
            private int _offset = 0;
            private int _line = 1;
            private int _lineStart = 0;

            public LineCounter(string text)
            {
                _text = text;
            }

            public (int Line, int Column) At(int offset)
            {
                for (; _offset < offset; _offset++)
                {
                    if (_text[_offset] == '\n')
                    {
                        _line++;
                        _lineStart = _offset + 1;
                    }
                }
                return (_line, offset - _lineStart);
            }
        }
    }
}
