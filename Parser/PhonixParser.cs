using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Phonix.Parse
{
    // Parses a phonix file (and the files it imports) into a Phonology. The
    // work is done by PhonixLexer and PhonixGrammar.
    public class PhonixParser
    {
        private readonly string _currentFile;
        private readonly string _text;

        public event Action<string> ParseBegin;
        public event Action<string> ParseEnd;

        private PhonixParser(string filename, TextReader reader)
        {
            _currentFile = filename;
            using (reader)
            {
                _text = reader.ReadToEnd();
            }
        }

        // Parse the file into phono. Errors are written to stderr as they're
        // found; if there were any, a ParseException is thrown at the end.
        public void Parse(Phonology phono)
        {
            try
            {
                ParseBegin?.Invoke(_currentFile);

                var tokens = PhonixLexer.Tokenize(_text, Console.Error).ToArray();
                var recognizer = new Recognizer(_currentFile, tokens, Console.Error);
                var grammar = new PhonixGrammar(recognizer, phono, file => ParseImport(file, phono));

                var result = Pidgin.ParserExtensions.Parse(grammar.parseRoot, tokens);
                if (!result.Success)
                {
                    // parseRoot recovers from every error, so this can't happen
                    throw new InvalidOperationException("Internal parser error: " + result.Error);
                }

                if (recognizer.HasErrors)
                {
                    throw new ParseException(_currentFile);
                }
            }
            finally
            {
                ParseEnd?.Invoke(_currentFile);
            }
        }

        private void ParseImport(string importFile, Phonology phono)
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

        // this overload is used internally for parsing imports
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
                return new PhonixParser(importedFile, file);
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
                    return new PhonixParser(importPath, file);
                }
                catch (FileNotFoundException)
                {
                    // look for an embedded resource. Exceptions thrown here are allowed to propagate.
                    var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(importedFile);
                    if (stream == null)
                    {
                        throw new FileNotFoundException(null, importedFile);
                    }
                    return new PhonixParser(importedFile, new StreamReader(stream));
                }
            }
        }

        public static PhonixParser StringParser(string str)
        {
            return new PhonixParser("<string>", new StringReader(str));
        }
    }
}
