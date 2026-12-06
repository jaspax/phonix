using System;
using System.Collections.Generic;
using System.IO;

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    // The command line (manual §"How To Use Phonix"): options, exit codes, and
    // the -d/-v trace output. The traces matter for the parser migration: they
    // print every declaration as parsed and each rule's parsed structure.
    [TestFixture]
    public class CommandLineTest
    {
        // exit codes, from Shell.ExitCode
        private const int Success = 0, BadArgument = 1, ParseError = 2, FileNotFound = 3, FatalWarning = 4;

        private const string WarningProgram = PhonixRun.StdImports + "rule v [] => [$vc] / _ []\n";
        private const string Warning =
            "In rule 'v': variable $vc used without appearing in rule context; some parts of this rule may be skipped\n";

        [Test]
        public void NoPhonixFile()
        {
            new PhonixRun().RunArgs("").Expect(BadArgument, "", "You must give the name of a Phonix file\n");
        }

        [Test]
        public void PhonixFileNotFound()
        {
            new PhonixRun().RunArgs("", "nosuch.phonix")
                .Expect(FileNotFound, "", "Could not find file 'nosuch.phonix'.\n");
        }

        [Test]
        public void InputFileNotFound()
        {
            var run = new PhonixRun();
            run.Run(PhonixRun.StdImports, "", "-i", "nosuch.txt");
            run.Expect(BadArgument, "", String.Format("Could not find file '{0}'.\n", Path.Combine(run.Dir, "nosuch.txt")));
        }

        [TestCase("test.phonix", "Phonix file")]
        [TestCase("words.txt", "input file")]
        [TestCase("test.phonix", "Phonix file", "--check")]
        [TestCase("test.phonix", "Phonix file", "--dump-json")]
        public void OutputWouldOverwriteAnotherFile(string output, string what, params string[] more)
        {
            var run = new PhonixRun();
            run.WriteFile("words.txt", "a\n");
            var args = new List<string> { "-i", "words.txt", "-o", output };
            args.AddRange(more);
            run.Run(PhonixRun.StdImports, "", args.ToArray())
                .Expect(BadArgument, "", $"-o {output} would overwrite the {what}\n");
            Assert.That(run.ReadFile("test.phonix"), Is.EqualTo(PhonixRun.StdImports));
            Assert.That(run.ReadFile("words.txt"), Is.EqualTo("a\n"));
        }

        [Test]
        public void OptionMissingArgument()
        {
            PhonixRun.Program(PhonixRun.StdImports, "", "-i").Expect(BadArgument, "", "Argument required for -i\n");
            PhonixRun.Program(PhonixRun.StdImports, "", "-o").Expect(BadArgument, "", "Argument required for -o\n");
        }

        [Test]
        public void StdinToStdoutIncludingBlankLines()
        {
            PhonixRun.Program(PhonixRun.StdImports + "rule r a => b\n", "a\n\nab\n").ExpectOutput("b\n\nbb\n");
        }

        [Test]
        public void EmptyInput()
        {
            PhonixRun.Program(PhonixRun.StdImports + "rule r a => b\n", "").ExpectOutput("");
        }

        [Test]
        public void LongInputAndOutputOptions()
        {
            var run = new PhonixRun();
            run.WriteFile("in.txt", "a\nba\n");
            run.Run(PhonixRun.StdImports + "rule r a => c\n", "", "--in", "in.txt", "--out", "out.txt").Expect(0, "", "");
            Assert.That(run.ReadFile("out.txt"), Is.EqualTo("c\nbc\n"));
        }

        [Test]
        public void WarningsGoToStderr()
        {
            PhonixRun.Program(WarningProgram, "ab\n").Expect(Success, "ab\n", Warning);
        }

        [Test]
        public void QuietSuppressesWarnings()
        {
            PhonixRun.Program(WarningProgram, "ab\n", "-q").Expect(Success, "ab\n", "");
            PhonixRun.Program(WarningProgram, "ab\n", "--quiet").Expect(Success, "ab\n", "");
        }

        [Test]
        public void WarnFatal()
        {
            PhonixRun.Program(WarningProgram, "ab\n", "-w").Expect(FatalWarning, "", Warning + "Exiting due to errors\n");
            PhonixRun.Program(WarningProgram, "ab\n", "--warn-fatal").Expect(FatalWarning, "", Warning + "Exiting due to errors\n");
        }

        [Test]
        public void WarnFatalWhenQuietPrintsOnlyTheFatalWarning()
        {
            PhonixRun.Program(WarningProgram, "ab\n", "-w", "-q").Expect(FatalWarning, "", Warning);
            PhonixRun.Program(WarningProgram, "ab\n", "-q", "-w").Expect(FatalWarning, "", Warning);
            PhonixRun.Program(WarningProgram, "ab\n", "--quiet", "--warn-fatal").Expect(FatalWarning, "", Warning);
        }

        [Test]
        public void WarnFatalWhenQuietStopsAtTheFirstWarning()
        {
            // two warnings: a symbol redefinition at parse time, then the rule's at run time
            var program = PhonixRun.StdImports + "symbol a [+syll]\nrule v [] => [$vc] / _ []\n";
            var redefined = "Symbol a changed from [-bk -cons -fr -hi +lo +son +str +syll] to [+syll]\n";
            PhonixRun.Program(program, "ab\n").Expect(Success, "ab\n", redefined + Warning);
            PhonixRun.Program(program, "ab\n", "-w", "-q").Expect(FatalWarning, "", redefined);
        }

        [Test]
        public void ParseErrorsAreShownWhenQuiet()
        {
            PhonixRun.Program(PhonixRun.StdImports + "rule r (bogus) a => b\n", "", "-q")
                .ExpectParseErrors("3: Unknown parameter: 'bogus'");
        }

        [Test]
        public void Help()
        {
            var run = new PhonixRun().RunArgs("", "-h");
            Assert.That(run.ExitCode, Is.EqualTo(BadArgument));
            Assert.That(run.Stdout, Is.Empty);
            Assert.That(run.Stderr, Does.StartWith("phonix [language-file] -i [input-file] -o [output-file]\n"));
            Assert.That(run.Stderr, Does.Contain("https://github.com/jaspax/phonix"));
            Assert.That(new PhonixRun().RunArgs("", "--help").Stderr, Is.EqualTo(run.Stderr));
        }

        [Test]
        public void Version()
        {
            var version = File.ReadAllText(Path.Combine(PhonixWrapper.RepoRoot, "Resx", "version")).Trim();
            new PhonixRun().RunArgs("", "--version")
                .Expect(BadArgument, "", String.Format("phonix {0}, (c) 2011 by Jesse Bangs\n", version));
        }

        // A small self-contained program that exercises most declaration types:
        // features (binary, node), symbols, a feature macro, a syllable template
        // with optional segments, and rules with parameters, variables,
        // repetition, insertion and a word boundary.
        private const string TraceProgram = """
                feature cons
                feature son
                feature vc
                feature C (type=node children=son,vc)
                symbol p [+cons -son -vc]
                symbol b [+cons -son +vc]
                symbol a [-cons +son +vc]
                feature [Obs] [+cons -son]
                syllable (onsetRequired) onset [+cons]([+cons]) nucleus [-cons] coda ([+cons])
                rule voice (direction=right-to-left) [[Obs]] => [$vc] / _ (a)* [$vc]
                rule ins * => a / p _ $
                """ + "\n";

        [Test]
        public void DebugTrace()
        {
            var run = new PhonixRun();
            run.WriteFile("test.phonix", TraceProgram);
            run.RunArgs("pabp\npp\n", "test.phonix", "-d").Expect(Success, "pappa\nppa\n", """
                > begin parsing test.phonix
                Binary feature cons defined
                Binary feature son defined
                Binary feature vc defined
                Node feature C defined
                Symbol p defined
                Symbol b defined
                Symbol a defined
                Rule syllabify defined
                Rule voice defined
                Rule ins defined
                < end parsing test.phonix
                Rule syllabify applied
                 <p :: a : b> p

                Rule voice applied
                  p : [+cons -son -vc]
                  a : [-cons +son +vc]
                > p : [+cons -son -vc]
                  p : [+cons -son -vc]

                Rule voice applied
                > p : [+cons -son -vc]
                  a : [-cons +son +vc]
                  p : [+cons -son -vc]
                  p : [+cons -son -vc]

                Rule ins applied
                  p : [+cons -son -vc]
                  a : [-cons +son +vc]
                  p : [+cons -son -vc]
                  p : [+cons -son -vc]
                > a : [-cons +son +vc]

                Rule voice applied
                > p : [+cons -son -vc]
                  p : [+cons -son -vc]

                Rule ins applied
                  p : [+cons -son -vc]
                  p : [+cons -son -vc]
                > a : [-cons +son +vc]

                """ + "\n");
        }

        [Test]
        public void VerboseTrace()
        {
            // -v adds "entered"/"exited" lines showing each rule's parsed structure
            var run = new PhonixRun();
            run.WriteFile("test.phonix", TraceProgram);
            run.RunArgs("pabp\n", "test.phonix", "-v").Expect(Success, "pappa\n", """
                > begin parsing test.phonix
                Binary feature cons defined
                Binary feature son defined
                Binary feature vc defined
                Node feature C defined
                Symbol p defined
                Symbol b defined
                Symbol a defined
                Rule syllabify defined
                Rule voice defined
                Rule ins defined
                < end parsing test.phonix
                Rule syllabify entered: onset [+cons]onset [+cons][+cons] nucleus [-cons] coda [+cons]
                Rule syllabify applied
                 <p :: a : b> p

                Rule syllabify exited
                Rule voice entered: [+cons -son] => [$vc] /  _ (a)*[$vc]
                Rule voice applied
                  p : [+cons -son -vc]
                  a : [-cons +son +vc]
                > p : [+cons -son -vc]
                  p : [+cons -son -vc]

                Rule voice applied
                > p : [+cons -son -vc]
                  a : [-cons +son +vc]
                  p : [+cons -son -vc]
                  p : [+cons -son -vc]

                Rule voice exited
                Rule ins entered: * => a / p _ $
                Rule ins applied
                  p : [+cons -son -vc]
                  a : [-cons +son +vc]
                  p : [+cons -son -vc]
                  p : [+cons -son -vc]
                > a : [-cons +son +vc]

                Rule ins exited
                """ + "\n");
        }
    }
}
