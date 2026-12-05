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

        public event Action<string> ParseBegin;
        public event Action<string> ParseEnd;

        public void Parse(Phonology phono)
        {
            try
            {
                ParseBegin?.Invoke(_currentFile);

                // read the whole file first, so that errors from the lexer come
                // before those from the parser, as they did with ANTLR3
                ((BufferedTokenStream) TokenStream).Fill();

                var errors = new PhonixErrorStrategy(_currentFile);
                ErrorHandler = errors;
                RemoveErrorListeners();
                AddParseListener(new PhonologyBuilder(this, phono, errors));

                parseRoot();

                if (errors.HasErrors)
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

            try
            {
                // first try opening the file directly
                var file = File.OpenText(importedFile);
                return GetParserForStream(importedFile, file);
            }
            catch (FileNotFoundException)
            {
                // look for a file in the same directory as the current file
                try
                {
                    if (currentFile == null)
                    {
                        throw new FileNotFoundException(null, importedFile);
                    }

                    // only attempt this block if the currentFile is not null
                    var currentFilePath = Path.GetFullPath(currentFile);
                    var currentFileDir = Path.GetDirectoryName(currentFilePath);
                    var importPath = Path.Combine(currentFileDir, importedFile);

                    var file = File.OpenText(importPath);
                    return GetParserForStream(importPath, file);
                }
                catch (FileNotFoundException)
                {
                    // look for an embedded resource. Exceptions thrown here are allowed to propagate.
                    var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(importedFile);
                    if (stream == null)
                    {
                        throw new FileNotFoundException(null, importedFile);
                    }
                    return GetParserForStream(importedFile, new StreamReader(stream));
                }
            }
        }

        private static PhonixParser GetParserForStream(string filename, TextReader reader)
        {
            string text;
            using (reader)
            {
                text = reader.ReadToEnd();
            }

            var lexer = new PhonixLexer(CharStreams.fromString(text));
            var parser = new PhonixParser(new CommonTokenStream(lexer));
            parser.Interpreter = new StrictPredictionSimulator(parser, _ATN, decisionToDFA, sharedContextCache);
            parser._currentFile = filename;
            return parser;
        }
    }
}
