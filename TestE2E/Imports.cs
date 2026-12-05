using System;
using System.IO;

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    // `import`: the built-in std.* resources and file imports (manual §"Imports").
    [TestFixture]
    public class ImportsTest
    {
        [Test]
        public void NestedImportsResolveRelativeToImportingFile()
        {
            // the working directory is the run directory, not lib/, so a.phonix
            // and b.phonix are only found relative to the file importing them.
            // Rules apply in the order the imports bring them in.
            var run = new PhonixRun();
            run.WriteFile("lib/main.phonix", PhonixRun.StdImports + "import a.phonix\nrule main b => c\n");
            run.WriteFile("lib/a.phonix", "import b.phonix\nrule from-a a => b\n");
            run.WriteFile("lib/b.phonix", "rule from-b e => a\n");
            run.RunArgs("e\n", Path.Combine("lib", "main.phonix")).ExpectOutput("c\n");
        }

        [Test]
        public void WorkingDirectoryTakesPrecedenceOverImportingFileDirectory()
        {
            var run = new PhonixRun();
            run.WriteFile("lib/main.phonix", PhonixRun.StdImports + "import a.phonix\n");
            run.WriteFile("lib/a.phonix", "rule from-lib a => b\n");
            run.WriteFile("a.phonix", "rule from-cwd a => c\n");
            run.RunArgs("a\n", Path.Combine("lib", "main.phonix")).ExpectOutput("c\n");
        }

        [Test]
        public void SubdirectoryImportResolvesRelativeToImportingFile()
        {
            // the run directory has no sub/, so sub/a.phonix is only found
            // relative to lib/main.phonix (#5: this used to crash with
            // DirectoryNotFoundException). Forward slashes work on Windows too.
            var run = new PhonixRun();
            run.WriteFile("lib/main.phonix", PhonixRun.StdImports + "import sub/a.phonix\n");
            run.WriteFile("lib/sub/a.phonix", "rule from-a a => b\n");
            run.RunArgs("a\n", Path.Combine("lib", "main.phonix")).ExpectOutput("b\n");
        }

        [Test]
        public void ImportedFileInMissingDirectoryNotFound()
        {
            PhonixRun.Program(PhonixRun.StdImports + "import nodir/nothere.phonix\n", "a\n")
                .Expect(3, "", "Could not find file 'nodir/nothere.phonix'.\n");
        }

        [Test]
        public void QuotedImportPathWithSpace()
        {
            var run = new PhonixRun();
            run.WriteFile("my rules.phonix", "rule spaced a => b\n");
            run.Run(PhonixRun.StdImports + "import \"my rules.phonix\"\n", "a\n").ExpectOutput("b\n");
        }

        [Test]
        public void ImportTrace()
        {
            // -d shows the nesting of imports
            var run = new PhonixRun();
            run.WriteFile("main.phonix", "import a.phonix\nfeature m\n");
            run.WriteFile("a.phonix", "import b.phonix\nfeature a\n");
            run.WriteFile("b.phonix", "feature b\n");
            run.RunArgs("", "main.phonix", "-d").Expect(0, "", """
                > begin parsing main.phonix
                >> begin parsing a.phonix
                >>> begin parsing b.phonix
                Binary feature b defined
                <<< end parsing b.phonix
                Binary feature a defined
                << end parsing a.phonix
                Binary feature m defined
                < end parsing main.phonix

                """);
        }

        [Test]
        public void ImportedFileNotFound()
        {
            PhonixRun.Program(PhonixRun.StdImports + "import nothere.phonix\n", "a\n")
                .Expect(3, "", "Could not find file 'nothere.phonix'.\n");
        }

        [Test]
        public void UnknownStandardResource()
        {
            PhonixRun.Program("import std.nothing\n", "")
                .Expect(3, "", "Could not find file 'std.nothing'.\n");
        }

        [Test]
        public void IpaSymbolsAndDiacritics()
        {
            // via -i/-o files so the test doesn't depend on the console encoding.
            // Strings are escaped because the exact code points matter: nasality
            // is written as a combining tilde (U+0303), never precomposed.
            var run = new PhonixRun();
            run.WriteFile("in.txt", "kim\u0251n\n\u0283\u025B\u0303\n");
            run.Run("""
                import std.features
                import std.symbols.ipa
                import std.symbols.ipa.diacritics
                rule nas [-cons] => [+nas] / _ [+nas]
                rule pal [+cons +hi] => [-ant +dist] / _ [+fr]

                """, "", "-i", "in.txt", "-o", "out.txt").Expect(0, "", "");
            Assert.That(run.ReadFile("out.txt"), Is.EqualTo("k\u02B2i\u0303m\u0251\u0303n\n\u0283\u025B\u0303\n"));
        }
    }
}
