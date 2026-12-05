namespace Phonix.TestE2E
{
    using NUnit.Framework;

    // The messages for common syntax errors: each gives the line and column
    // of the problem, what was found there, and what was expected instead.
    [TestFixture]
    public class SyntaxErrorTest
    {
        [Test]
        public void MissingArrow()
        {
            PhonixRun.Program(PhonixRun.StdImports + "rule r a / _ b\n", "")
                .ExpectParseErrors("3, column 10: Expected '=>', but found '/'");
        }

        [Test]
        public void UnclosedBracket()
        {
            PhonixRun.Program(PhonixRun.StdImports + "rule r [+cons => b\n", "")
                .ExpectParseErrors("3, column 15: Expected ']' to close the '[' at line 3, column 8, but found '=>'");
        }

        [Test]
        public void UnclosedParameterList()
        {
            PhonixRun.Program("feature f (type=unary\nfeature g\n", "")
                .ExpectParseErrors("2, column 1: Expected ')' to close the '(' at line 1, column 11, but found 'feature'");
        }

        [Test]
        public void MisspelledKeyword()
        {
            PhonixRun.Program(PhonixRun.StdImports + "rul r a => b\n", "")
                .ExpectParseErrors("3, column 1: Expected a declaration (import, feature, symbol, rule or syllable), but found 'rul'. Did you mean 'rule'?");
        }

        [Test]
        public void UnterminatedString()
        {
            // the string runs to the end of the file, so the declaration it's
            // in is incomplete
            PhonixRun.Program(PhonixRun.StdImports + "symbol \"a [+cons]\nrule r a => b\n", "")
                .ExpectParseErrors(
                    "3, column 8: Quoted string has no closing \". To use \" itself as a symbol, quote it with the other quote: '\"'",
                    "5, column 1: Expected a symbol, but found the end of the file");
        }

        [Test]
        public void UnterminatedStringAfterCompleteProgramIsAccepted()
        {
            // An unclosed quote only drops the rest of the file. If what came
            // before it is a complete program, the run goes ahead, as it always
            // has (the message is still printed).
            var run = new PhonixRun();
            run.Run(PhonixRun.StdImports + "rule r a => b\n'rule s b => c\n", "a\n");
            run.Expect(0, "b\n", run.PhonixFile + " line 4, column 1: Quoted string has no closing '. To use ' itself as a symbol, quote it with the other quote: \"'\"\n");
        }

        [Test]
        public void UnexpectedEndOfFile()
        {
            PhonixRun.Program(PhonixRun.StdImports + "rule r a =>\n", "")
                .ExpectParseErrors("4, column 1: Expected '*', '[' or a symbol, but found the end of the file");
        }

        [Test]
        public void ScalarValueMissingNumber()
        {
            PhonixRun.Program("feature sc (type=scalar)\nsymbol a [sc=]\n", "")
                .ExpectParseErrors("2, column 14: Expected '+', '-' or a number, but found ']'");
        }

        [Test]
        public void OneErrorPerDeclaration()
        {
            // After a syntax error, the rest of its declaration is skipped, and
            // errors in later declarations are still reported
            PhonixRun.Program(PhonixRun.StdImports + """
                rule r [+cons => [-vc] / _ a
                rule s a => b / _ [+hi
                symbol x [+cons +]
                """, "").ExpectParseErrors(
                    "3, column 15: Expected ']' to close the '[' at line 3, column 8, but found '=>'",
                    "5, column 1: Expected ']' to close the '[' at line 4, column 19, but found 'symbol'",
                    "5, column 18: Expected a feature name, but found ']'");
        }
    }
}
