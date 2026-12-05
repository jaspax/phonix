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
        [Category("ErrorRecovery")]
        public void CommentAtEndOfFileWithoutNewline()
        {
            // A comment may end the file without a newline. (The ANTLR3 lexer
            // required one, and reported "line 3:24 mismatched character '<EOF>'
            // expecting set", though the run still succeeded.)
            PhonixRun.Program(PhonixRun.StdImports + "rule r a => b # trailing", "a\n")
                .ExpectOutput("b\n");
        }

        [Test]
        [Category("ErrorRecovery")]
        public void InvalidStringsFromManual()
        {
            // the manual's "NOT valid strings". The messages name the token
            // *after* the bad string (the next line's `feature`), some twice.
            // `feature foo()` on line 4 is actually accepted, as feature `foo` with
            // an empty parameter list, though the manual lists it as invalid (#8).
            PhonixRun.Program("""
                feature ok
                feature -foo
                feature _foo
                feature foo()
                feature foo$
                """, "").ExpectParseErrors(
                    "2: Unexpected 'feature'",
                    "2: Unexpected 'feature'",
                    "3: Unexpected 'feature'",
                    "3: Unexpected 'feature'",
                    "5: Unexpected '$'");
        }

        [Test]
        [Category("ErrorRecovery")]
        public void ManualStressDiacriticExampleAsWritten()
        {
            // Manual error #8: §"Symbol Macros" declares `symbol ' (diacritic) [+stress]`,
            // but a bare string can't start with a quote: the quote opens a
            // string that never closes
            var run = new PhonixRun();
            run.Run(PhonixRun.StdImports + "symbol ' (diacritic) [+str]\nrule r a => e\n", "");
            run.Expect(2, "", String.Format(
                "line 5:0 mismatched character '<EOF>' expecting '''\n" +
                "{0} line 0: Unexpected '<EOF>'\n" +
                "{0} line 0: Unexpected '<EOF>'\n" +
                "Parsing errors in {0}\n", run.PhonixFile));
        }
    }
}
