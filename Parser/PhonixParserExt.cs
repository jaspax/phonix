using Antlr4.Runtime;
using System;
using System.IO;
using System.Reflection;

namespace Phonix.Parse
{
    // The public face of the parser generated from Phonix.g4: open a file with
    // FileParser(), then Parse() it into a Phonology. Parse errors are printed
    // to stderr as they're found, and then Parse() throws a ParseException.
    public partial class PhonixParser
    {
        private string _currentFile;
        private ErrorReporter _errors;

        // When set, a description of every declaration is recorded here, for
        // --dump-json. It's passed on to the parsers of imported files.
        internal PhonologyListing Listing { get; set; }

        // When set, errors are added here instead of printed, for --check.
        // It's passed on to the parsers of imported files.
        internal Diagnostics Diagnostics
        {
            get { return _errors.Diagnostics; }
            set { _errors.Diagnostics = value; }
        }

        internal string CurrentFile
        {
            get { return _currentFile; }
        }

        // The line on which the declaration being parsed begins. Listeners
        // exit a rule while it's still the parser's context.
        internal int? CurrentDeclarationLine
        {
            get { return Context?.Start?.Line; }
        }

        public event Action<string> ParseBegin;
        public event Action<string> ParseEnd;

        public void Parse(Phonology phono)
        {
            Diagnostics?.BeginFile(this);
            try
            {
                ParseBegin?.Invoke(_currentFile);

                // read the whole file first, so that errors from the lexer
                // come before those from the parser
                ((BufferedTokenStream) TokenStream).Fill();

                var builder = new PhonologyBuilder(this, phono, _errors);
                if (Listing != null)
                {
                    // Listeners exit rules in the reverse of the order they
                    // were added: adding the recorder first means it describes
                    // each declaration after the builder has added it.
                    Listing.BeginFile(_currentFile);
                    AddParseListener(new DeclarationRecorder(_currentFile, builder, Listing, phono));
                }
                AddParseListener(builder);
                parseRoot();

                if (_errors.HasErrors)
                {
                    throw new ParseException(_currentFile);
                }
            }
            finally
            {
                ParseEnd?.Invoke(_currentFile);
                Diagnostics?.EndFile();
            }
        }

        // An exception other than a parse error (e.g. a fatal warning, or a
        // failed import) escaping PhonologyBuilder ends the parse. ANTLR calls
        // the listener from each rule's `finally` as the exception unwinds, so
        // remove it to keep it from acting on the half-finished parse.
        protected override void TriggerExitRuleEvent()
        {
            try
            {
                base.TriggerExitRuleEvent();
            }
            catch
            {
                RemoveParseListeners();
                throw;
            }
        }

        internal void ParseImport(string importFile, Phonology phono)
        {
            // A std file is precompiled, unless a file on disk takes its
            // place. --dump-json and --check describe each declaration from
            // its parse tree, so they parse it.
            if (Listing == null && Diagnostics == null && FindFile(_currentFile, importFile) == null
                && PrecompiledLibrary.Find(importFile) is { } declarations)
            {
                ParseBegin?.Invoke(importFile);
                try
                {
                    PrecompiledLibrary.Load(importFile, declarations, phono);
                }
                finally
                {
                    ParseEnd?.Invoke(importFile);
                }
                return;
            }

            PhonixParser importParser;
            try
            {
                importParser = FileParser(_currentFile, importFile);
            }
            catch (FileNotFoundException ex) when (Diagnostics != null)
            {
                // with --check, a missing import is an error like any other,
                // so that the rest of the file is checked
                _errors.Report(CurrentDeclarationLine ?? ((ITokenStream) InputStream).LT(-1).Line,
                    String.Format("Could not find file '{0}'", ex.FileName));
                return;
            }
            importParser.ParseBegin += (s) => this.ParseBegin?.Invoke(s);
            importParser.ParseEnd += (s) => this.ParseEnd?.Invoke(s);
            if (Listing != null)
            {
                Listing.AddImport(_currentFile, importParser._currentFile);
                importParser.Listing = Listing;
            }
            importParser.Diagnostics = Diagnostics;
            try
            {
                importParser.Parse(phono);
            }
            catch (ParseException) when (Diagnostics != null)
            {
                // with --check, go on to check the rest of this file
                _errors.ImportFailed();
            }
        }

        // this is the public method for parsing a root file
        public static PhonixParser FileParser(string file)
        {
            return FileParser(null, file);
        }

        // Imports are resolved relative to the working directory, then to the
        // directory of the importing file, and finally as an embedded resource
        // (the std.* files).
        private static PhonixParser FileParser(string currentFile, string importedFile)
        {
            if (importedFile == null)
            {
                throw new ArgumentNullException("importedFile");
            }

            var path = FindFile(currentFile, importedFile);
            if (path != null)
            {
                return GetParserForStream(path, File.OpenText(path));
            }

            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(importedFile);
            if (stream == null)
            {
                throw new FileNotFoundException(null, importedFile);
            }
            return GetParserForStream(importedFile, new StreamReader(stream));
        }

        // The path of an imported file on disk, or null if there's none (and
        // so it can only be an embedded resource)
        private static string FindFile(string currentFile, string importedFile)
        {
            // check for existence explicitly: a relative path with a missing
            // directory component throws DirectoryNotFoundException, not
            // FileNotFoundException, when opened.
            if (File.Exists(importedFile))
            {
                return importedFile;
            }

            if (currentFile != null)
            {
                var currentFileDir = Path.GetDirectoryName(Path.GetFullPath(currentFile));
                var importPath = Path.Combine(currentFileDir, importedFile);
                if (File.Exists(importPath))
                {
                    return importPath;
                }
            }

            return null;
        }

        private static PhonixParser GetParserForStream(string filename, TextReader reader)
        {
            string text;
            using (reader)
            {
                text = reader.ReadToEnd();
            }

            var errors = new ErrorReporter(filename);
            var lexer = new PhonixLexer(CharStreams.fromString(text));
            lexer.RemoveErrorListeners();
            lexer.AddErrorListener(errors);

            var parser = new PhonixParser(new CommonTokenStream(lexer));
            parser.RemoveErrorListeners();
            parser.AddErrorListener(errors);
            parser.ErrorHandler = new DeclarationErrorStrategy();
            parser._currentFile = filename;
            parser._errors = errors;
            return parser;
        }
    }
}
