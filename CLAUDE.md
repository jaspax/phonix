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

The implementation is C#. It is being migrated off the dead Mono/`gmcs`/ANTLR3 toolchain
onto standard .NET; see `MODERNIZATION.md` for status. The sections below describe the
build as it exists today and will be updated as the migration lands.

## Repository layout

| Path | Contents |
|---|---|
| `Core/` | The interpreter: domain model (features, symbols, segments, rules, words), rule engine, and the CLI `Shell`. ~40 source files, one class each. |
| `Parser/` | ANTLR3 grammar (`Phonix.g`) plus hand-written partial-class extensions (`PhonixParserExt.cs`), model-construction helpers (`Util.cs`), and `SemanticContext.cs`. Generated lexer/parser land in `Parser/` as `PhonixLexer.cs` / `PhonixParser.cs`. |
| `Resx/` | Embedded resources compiled into the executable: the standard library (`std.features`, `std.symbols`, `std.symbols.ipa`, …) that `.phonix` files pull in via `import`, plus the `version` string. |
| `Test/` | NUnit unit tests, mirroring `Core/` file-for-file. |
| `TestE2E/` | End-to-end tests that invoke the *installed* `phonix` binary against fixture inputs (e.g. `examples/romanian.*`). |
| `examples/` | Sample programs with paired `.input` / `.output` fixtures used by the E2E tests. |
| `doc/` | The reference manual (`phonix.texinfo`) plus DocBook / man-page artifacts. |
| `lib/` | Vendored binaries: the ANTLR3 tool jar and `Antlr3.Runtime.dll`. |
| `debian/` | `.deb` packaging. `CHANGELOG` at the root symlinks to `debian/changelog`. |
| `wiki/` | Git submodule for the project wiki (currently empty/uninitialized; being moved to the GitHub project wiki). |

## Architecture

The data flow for a run is:

1. **Parse** (`Parser/`). `PhonixParser.FileParser(file)` builds a parser; `Parse(phono)`
   walks the grammar. The grammar is **action-heavy**: semantic actions embedded in
   `Phonix.g` build the `Phonology` model *directly during the parse* (there are no AST
   rewrite rules). `import` statements recurse into `ParseImport`, which resolves `std.*`
   from embedded resources and other paths as files. `Util.cs` contains the factory logic
   the actions call.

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
crash handler (`Core/Crash.cs`) that writes a bug report on unhandled exceptions, and
`Log.cs` for the debug/verbose output that makes rule application traceable.

## Build, test, run (current — Makefile + Mono)

> This requires the legacy toolchain (`mono`/`gmcs`, a JRE for ANTLR3, `nunit-console` 2.6).
> Neither Mono nor .NET is assumed to be installed; see `MODERNIZATION.md` for the move to
> `dotnet build` / `dotnet test`.

```
make            # generate the parser, then compile bin/phonix.exe
make test       # build the unit-test library and run it via nunit-console
make teste2e    # build the .deb, install it, run the end-to-end suite (needs sudo)
make doc        # build PDF/HTML/info from doc/phonix.texinfo
make deb        # build .deb packages
make clean
```

The build is driven entirely by the hand-written `Makefile` (no `.csproj`/`.sln`). The
parser-generation step shells out to `java -jar lib/antlr-3.1.3.jar` against `Parser/Phonix.g`.
Run `make` from the repository root only; subdirectory builds are not supported.

## Conventions

- One public class per file; the filename matches the class. Tests mirror this layout.
- `namespace Phonix` (core) / `Phonix.Parse` (parser) / `Phonix.TestE2E`.
- The grammar builds the model inline via semantic actions — when changing language syntax,
  the action code in `Phonix.g` and the factories in `Parser/Util.cs` usually change together.
- Embedded resources in `Resx/` are the standard library; adding a built-in feature or symbol
  set means adding a resource and wiring it into the build's `-resource` list.
- `Resx/version` is the single source of truth for the version string (embedded into the
  binary and included by the manual and Debian changelog).

## Git

- Default working branch is `main`; **PRs target `master`.**
- The `wiki/` submodule points at an external wiki repo — don't expect it populated locally.
