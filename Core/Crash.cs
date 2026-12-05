using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace Phonix
{
    public static class CrashHandler
    {
        public static string CrashReportFile = "PhonixCrashReport.txt";

        public static void GetReport(UnhandledExceptionEventArgs args, StringReader inputReader)
        {
            Console.Error.WriteLine();
            Console.Error.WriteLine("!! CRASH !!");
            Console.Error.WriteLine("Phonix has encountered an unexpected error and needs to close. This is");
            Console.Error.WriteLine("probably because of a bug in Phonix.");
            Console.Error.WriteLine();
            Console.Error.WriteLine(args.ExceptionObject.ToString());

            // record everything needed to reproduce the crash
            BuildReportFile(args.ExceptionObject as Exception, inputReader);
            Console.Error.WriteLine();
            Console.Error.WriteLine("Details have been written to {0} in your current directory.", CrashReportFile);
        }

        internal static void BuildReportFile(Exception ex, StringReader inputReader)
        {
            using (var report = new StreamWriter(File.OpenWrite(CrashReportFile)))
            {
                var args = Environment.GetCommandLineArgs();
                report.WriteLine("Version: {0}", Shell.Version);
                report.WriteLine("Build: {0}", Shell.BuildInfo);
                report.WriteLine("Cmdline Args: {0}", String.Join(" ", args));
                report.WriteLine("Exception: {0}", ex.ToString());

                report.WriteLine();
                report.WriteLine("===========");
                report.WriteLine("Phonix File");
                report.WriteLine("===========");
                report.WriteLine();

                var config = Shell.ParseArgs(args);
                if (File.Exists(config.PhonixFile))
                {
                    using (var phonixFile = File.OpenText(config.PhonixFile))
                    {
                        while (!phonixFile.EndOfStream)
                        {
                            report.WriteLine(phonixFile.ReadLine());
                        }
                    }
                }
                else
                {
                    report.WriteLine("[No such file]");
                }

                report.WriteLine();
                report.WriteLine("===========");
                report.WriteLine("Input Data");
                report.WriteLine("===========");
                report.WriteLine();

                string line;
                while ((line = inputReader.ReadLine()) != null)
                {
                    report.WriteLine(line);
                }
            }
        }
    }
}
