using System;

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    // Lexical structure: strings and comments (manual §"Strings", §"Comments").
    [TestFixture]
    public class SyntaxTest
    {
        [Test]
        public void ValidStringsFromManual()
        {
            // every "valid string" example in the manual, used as symbols
            PhonixRun.Program(PhonixRun.StdImports + """
                symbol foo+ [+cons +nas -vc]
                symbol b*a*z [+cons +nas +vc +lat]
                symbol blu" [+cons +syll -vc]
                symbol bar? [+cons +syll +vc]
                symbol "+++" [-cons +lat +str]
                symbol '_' [-cons -syll +lat -str]
                symbol '"' [+cons +syll +lat]
                rule r foo+ => b*a*z
                rule r2 "+++" => '_'
                """, "foo+\nblu\"\nbar?\n+++\n\"\n").ExpectOutput("b*a*z\nblu\"\nbar?\n_\n\"\n");
        }

        [Test]
        public void CommentsAreIgnored()
        {
            PhonixRun.Program("""
                # a full-line comment
                feature f      # a trailing comment
                symbol a [+f]  # symbol a
                symbol "#" [-f]
                rule r a => "#"   # a '#' inside quotes is not a comment

                """, "a#\n").ExpectOutput("##\n");
        }

        [Test]
        public void CommentAtEndOfFileWithoutNewline()
        {
            // A comment may end the file without a newline. (The ANTLR3 lexer
            // required one.)
            PhonixRun.Program(PhonixRun.StdImports + "rule r a => b # trailing", "a\n")
                .ExpectOutput("b\n");
        }

        [Test]
        public void InvalidStringsFromManual()
        {
            // the manual's "NOT valid strings"
            PhonixRun.Program("""
                feature ok
                feature -foo
                feature _foo
                feature fo(o
                feature foo$
                """, "").ExpectParseErrors(
                    "2, column 9: Expected '[' or a feature name, but found '-'",
                    "3, column 9: Expected '[' or a feature name, but found '_'",
                    "5, column 1: Expected ')' to close the '(' at line 4, column 11, but found 'feature'",
                    "5, column 12: Expected a declaration (import, feature, symbol, rule or syllable), but found '$'");
        }

        [Test]
        public void EmptyParameterListIsAccepted()
        {
            // `foo()` is a feature `foo` with an empty parameter list
            PhonixRun.Program("feature foo()\nsymbol a [+foo]\n", "a\n").ExpectOutput("a\n");
        }

        [Test]
        public void UnquotedQuoteSymbol()
        {
            // a bare string can't start with a quote: the quote opens a string
            // that never closes
            PhonixRun.Program(PhonixRun.StdImports + "symbol ' (diacritic) [+str]\nrule r a => e\n", "")
                .ExpectParseErrors(
                    "3, column 8: Quoted string has no closing '. To use ' itself as a symbol, quote it with the other quote: \"'\"",
                    "5, column 1: Expected a symbol, but found the end of the file");
        }
    }
}
