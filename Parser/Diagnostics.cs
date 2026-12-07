using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Phonix.Parse
{
    // The errors and warnings found in a Phonix file and its imports, for
    // --check, which writes them as JSON (described in the manual,
    // doc/src/json.md; bump SchemaVersion when changing it incompatibly)
    // instead of printing them.
    internal class Diagnostics
    {
        public const int SchemaVersion = 1;

        private readonly JsonArray _diagnostics = new JsonArray();

        // The files being parsed: the innermost import last. Each has its
        // parser, which says where a warning was found, and the errors the
        // lexer found in it that haven't been added yet. The lexer reads a
        // whole file before the parser begins, so its errors are held back
        // until the parser reaches them, to keep the diagnostics in order.
        private class OpenFile
        {
            public PhonixParser Parser;
            public readonly List<(int Line, int Column, string Message)> LexerErrors = new List<(int, int, string)>();
        }
        private readonly Stack<OpenFile> _files = new Stack<OpenFile>();

        public bool HasErrors { get; private set; }

        public void Error(string file, int? line, int? column, string message)
        {
            AddLexerErrors(line);
            HasErrors = true;
            Add("error", file, line, column, message);
        }

        public void Warning(string file, int? line, string message)
        {
            AddLexerErrors(line);
            Add("warning", file, line, null, message);
        }

        // A warning about the declaration being parsed
        public void Warning(string message)
        {
            var parser = _files.Count > 0 ? _files.Peek().Parser : null;
            Warning(parser?.CurrentFile, parser?.CurrentDeclarationLine, message);
        }

        // Where a diagnostic about `line` of the file being parsed goes, if
        // it's found later: the position to give InsertWarning
        public int Position(int line)
        {
            AddLexerErrors(line);
            return _diagnostics.Count;
        }

        // A warning found after the parse, put at `position` from Position.
        // Warnings at later positions must be inserted first.
        public void InsertWarning(int position, string file, int line, string message)
        {
            _diagnostics.Insert(position, Make("warning", file, line, null, message));
        }

        // An error the lexer found in the file being parsed
        public void LexerError(int line, int column, string message)
        {
            HasErrors = true;
            _files.Peek().LexerErrors.Add((line, column, message));
        }

        public void BeginFile(PhonixParser parser)
        {
            // an import comes after the errors before it in the importing file
            if (_files.Count > 0)
            {
                AddLexerErrors(_files.Peek().Parser.CurrentDeclarationLine);
            }
            _files.Push(new OpenFile { Parser = parser });
        }

        public void EndFile()
        {
            AddLexerErrors(null);
            _files.Pop();
        }

        // Adds the lexer errors of the file being parsed up to `line` (a
        // lexer error comes first on the same line), or all of them
        private void AddLexerErrors(int? line)
        {
            if (_files.Count == 0)
            {
                return;
            }
            var file = _files.Peek();
            var ready = file.LexerErrors.Where(e => line == null || e.Line <= line).ToList();
            foreach (var error in ready)
            {
                file.LexerErrors.Remove(error);
                Add("error", file.Parser.CurrentFile, error.Line, error.Column, error.Message);
            }
        }

        private void Add(string severity, string file, int? line, int? column, string message)
        {
            _diagnostics.Add((JsonNode) Make(severity, file, line, column, message));
        }

        private static JsonObject Make(string severity, string file, int? line, int? column, string message)
        {
            var diagnostic = new JsonObject
            {
                ["severity"] = severity,
                ["file"] = file,
            };
            if (line.HasValue)
            {
                diagnostic["line"] = line.Value;
            }
            if (column.HasValue)
            {
                diagnostic["column"] = column.Value;
            }
            diagnostic["message"] = message;
            return diagnostic;
        }

        public void Write(Stream output)
        {
            var root = new JsonObject
            {
                ["schemaVersion"] = SchemaVersion,
                ["phonixVersion"] = Shell.Version,
                ["ok"] = !HasErrors,
                ["diagnostics"] = _diagnostics,
            };
            var options = new JsonWriterOptions
            {
                Indented = true,
                // write symbols as themselves, not as \u escapes
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            };
            using (var writer = new Utf8JsonWriter(output, options))
            {
                root.WriteTo(writer);
            }
            output.WriteByte((byte) '\n');
        }
    }
}
