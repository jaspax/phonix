using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using Phonix.Parse;

namespace Phonix
{
    public static class Shell
    {
        private static StringBuilder _inputBuffer = new StringBuilder();

        // this is used by the unit tests to force exceptions inside Main()
        internal static event Action TestCallback;

        internal enum ExitCode : int
        {
            Success = 0,
            BadArgument = 1,
            ParseError = 2,
            FileNotFound = 3,
            FatalWarning = 4,
            UnhandledException = Int32.MaxValue
        }

        // The command line, as ParseArgs() reads it. The files it names are
        // opened by Open(), separately, since the crash handler also reads
        // the command line and mustn't recreate them.
        internal class Config
        {
            public string PhonixFile;
            public string InFile;
            public string OutFile;
            public string TraceFile;
            public bool DumpJson;
            public bool Check;
            public Log.Level LogLevel = Log.Level.Warning;
            public Log.Level WarningLevel = Log.Level.Error;

            public TextReader Reader = Console.In;
            public TextWriter Writer = Console.Out;
            public Stream TraceStream;

            public void Open()
            {
                try
                {
                    if (InFile != null)
                    {
                        Reader = File.OpenText(InFile);
                    }
                    if (OutFile != null)
                    {
                        Writer = File.CreateText(OutFile);
                    }
                }
                catch (FileNotFoundException fex)
                {
                    throw new ArgumentException(fex.Message, fex);
                }

                if (TraceFile != null)
                {
                    // created before parsing, so that a file with errors leaves
                    // an empty trace rather than an old one
                    try
                    {
                        TraceStream = File.Create(TraceFile);
                    }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                    {
                        throw new ArgumentException(String.Format("Could not create '{0}': {1}", TraceFile, ex.Message), ex);
                    }
                }
            }

            public void Close()
            {
                Reader.Close();
                Writer.Close();
                TraceStream?.Close();
            }
        }

        public static int Main(params string[] args)
        {
            ExitCode rv = ExitCode.Success;

            // set up our crash handler
            AppDomain.CurrentDomain.UnhandledException += 
                (src, exArgs) => CrashHandler.GetReport(exArgs, new StringReader(_inputBuffer.ToString()));

            Config config = null;
            Log logger = null;
            try
            {
                // call the test callback if necessary
                var callback = TestCallback;
                if (callback != null)
                {
                    callback();
                }
                config = ParseArgs(args);
                config.Open();

                if (config.Check)
                {
                    rv = Check(config);
                    return (int) rv;
                }

                Phonology phono = new Phonology();
                PhonixParser parser = PhonixParser.FileParser(config.PhonixFile);
                logger = new Log(config.LogLevel, config.WarningLevel, Console.Error, phono, parser);
                logger.Start();

                if (config.DumpJson)
                {
                    var listing = new PhonologyListing(phono);
                    parser.Listing = listing;
                    parser.Parse(phono);
                    WriteJson(config, listing.Write);
                }
                else if (config.TraceStream != null)
                {
                    var listing = new PhonologyListing(phono);
                    parser.Listing = listing;
                    parser.Parse(phono);
                    using (var trace = new TraceWriter(config.TraceStream, phono, listing))
                    {
                        config.TraceStream = null;
                        InputLoop(phono, config.Reader, config.Writer, Console.Error, trace);
                    }
                }
                else
                {
                    parser.Parse(phono);
                    InputLoop(phono, config.Reader, config.Writer, Console.Error);
                }
            }
            catch (ArgumentException ex)
            {
                Console.Error.WriteLine(ex.Message);
                rv = ExitCode.BadArgument;
            }
            catch (ParseException px)
            {
                Console.Error.WriteLine(px.Message);
                rv = ExitCode.ParseError;
            }
            catch (FileNotFoundException fex)
            {
                Console.Error.WriteLine("Could not find file '{0}'.", fex.FileName);
                rv = ExitCode.FileNotFound;
            }
            catch (FatalWarningException)
            {
                // in quiet mode, the fatal warning itself is the only output
                if (config == null || config.LogLevel >= Log.Level.Warning)
                {
                    Console.Error.WriteLine("Exiting due to errors");
                }
                rv = ExitCode.FatalWarning;
            }
            finally
            {
                if (logger != null)
                {
                    logger.Stop();
                }
                if (config != null)
                {
                    config.Close();
                }
            }

            return (int) rv;
        }

        // --check: parse only, and write the errors and warnings as JSON, not
        // to stderr. A missing import is an error at the import, like any
        // other, so that the rest of the file is still checked.
        private static ExitCode Check(Config config)
        {
            var rv = ExitCode.Success;
            var diagnostics = new Diagnostics();
            try
            {
                var phono = new Phonology();
                var parser = PhonixParser.FileParser(config.PhonixFile);
                var listing = new PhonologyListing(phono);
                parser.Listing = listing;
                parser.Diagnostics = diagnostics;
                UnboundVariables.CheckEach(listing, diagnostics);
                var unmatchable = new UnmatchableTerms(listing, diagnostics);

                phono.SymbolSet.SymbolRedefined += (old, newer) => diagnostics.Warning(Log.SymbolRedefinedMessage(old, newer));
                phono.SymbolSet.SymbolDuplicate += (old, newer) => diagnostics.Warning(Log.SymbolDuplicateMessage(old, newer));
                phono.RuleSet.RuleRedefined += (old, newer) => diagnostics.Warning(Log.RuleRedefinedMessage(old, newer));

                try
                {
                    parser.Parse(phono);
                }
                catch (ParseException)
                {
                    // the errors are in diagnostics
                }

                // with errors, some symbols and rules may be missing
                if (!diagnostics.HasErrors)
                {
                    unmatchable.Check(phono);
                }
            }
            catch (FileNotFoundException fex)
            {
                diagnostics.Error(fex.FileName, null, null, String.Format("Could not find file '{0}'", fex.FileName));
                rv = ExitCode.FileNotFound;
            }

            if (rv == ExitCode.Success && diagnostics.HasErrors)
            {
                rv = ExitCode.ParseError;
            }
            WriteJson(config, diagnostics.Write);
            return rv;
        }

        // JSON is written as UTF-8 whatever the console's encoding, to the -o
        // file or stdout
        private static void WriteJson(Config config, Action<Stream> write)
        {
            if (config.OutFile == null)
            {
                using (var stdout = Console.OpenStandardOutput())
                {
                    write(stdout);
                }
            }
            else
            {
                config.Writer.Close();
                using (var file = File.Create(config.OutFile))
                {
                    write(file);
                }
            }
        }

        internal static void InputLoop(Phonology phono, TextReader reader, TextWriter writer, TextWriter err, TraceWriter trace = null)
        {
            string line;
            for (int index = 0; (line = reader.ReadLine()) != null; index++)
            {
                _inputBuffer.AppendLine(line);

                Word word;
                try
                {
                    word = new Word(phono.SymbolSet.Pronounce(line));
                }
                catch (SpellingException ex)
                {
                    // an unreadable word gives a blank output line, so that output
                    // line N always corresponds to input line N
                    err.WriteLine(ex.Message);
                    writer.WriteLine();
                    trace?.Error(index, line, ex.Message);
                    continue;
                }
                trace?.Input(index, line, word);
                phono.RuleSet.ApplyAll(word);

                var output = SafeMakeString(phono, word, err);
                writer.WriteLine(output);
                trace?.Output(output, word);
            }
        }

        public static string SafeMakeString(Phonology phono, Word word, TextWriter err)
        {
            StringBuilder str = new StringBuilder();
            foreach(var seg in word)
            {
                try
                {
                    str.Append(phono.SymbolSet.Spell(seg.Matrix).Label);
                }
                catch (SpellingException ex)
                {
                    err.WriteLine(ex.Message);
                    str.Append(seg.Matrix.ToString());
                }
            }
            return str.ToString();
        }

        internal static Config ParseArgs(string[] args)
        {
            var rv = new Config();

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];

                switch (arg)
                {
                    case "-i":
                    case "--in":
                    {
                        if (++i >= args.Length)
                        {
                            throw new ArgumentException("Argument required for " + arg);
                        }
                        rv.InFile = args[i];
                        break;
                    }

                    case "-o":
                    case "--out":
                    {
                        if (++i >= args.Length)
                        {
                            throw new ArgumentException("Argument required for " + arg);
                        }
                        rv.OutFile = args[i];
                        break;
                    }

                    case "-d":
                    case "--debug":
                        rv.LogLevel = Log.Level.Debug;
                        break;

                    case "-q":
                    case "--quiet":
                        rv.LogLevel = Log.Level.Error;
                        break;

                    case "-w":
                    case "--warn-fatal":
                        rv.WarningLevel = Log.Level.Warning;
                        break;

                    case "-v":
                    case "--verbose":
                        rv.LogLevel = Log.Level.Verbose;
                        break;

                    case "--dump-json":
                        rv.DumpJson = true;
                        break;

                    case "--check":
                        rv.Check = true;
                        break;

                    case "--trace-json":
                    {
                        if (++i >= args.Length)
                        {
                            throw new ArgumentException("Argument required for " + arg);
                        }
                        rv.TraceFile = args[i];
                        break;
                    }

                    case "-h":
                    case "--help":
                        /* Using an exception here is effective, but kind of gross */
                        throw new ArgumentException(HelpMessage);

                    case "--version":
                        /* Using an exception here is effective, but kind of gross */
                        throw new ArgumentException(VersionMessage);

                    default:
                        rv.PhonixFile = arg;
                        break;
                }
            }

            if (rv.PhonixFile == null)
            {
                throw new ArgumentException("You must give the name of a Phonix file");
            }
            if (rv.Check && (rv.DumpJson || rv.TraceFile != null))
            {
                throw new ArgumentException("--check can't be combined with --dump-json or --trace-json");
            }
            foreach (var (other, what) in new[] { (rv.PhonixFile, "Phonix file"), (rv.InFile, "input file") })
            {
                if (SamePath(rv.OutFile, other))
                {
                    throw new ArgumentException(String.Format("-o {0} would overwrite the {1}", rv.OutFile, what));
                }
            }
            if (rv.TraceFile != null)
            {
                if (rv.DumpJson)
                {
                    throw new ArgumentException("--dump-json reads no words, so it can't be combined with --trace-json");
                }
                foreach (var (other, what) in new[] { (rv.PhonixFile, "Phonix file"), (rv.InFile, "input file"), (rv.OutFile, "output file") })
                {
                    if (SamePath(rv.TraceFile, other))
                    {
                        throw new ArgumentException(String.Format("--trace-json {0} would overwrite the {1}", rv.TraceFile, what));
                    }
                }
            }

            return rv;
        }

        // Whether two paths name the same file, ignoring case where the file
        // system usually does (links aren't followed)
        private static bool SamePath(string a, string b)
        {
            if (a == null || b == null)
            {
                return false;
            }
            var comparison = OperatingSystem.IsWindows() || OperatingSystem.IsMacOS()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;
            return String.Equals(Path.GetFullPath(a), Path.GetFullPath(b), comparison);
        }

        public const string ProjectUrl = "https://github.com/jaspax/phonix";

        private static string HelpMessage
        {
            get
            {
                string msg = 
                    "phonix [language-file] -i [input-file] -o [output-file]\n" +
                    "   -i, --in            specify the lexicon input file\n" +
                    "   -o, --out           specify the lexicon output file\n" +
                    "   -q, --quiet         print only fatal errors (with -w, the first warning)\n" +
                    "   -d, --debug         print debugging messages\n" +
                    "   -v, --verbose       print extra verbose messages (more than -d)\n" +
                    "   -w, --warn-fatal    exit on the first warning, as a fatal error\n" +
                    "   --dump-json         print the compiled phonology as JSON, and exit\n" +
                    "   --trace-json FILE   write each rule applied to each word to FILE, as JSON Lines\n" +
                    "   --check             check the Phonix file, print its errors and warnings as JSON, and exit\n" +
                    "   -h, --help          show this help message\n" +
                    "   --version           show the phonix version\n\n" +
                    "For documentation of the Phonix language, see " + ProjectUrl;

                return msg;
            }
        }

        private static string VersionMessage
        {
            get
            {
                return String.Format("phonix {0}, (c) 2011 by Jesse Bangs", Version);
            }
        }

        // the assembly's informational version, which the .NET SDK suffixes
        // with the git commit the binary was built from (e.g. "1.0.0+852db38...")
        public static string BuildInfo
        {
            get
            {
                var attr = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>();
                return attr == null ? "unknown" : attr.InformationalVersion;
            }
        }

        public static string Version
        {
            get
            {
                var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("version");
                var version = new StreamReader(stream).ReadToEnd();
                return version.TrimEnd();
            }
        }
    }
}
