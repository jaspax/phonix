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

        public event Action<string> ParseBegin;
        public event Action<string> ParseEnd;

        public void Parse(Phonology phono)
        {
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
            var importParser = FileParser(_currentFile, importFile);
            importParser.ParseBegin += (s) => this.ParseBegin?.Invoke(s);
            importParser.ParseEnd += (s) => this.ParseEnd?.Invoke(s);
            if (Listing != null)
            {
                Listing.AddImport(_currentFile, importParser._currentFile);
                importParser.Listing = Listing;
            }
            importParser.Parse(phono);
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

            // check for existence explicitly: a relative path with a missing
            // directory component throws DirectoryNotFoundException, not
            // FileNotFoundException, when opened.
            if (File.Exists(importedFile))
            {
                return GetParserForStream(importedFile, File.OpenText(importedFile));
            }

            if (currentFile != null)
            {
                var currentFileDir = Path.GetDirectoryName(Path.GetFullPath(currentFile));
                var importPath = Path.Combine(currentFileDir, importedFile);
                if (File.Exists(importPath))
                {
                    return GetParserForStream(importPath, File.OpenText(importPath));
                }
            }

            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(importedFile);
            if (stream == null)
            {
                throw new FileNotFoundException(null, importedFile);
            }
            return GetParserForStream(importedFile, new StreamReader(stream));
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
