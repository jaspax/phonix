# CLAUDE.md

Guidance for working in the Phonix codebase. Keep this file evergreen: describe the
project and how to work in it, not transient plans. Current modernization tasks live in
[`MODERNIZATION.md`](MODERNIZATION.md), not here.

## What Phonix is

Phonix is a command-line interpreter for a domain-specific language that models
phonological transformations — both synchronic linguistic processes and diachronic sound
changes. A `.phonix` program declares a set of phonological *features*, *symbols*, and
*rules*; the interpreter then reads a word list (one word per line), applies the rules to
each word, and writes the transformed word list out.

```
phonix language.phonix -i input_wordlist.txt -o output_wordlist.txt
```

Rules operate on **distinctive features**, not string matching — e.g.
`[+cons +hi] => [-ant +dist] / _ [+fr]` ("a consonant that is high becomes non-anterior and
distributed before a front vowel"). See `examples/romanian.phonix` for a complete program
and `doc/phonix.texinfo` for the full language reference.

The implementation is C# on .NET 10. A modernization effort (parser, docs, CI, packaging)
is under way; see `MODERNIZATION.md` for status.

## Repository layout

| Path | Contents |
|---|---|
| `Core/` | The interpreter: domain model (features, symbols, segments, rules, words), rule engine, and the CLI `Shell`. ~40 source files, one class each. |
| `Parser/` | The parser, written with the [Pidgin](https://github.com/benjamin-hodgson/Pidgin) parser-combinator library: `PhonixParser.cs` (public API, file/import resolution), `PhonixLexer.cs` (tokens), `PhonixGrammar.cs` (the grammar rules and their semantic actions), `Recognizer.cs` (ANTLR3-compatible error reporting and recovery), plus the model-construction helpers in `Util.cs` and `SemanticContext.cs`. |
| `Resx/` | Embedded resources compiled into the executable: the standard library (`std.features`, `std.symbols`, `std.symbols.ipa`, …) that `.phonix` files pull in via `import`, plus the `version` string. |
| `Test/` | NUnit 4 unit tests, mirroring `Core/` file-for-file. |
| `TestE2E/` | End-to-end tests that run the locally built `phonix` executable as a child process against fixture inputs (e.g. `examples/romanian.*`). |
| `examples/` | Sample programs with paired `.input` / `.output` fixtures used by the E2E tests. |
| `doc/` | The reference manual (`phonix.texinfo`) plus DocBook / man-page artifacts. |
| `.github/workflows/` | CI: build, unit and E2E tests, publish, and E2E against the published binary, on Linux/Windows/macOS. |
| `wiki/` | Git submodule for the project wiki (currently empty/uninitialized; being moved to the GitHub project wiki). |

## Architecture

The data flow for a run is:

1. **Parse** (`Parser/`). `PhonixParser.FileParser(file)` reads the file; `Parse(phono)`
   tokenizes it (`PhonixLexer`) and runs the grammar (`PhonixGrammar`), Pidgin parsers
   over the token stream, one per rule of the original ANTLR3 grammar. The parsers build
   the `Phonology` model *directly during the parse* (no syntax tree), calling the
   factories in `Util.cs`. That's deliberate: the error messages for an erroneous file,
   which the E2E tests pin, depend on exactly when each part of the model is built.
   `Recognizer.cs` reproduces ANTLR3's error handling: per-rule error reporting, recovery
   by skipping to a token in the FOLLOW sets of the rules in progress (declared with
   `FollowedBy(...)` at each invocation), and continuing after semantic errors. Read its
   header comment before changing the grammar. `import` statements recurse into
   `ParseImport`, which resolves a name relative to the working directory, then the
   importing file's directory, then the embedded `std.*` resources.

2. **Model** (`Core/`). A `Phonology` is a container of three sets:
   - `FeatureSet` — the declared features. A `Feature` is `Unary`, `Binary`, `Scalar`, or
     `Node` (`*Feature.cs`); values live in `FeatureValue` / `FeatureMatrix` (a bundle of
     feature values describing one segment).
   - `SymbolSet` — the mapping between written symbols and feature matrices.
     `Pronounce(string)` turns written input into segments; `Spell(matrix)` turns a segment
     back into the best-matching symbol. Handles multi-char symbols (`CompositeSymbol`) and
     `Diacritic`s.
   - `RuleSet` — the ordered rules. A `Rule` matches a window of segments via a `Matcher`
     (`MatrixMatcher`) and transforms them via a `Combiner` (`MatrixCombiner`), within a
     `RuleContext`. The many `*Segment.cs` types (`Action`, `Context`, `Step`, `Backstep`,
     `Deleting`, `Inserting`, `Multi`) model the pieces of a rule's match/change/environment.

3. **Apply** (`Core/Shell.cs`). `InputLoop` reads the word list line by line, calls
   `SymbolSet.Pronounce` to build a `Word` (a sequence of segments; see `Word`, `WordSlice`,
   `WordNode`, `Syllable`, `Tier`), runs `RuleSet.ApplyAll(word)`, then spells each segment
   back out. Syllabification is handled by `SyllableBuilder`.

`Shell` is the entry point: `ParseArgs` (manual arg parsing, no library), the input loop, a
crash handler (`Core/Crash.cs`) that writes `PhonixCrashReport.txt` on unhandled exceptions, and
`Log.cs` for the debug/verbose output that makes rule application traceable.

## Build, test, run

Requires the .NET 10 SDK. The solution is `Phonix.slnx`; projects are `Core/Phonix.csproj`
(the interpreter: `Core/` + `Parser/` as one exe assembly, since they're mutually dependent),
`Test/Phonix.Test.csproj`, and `TestE2E/Phonix.TestE2E.csproj`. Shared settings
(target framework, warnings-as-errors) live in `Directory.Build.props`.

```
dotnet build                                      # builds Core/bin/Debug/net10.0/phonix
dotnet test                                       # unit + end-to-end tests
dotnet test Test/Phonix.Test.csproj               # unit tests only
dotnet run --project Core -- prog.phonix -i in.txt -o out.txt
```

- The E2E tests run the `phonix` executable copied into their own output directory by the
  project reference; set `PHONIX_EXE` to test a different binary. They record *current*
  behavior. Use `PhonixRun`, which asserts the exact stdout, stderr and exit code of a whole
  run, for new tests. Tests that pin ANTLR3 error-recovery artifacts (still reproduced by
  the Pidgin parser) are tagged `[Category("ErrorRecovery")]`; they may change when error
  reporting is deliberately improved (`--filter TestCategory!=ErrorRecovery`).
- A test that records a known bug or a manual error says so in a comment, citing the GitHub
  issue. When fixing the bug, update the test's expectation.
- **Release binaries** are self-contained, trimmed single files:
  `dotnet publish Core -c Release -r <rid>` or `make publish [RID=...]` → `dist/<rid>/`.
  Supported RIDs: `linux-x64`, `win-x64`, `osx-arm64`. Trimming is on, so if you add
  reflection-heavy code, check `make testpublish` (E2E against the published binary).
- The `Makefile` holds only convenience wrappers (`build`, `test`, `publish`) and
  the texinfo `doc` targets.

## Conventions

- One public class per file; the filename matches the class. Tests mirror this layout.
- `namespace Phonix` (core) / `Phonix.Parse` (parser) / `Phonix.TestE2E`.
- The grammar builds the model inline via semantic actions — when changing language syntax,
  the rules in `Parser/PhonixGrammar.cs` and the factories in `Parser/Util.cs` usually change
  together. Each rule is commented with its definition in grammar notation; keep those
  comments, and the `FollowedBy` sets, in step with the code.
- Embedded resources in `Resx/` are the standard library. Every file there is embedded
  automatically under its bare file name (e.g. `std.features`), which is the name `import`
  and `GetManifestResourceStream` look up.
- `Resx/version` is the single source of truth for the version string (embedded into the
  binary, used as the assembly version, and included by the manual). User-facing changes go
  under "Unreleased" in `CHANGELOG.md`.

## Git

- The default branch (on GitHub and locally) is `master`; there is no `main`. Do work on a
  feature branch and open PRs against `master`.
- The `wiki/` submodule points at an external wiki repo — don't expect it populated locally.
