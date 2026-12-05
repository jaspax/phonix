using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Phonix.TestE2E
{
    // Runs phonix once, start to finish, and captures everything it does: exit
    // code and the exact contents of stdout and stderr. This complements the
    // line-at-a-time fluent PhonixWrapper for tests that pin down a program's
    // complete observable behavior, which is what the parser migration
    // (MODERNIZATION.md §3) has to preserve byte for byte.
    //
    // The program is written to a fresh temporary directory, which is also the
    // working directory of the process, so relative paths (imports, -i/-o) can
    // be set up with WriteFile() before calling Run().
    internal class PhonixRun
    {
        internal const string StdImports = "import std.features\nimport std.symbols\n";

        internal readonly string Dir;
        internal string PhonixFile { get; private set; }
        internal int ExitCode { get; private set; }

        // stdout and stderr, with line endings normalized to \n
        internal string Stdout { get; private set; }
        internal string Stderr { get; private set; }

        internal PhonixRun()
        {
            Dir = Path.Combine(Path.GetTempPath(), "phonix-e2e-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Dir);
        }

        // write a file relative to the run directory, creating subdirectories as needed
        internal string WriteFile(string relativePath, string contents)
        {
            var path = Path.Combine(Dir, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, contents);
            return path;
        }

        // convenience: run a program with no extra files
        internal static PhonixRun Program(string program, string input, params string[] args)
        {
            var run = new PhonixRun();
            run.Run(program, input, args);
            return run;
        }

        // Writes `program` to test.phonix and runs `phonix test.phonix args...`
        // with `input` on stdin. Pass program = null to omit the phonix file
        // argument entirely (for command-line tests).
        internal PhonixRun Run(string program, string input, params string[] args)
        {
            var allArgs = new List<string>();
            if (program != null)
            {
                PhonixFile = WriteFile("test.phonix", program);
                allArgs.Add(PhonixFile);
            }
            allArgs.AddRange(args);
            return RunArgs(input, allArgs.ToArray());
        }

        internal PhonixRun RunArgs(string input, params string[] args)
        {
            var psi = new ProcessStartInfo(PhonixWrapper.PhonixExe)
            {
                WorkingDirectory = Dir,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            foreach (var arg in args)
            {
                psi.ArgumentList.Add(arg);
            }

            using (var proc = Process.Start(psi))
            {
                // read both streams concurrently so neither pipe can fill up and block
                Task<string> stdout = proc.StandardOutput.ReadToEndAsync();
                Task<string> stderr = proc.StandardError.ReadToEndAsync();

                if (input != null)
                {
                    proc.StandardInput.Write(input);
                }
                proc.StandardInput.Close();

                if (!proc.WaitForExit(60000))
                {
                    proc.Kill();
                    throw new TimeoutException("phonix did not exit within 60 seconds");
                }

                ExitCode = proc.ExitCode;
                Stdout = Normalize(stdout.Result);
                Stderr = Normalize(stderr.Result);
            }
            return this;
        }

        // read a file relative to the run directory (e.g. an -o output file)
        internal string ReadFile(string relativePath)
        {
            return Normalize(File.ReadAllText(Path.Combine(Dir, relativePath)));
        }

        private static string Normalize(string s)
        {
            return s.Replace("\r\n", "\n");
        }

        // assert the complete observable result of the run
        internal PhonixRun Expect(int exitCode, string stdout, string stderr)
        {
            // stderr first: if phonix crashed, that's the useful failure message
            NUnit.Framework.Legacy.ClassicAssert.AreEqual(stderr, Stderr, "stderr");
            NUnit.Framework.Legacy.ClassicAssert.AreEqual(stdout, Stdout, "stdout");
            NUnit.Framework.Legacy.ClassicAssert.AreEqual(exitCode, ExitCode, "exit code");
            return this;
        }

        // Assert that parsing failed with exactly these errors, each given as
        // "<line>: <message>" (e.g. "3: Unexpected '=>'"), followed by the
        // closing "Parsing errors in <file>" line and exit code 2.
        internal PhonixRun ExpectParseErrors(params string[] errors)
        {
            var expected = new System.Text.StringBuilder();
            foreach (var err in errors)
            {
                int colon = err.IndexOf(": ");
                expected.AppendFormat("{0} line {1}: {2}\n", PhonixFile, err.Substring(0, colon), err.Substring(colon + 2));
            }
            expected.AppendFormat("Parsing errors in {0}\n", PhonixFile);
            return Expect(2, "", expected.ToString());
        }

        // assert a successful run with no diagnostics
        internal PhonixRun ExpectOutput(string stdout)
        {
            return Expect(0, stdout, "");
        }
    }
}
