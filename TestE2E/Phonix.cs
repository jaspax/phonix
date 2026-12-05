using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading;

// this class contains a wrapper for invocation of the phonix executable. it
// supports a fluent interface for building up the phonix file and executing
// it, as well as a variety of methods for validating its input and output.
//
// the executable under test is the one built alongside this assembly (copied
// here by the project reference to Core/Phonix.csproj), unless the PHONIX_EXE
// environment variable names a different one.

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    internal class PhonixWrapper : IDisposable
    {
        private readonly StringBuilder fileContents;
        private Process phonixProcess;
        private int lineno = 0;
        private List<string> expectedErrors = new List<string>();
        private string lastErrorFile = null;

        internal string PhonixFileName
        {
            get;
            private set;
        }

        // exit code of the most recent process, available after End()
        internal int? ExitCode
        {
            get;
            private set;
        }

        internal PhonixWrapper ValidateExitCode(int expected)
        {
            if (ExitCode == null)
            {
                throw new InvalidOperationException("ValidateExitCode() must follow End()");
            }
            ClassicAssert.AreEqual(expected, ExitCode.Value, "exit code");
            return this;
        }

        // path of the phonix executable under test
        internal static string PhonixExe
        {
            get
            {
                var fromEnv = Environment.GetEnvironmentVariable("PHONIX_EXE");
                if (!String.IsNullOrEmpty(fromEnv))
                {
                    return fromEnv;
                }
                var exeName = OperatingSystem.IsWindows() ? "phonix.exe" : "phonix";
                return Path.Combine(AppContext.BaseDirectory, exeName);
            }
        }

        // the root of the source repository, for locating fixtures such as examples/
        internal static string RepoRoot
        {
            get
            {
                var dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Phonix.slnx")))
                {
                    dir = dir.Parent;
                }
                if (dir == null)
                {
                    throw new InvalidOperationException("Can't find repository root above " + AppContext.BaseDirectory);
                }
                return dir.FullName;
            }
        }

        internal PhonixWrapper()
        {
            this.fileContents = new StringBuilder();
            PhonixFileName = Path.GetTempFileName();
        }

        internal PhonixWrapper(string phonixFilename)
        {
            PhonixFileName = phonixFilename;
        }

        internal PhonixWrapper StdImports()
        {
            fileContents.AppendLine("import std.features");
            fileContents.AppendLine("import std.symbols");
            lineno += 2;
            return this;
        }

        internal PhonixWrapper Append(string line)
        {
            fileContents.AppendLine(line);
            lineno++;
            return this;
        }

        // `location` is the line number, or "<line>, column <column>" for a
        // syntax error
        internal PhonixWrapper ExpectError(string file, string location, string errorMsg)
        {
            expectedErrors.Add(String.Format("{0} line {1}: {2}", file, location, errorMsg));
            lastErrorFile = file;
            return this;
        }

        internal PhonixWrapper AppendExpectError(string line, params string[] errorMsgs)
        {
            fileContents.AppendLine(line);
            lineno++;
            foreach (string errorMsg in errorMsgs)
            {
                ExpectError(PhonixFileName, lineno.ToString(), errorMsg);
            }
            return this;
        }

        internal PhonixWrapper AppendExpectSyntaxError(string line, int column, string errorMsg)
        {
            Append(line);
            return ExpectError(PhonixFileName, String.Format("{0}, column {1}", lineno, column), errorMsg);
        }

        internal PhonixWrapper Start(string arguments = "")
        {
            if (phonixProcess != null)
            {
                throw new InvalidOperationException("Must first End() previous instance in PhonixWrapper");
            }
            File.WriteAllText(PhonixFileName, fileContents.ToString());

            var psi = new ProcessStartInfo();
            psi.FileName = PhonixExe;
            psi.Arguments = String.Format("{0} {1}", PhonixFileName, arguments);
            psi.RedirectStandardInput = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.UseShellExecute = false;

            phonixProcess = new Process();
            phonixProcess.StartInfo = psi;
            phonixProcess.Start();

            // swallow startup debug spew
            if (arguments.Contains("-d"))
            {
                while (true)
                {
                    string line = phonixProcess.StandardError.ReadLine();
                    if (line.Contains(String.Format("end parsing {0}", PhonixFileName)))
                    {
                        break;
                    }
                }
            }

            return this;
        }

        internal PhonixWrapper Start(string inputFilename, string outputFilename)
        {
            if (phonixProcess != null)
            {
                throw new InvalidOperationException("Must first End() previous instance in PhonixWrapper");
            }
            phonixProcess = Process.Start(PhonixExe, String.Format("{0} -i {1} -o {2}", PhonixFileName, inputFilename, outputFilename));
            return this;
        }

        internal PhonixWrapper End()
        {
            if (phonixProcess == null)
            {
                throw new InvalidOperationException("No instance of phonix is started");
            }

            if (fileContents != null)
            {
                phonixProcess.StandardInput.Close();
                ValidateErrors();
            }

            phonixProcess.WaitForExit();
            ExitCode = phonixProcess.ExitCode;
            phonixProcess.Dispose();
            phonixProcess = null;

            return this;
        }

        internal PhonixWrapper ValidateInOut(string input, string expectedOut)
        {
            if (phonixProcess == null)
            {
                throw new InvalidOperationException("No instance of phonix is started");
            }
            phonixProcess.StandardInput.WriteLine(input);
            phonixProcess.StandardInput.Flush();

            string actualOut = phonixProcess.StandardOutput.ReadLine();
            ClassicAssert.AreEqual(expectedOut, actualOut);

            return this;
        }

        internal PhonixWrapper ValidateWarning(string expectedWarning)
        {
            if (phonixProcess == null)
            {
                throw new InvalidOperationException("No instance of phonix is started");
            }
            string actualWarning = phonixProcess.StandardError.ReadLine();
            ClassicAssert.AreEqual(expectedWarning, actualWarning);

            return this;
        }

        private PhonixWrapper ValidateErrors()
        {
            if (phonixProcess == null)
            {
                throw new InvalidOperationException("No instance of phonix is started");
            }

            bool hasError = false;

            foreach (string expectedErr in expectedErrors)
            {
                string actualErr = phonixProcess.StandardError.ReadLine();
                ClassicAssert.AreEqual(expectedErr, actualErr);
                hasError = true;
            }
            if (hasError)
            {
                string lastErr = phonixProcess.StandardError.ReadLine();
                ClassicAssert.AreEqual(String.Format("Parsing errors in {0}", lastErrorFile), lastErr);
            }

            ClassicAssert.AreEqual(null, phonixProcess.StandardError.ReadLine(), "Unexpected errors in stderr");

            return this;
        }

        internal void CompareFiles(string expectedFile, string testFile)
        {
            var expected = File.OpenText(expectedFile);
            var test = File.OpenText(testFile);

            while (!test.EndOfStream)
            {
                string testLine = test.ReadLine();
                string expectedLine = expected.ReadLine();
                ClassicAssert.AreEqual(expectedLine, testLine);
            }
            ClassicAssert.AreEqual(expected.EndOfStream, test.EndOfStream);
        }

        internal void ValidateSyllableRule(string input, string syllableOutput)
        {
            // note: this won't work unless phonix was started in debug mode
            phonixProcess.StandardInput.WriteLine(input);

            phonixProcess.StandardError.ReadLine(); // ignore the first line
            string actualSyllableOutput = phonixProcess.StandardError.ReadLine().Trim();

            ClassicAssert.AreEqual(syllableOutput, actualSyllableOutput);

            phonixProcess.StandardError.ReadLine(); // ignore the blank line that follows
            phonixProcess.StandardOutput.ReadLine(); // read the actual output
        }

        public void Dispose()
        {
            if (phonixProcess != null)
            {
                this.End();
            }
        }
    }
}
