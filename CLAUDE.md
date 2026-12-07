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
and `doc/src/` (the Markdown manual) for the full language reference.

The implementation is C# on .NET 10. A modernization effort (parser, docs, CI, packaging)
is under way; see `MODERNIZATION.md` for status.

## Repository layout

| Path | Contents |
|---|---|
| `Core/` | The interpreter: domain model (features, symbols, segments, rules, words), rule engine, and the CLI `Shell`. ~40 source files, one class each. |
| `Parser/` | The ANTLR4 grammar (`Phonix.g4`, syntax only, no actions); `PhonologyBuilder.cs`, the parse listener that builds the model; error handling (`ErrorReporter.cs`, the error listener that prints errors; `SyntaxErrorMessage.cs`, which words syntax errors; `DeclarationErrorStrategy.cs`, which recovers by skipping to the next declaration); partial-class extensions of the generated lexer and parser (`PhonixParserExt.cs`: `FileParser`, `Parse`, import resolution); the precompiled standard library (`PrecompiledLibrary.cs`, and its data, `PrecompiledLibrary.Generated.cs`); model-construction helpers (`Util.cs`, `SemanticContext.cs`); `--dump-json` (`DeclarationRecorder.cs`, a second parse listener that describes each declaration as written and resolved; `PhonologyListing.cs`, which collects the descriptions and writes the JSON); `--check`
(`Diagnostics.cs`, which collects errors and warnings in place of `ErrorReporter` printing
them; `UnboundVariables.cs` and `UnmatchableTerms.cs`, checks of the rules' descriptions). The lexer/parser C# is generated into `obj/` at build time and not committed. |
| `Resx/` | Embedded resources compiled into the executable: the standard library (`std.features`, `std.symbols`, `std.symbols.ipa`, …) that `.phonix` files pull in via `import`, plus the `version` string. |
| `Test/` | NUnit 4 unit tests, mirroring `Core/` file-for-file. |
| `TestE2E/` | End-to-end tests that run the locally built `phonix` executable as a child process against fixture inputs (e.g. `examples/romanian.*`). |
| `examples/` | Sample programs with paired `.input` / `.output` fixtures used by the E2E tests. |
| `doc/` | The reference manual: Markdown chapters in `doc/src/` (ordered by `SUMMARY.md`), built into a website with mdBook (`book.toml`, `make doc`) and published to the GitHub wiki by `mkwiki.py`. |
| `.github/workflows/` | CI: build, unit and E2E tests, publish, and E2E against the published binary, on Linux/Windows/macOS. |

## Architecture

The data flow for a run is:

1. **Parse** (`Parser/`). `PhonixParser.FileParser(file)` builds a parser; `Parse(phono)`
   parses the file with the ANTLR4 parser generated from `Phonix.g4`. The grammar has no
   actions: `PhonologyBuilder`, a *parse listener*, builds the `Phonology` model as each
   rule completes (declarations must be added in order, since later ones refer to earlier
   ones). Each `Exit…` method computes a node's value from its children's values; `Util.cs`
   holds the factories it calls. `import` statements recurse into `ParseImport`, which
   resolves a path relative to the working directory, then the importing file, then as an
   embedded `std.*` resource. The `std.*` files are precompiled: their declarations are
   replayed by `PrecompiledLibrary` instead of parsed, to save startup time (except with
   `--dump-json` or `--check`, which parse them). Errors are printed to stderr as they're found by
   `ErrorReporter`: syntax errors as `<file> line <n>, column <c>: Expected X, but found Y`
   (worded by `SyntaxErrorMessage`), semantic errors from the builder as
   `<file> line <n>: <message>`. After a syntax error, `DeclarationErrorStrategy` skips the
   rest of that declaration, so each mistake is reported once and later declarations are
   still checked. Any error makes `Parse` throw `ParseException` at the end of the file.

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
`Log.cs` for the debug/verbose output that makes rule application traceable, and
`TraceWriter.cs` for the same trace as JSON Lines (`--trace-json`).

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
  behavior, which is the contract changes must preserve. Use `PhonixRun`, which
  asserts the exact stdout, stderr and exit code of a whole run, for new tests.
  `ExpectParseErrors` takes each error as `"<line>: <message>"`, or
  `"<line>, column <c>: <message>"` for syntax errors. When a change alters a syntax error
  message, check that the new one still says clearly what's wrong and where.
- A test that records a known bug or a manual error says so in a comment, citing the GitHub
  issue. When fixing the bug, update the test's expectation.
- **Building needs Java 11+** (`JAVA_HOME` or `java` on `PATH`): the `Antlr4BuildTasks`
  package runs the ANTLR4 tool on `Parser/Phonix.g4` during `dotnet build` and generates the
  lexer, parser and listener into `obj/`. The tool jar is downloaded on first build.
- **Release binaries** are native executables compiled ahead of time (Native AOT, which
  makes startup ~25x faster than a JIT build; see `Core/Phonix.csproj`):
  `dotnet publish Core -c Release -r <rid>` or `make publish [RID=...]` → `dist/<rid>/`.
  Supported RIDs: `linux-x64`, `win-x64`, `osx-arm64`. AOT can't cross-compile between
  operating systems, so publish each RID on its own OS; it needs the platform's native
  toolchain (clang on Linux, Xcode on macOS, the VS C++ build tools on Windows). The
  project is marked `IsAotCompatible`, so code AOT or trimming can't handle (e.g.
  reflection) fails the ordinary build; still check `make testpublish` (E2E against the
  published binary) for such changes. AOT stack traces have no file/line numbers.
- **Releases** are automated: pushing a tag `v<Resx/version>` builds, tests and publishes a
  GitHub Release (`.github/workflows/release.yml`; the process is in `CONTRIBUTING.md`).
- The `Makefile` holds only convenience wrappers (`build`, `test`, `publish`, `doc`).
- **The manual** is Markdown built by mdBook (`make doc` → `doc/book/`). A language change
  should update the relevant chapter in `doc/src/language/`. The stdlib listings, the
  Romanian example and the license are `{{#include}}`d from the real files; don't paste
  copies. `doc/src/` is the **source of truth**: CI regenerates the GitHub wiki from it
  (`doc/mkwiki.py`) on every push to `master`, overwriting edits made on the wiki. Never
  edit the wiki directly.

## Conventions

- One public class per file; the filename matches the class. Tests mirror this layout.
- `namespace Phonix` (core) / `Phonix.Parse` (parser) / `Phonix.TestE2E`.
- Keep `Phonix.g4` free of actions. When changing language syntax, the grammar,
  `PhonologyBuilder` and the factories in `Parser/Util.cs` usually change together. The
  grammar also determines the wording of syntax errors (what's expected at each point,
  and the rule names `SyntaxErrorMessage` uses to describe strings), so restructuring it
  can change error messages; the E2E tests will tell you.
- Embedded resources in `Resx/` are the standard library. Every file there is embedded
  automatically under its bare file name (e.g. `std.features`), which is the name `import`
  and `GetManifestResourceStream` look up. The `std.*` files are also precompiled into
  `Parser/PrecompiledLibrary.Generated.cs`, which is checked in: after changing one, run
  `make stdlib` to regenerate it (a unit test fails until you do). A std file may use only
  what `PrecompiledLibrary` supports (features, and symbols of `+`/`-` values, one
  declaration per line); `make stdlib` says if it doesn't.
- `Resx/version` is the single source of truth for the version string (embedded into the
  binary, used as the assembly version, and included by the manual).
- Don't edit `CHANGELOG.md` in feature or bug-fix PRs: per-PR entries conflict with every
  other open branch. The changelog is written at release time from the git history since
  the last release, so describe user-facing changes clearly in commit messages and PR
  descriptions (and cite the issue, e.g. "Fixes #N").

## Git

- The default branch (on GitHub and locally) is `master`; there is no `main`. Do work on a
  feature branch and open PRs against `master`.
