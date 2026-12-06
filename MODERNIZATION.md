# Phonix Modernization Plan

Working document for revitalizing Phonix onto a modern toolchain. The code itself is sound
and feature-complete; this is almost entirely a toolchain/infrastructure effort. Each
numbered item below is sized to become a GitHub issue once GH integration is in place.

**Decided direction:** stay compiled C# (not a rewrite in Rust/Go/Python); move off the dead
Mono/`gmcs`/ANTLR3/texinfo stack onto standard, maintained .NET tooling.

Status legend: `[ ]` todo · `[~]` needs a decision · `[x]` done.

---

## 1. Core toolchain: Mono → standard .NET  *(agreed, do first)*

The single highest-leverage change; everything else builds on it.

- [x] **1.1 Target .NET 8 LTS, cross-platform.** Drop Mono entirely. Confirm the Core
  sources compile under modern `csc` (expected to be near-clean — the code uses generics, a
  little LINQ, some `var`/string interpolation, and **no `async`**; nothing that needs Mono).
  > **Done — on .NET 10 LTS, not 8.** .NET 8 reached end of support in Nov 2026, so 10
  (LTS through Nov 2028) is the right target. Core compiled clean apart from one dead
  field. One real runtime difference fixed: `Process.Start(url)` no longer shell-executes on
  .NET Core. That code path (the crash handler's dead Google Code bug-report link) was then
  removed entirely; the handler now prints the exception to stderr and writes
  `PhonixCrashReport.txt`, with no interactive prompt. `examples/romanian` output is
  byte-identical.
- [x] **1.2 Introduce SDK-style project files.** Replace the hand-written `Makefile` as the
  build driver with `.csproj`s — suggested split: `Phonix.Core` (library), `Phonix.Cli`
  (the `Shell` entry point), `Phonix.Tests`, `Phonix.TestsE2E`, tied together by a `.sln`.
  Embed `Resx/` via `<EmbeddedResource>`. Keep a thin `Makefile`/`justfile` only for
  convenience wrappers (docs, packaging) if desired.
  > **Done, with a deviation:** `Core/` and `Parser/` are mutually dependent (`Shell` uses the
  parser, the parser builds `Core` types), so they're one exe project, `Core/Phonix.csproj`
  (assembly `phonix`), rather than separate Core/Cli projects. Tests use `InternalsVisibleTo`.
  A Core/Cli split is still possible later if it buys anything. `Phonix.slnx` ties it
  together; `Makefile` is now thin wrappers (including `make doc`, see §4).
  **ANTLR3:** NuGet only has the 3.5.x runtime, which is *not* API-compatible with
  3.1.3-generated code, and regenerating with the 3.5 tool would change the parser right
  before the §7 baseline. So the 3.1 `Antlr3.Runtime.dll` stays vendored, and the generated
  `PhonixLexer.cs`/`PhonixParser.cs` are now **committed** (the 3.1.3 tool always exits
  non-zero on modern JVMs; see `Parser/generate.sh`), so normal builds need no Java. Both
  go away in §3.
- [x] **1.3 Retire the SVN/Mono cruft.** Dead `$Revision$`/`$HeadURL$` keywords in sources;
  committed `.mdb`/`.pdb`/`Antlr3.Runtime.*` binaries in `lib/`; the `mono` wrapper in
  `phonix.sh`. Replace vendored DLLs with NuGet references. Add a real `.gitignore`.
  > **Done**, except the `debian/` directory, which is left for the §1.4 decision. SVN keywords
  replaced by the SDK's commit-stamped informational version in the crash report. The
  `.mdb`/`.pdb`/`.xml`/`Antlr3.Utility.*` files and `phonix.sh` are removed. The runtime DLL
  stays (see 1.2).
- [x] **1.4 Packaging via `dotnet publish`.** Self-contained, single-file, cross-platform
  binaries replace the Debian `.deb`/`mono`-wrapper scheme. Decide whether to keep a `.deb`
  target at all (probably not worth it once a self-contained binary exists).
  > **Done. Decisions:** self-contained single-file binaries (the core use case is "download one
  file and run it"); targets **linux-x64, win-x64, osx-arm64** only (add others on request);
  **`.deb` dropped** (`debian/` removed; its changelog became `CHANGELOG.md`); the **GitHub
  project page is the documentation home**, and `-h` gives the CLI summary and points there;
  **no macOS signing/notarization** (the README documents the `xattr` / "Open Anyway" and
  SmartScreen workarounds). Builds are trimmed, compressed, and use invariant globalization
  (no libicu dependency), which takes them from ~74 MB to ~13 MB. The trimmed build passes the
  full E2E suite and gives identical output and debug traces on `perf/` and an IPA sample.
  Later, the release binaries switched to **Native AOT** (~3 MB): JIT compilation was most
  of the time of a short run, which AOT cuts from ~250 ms to ~10 ms, for callers that run
  phonix many times. AOT stack traces lose file/line numbers.
  The version now comes from `Resx/version`. `make publish` / `make testpublish`; CI
  publishes each RID, re-runs E2E against it, and uploads it as an artifact.

## 2. Test framework: NUnit 2.6 → NUnit 4  *(agreed)*

- [x] **2.1 Upgrade to NUnit 4 + `Microsoft.NET.Test.Sdk` + `NUnit3TestAdapter`**, run via
  `dotnet test`. Mostly mechanical. Known snags: `ExpectedException` (removed → `Assert.Throws`)
  and the classic `Assert` model → `Assert.That` where needed.
  > **Done** on NUnit 4.6 (NUnit 5.0 has since shipped; upgrading is a possible follow-up).
  Classic asserts → `ClassicAssert` via a global `using NUnit.Framework.Legacy`;
  `[ExpectedException]` → `Assert.Throws`. 141/141 pass.
- [x] **2.2 Re-home the E2E tests to the local compiled binary.** They currently `dpkg -i` a
  `.deb` and invoke the system-installed `phonix` — this was deliberate: it made the E2E run
  *implicitly double as a test of the install scripts*. With §1.4 packaging (`dotnet publish`
  self-contained binary), that install-script coverage becomes **obsolete**, so just point the
  `PhonixWrapper` harness at the locally built/published binary (or invoke the CLI in-process),
  dropping the sudo/dpkg dependency entirely. If any install-path smoke test is still wanted
  later, make it a separate, explicit packaging test rather than something the whole E2E suite
  pays for on every run.
  > **Done.** `PhonixWrapper` runs the `phonix` apphost copied into the E2E output dir by the
  project reference (override: `PHONIX_EXE`). 83/83 pass under `dotnet test`.

## 3. Parser: ANTLR3 → modern parser  *(needs a decision — see below)*

ANTLR3's C# target is abandoned and the current grammar is built with the 2009-era tool jar.
> **🚦 Hard gate — zero behavioral change.** Whichever framework/model we pick, the migrated
> parser must accept every existing `.phonix` program and produce **byte-identical** output and
> error messages. This is a release blocker, not a goal: the full E2E suite (§7) must pass
> green against a baseline snapshot captured from the *current* build **before** any parser work
> begins, and the parser migration (§3.3) is not "done" until it does. Enriching the E2E suite
> (§7) is therefore a **precondition** of starting §3.

A move to **ANTLR4 is the stated must-have** as the baseline; alternatives are worth a short
spike first. The decision splits into **two independent axes** — don't conflate them:

**Axis A — framework** (ANTLR3 is dead; this must change). **Axis B — parse-time model:**
keep building the runtime `Phonology` inline via semantic actions, or move to an **AST + a
visitor** that constructs the runtime object as a separate pass. Neither framework forces a
choice on Axis B: ANTLR4 *supports* embedded actions (it only discourages them), and parser
combinators can either return values inline or emit an AST. So the AST rewrite is an optional
improvement, not a consequence of any framework choice.

**Context on Axis B (the real motivation, independent of the dead toolchain):**
`Parser/Phonix.g` is small (~440 lines, 44 rules) but **action-heavy** — ~144 inline
semantic-action blocks that build the model *directly during the parse*, with `returns [...]`
values threaded rule-to-rule, and **no AST `rewrite ->` rules.** That inline model is
convenient but is a known pain point: parse-time behavior lives inside grammar-string actions
where it's **mostly invisible to code-quality/analysis/refactoring tools**, and the file is
**annoying to edit.** Moving to an AST + visitor would surface that logic as ordinary,
analyzable C#. **On the table, not required** — can be adopted incrementally, or deferred,
regardless of which framework we land on.

- [~] **3.1 Decide the framework (Axis A).** (ANTLR4 port: see 3.3.) Options:
  - **ANTLR4** (the stated baseline). Maintained C# runtime (`Antlr4.Runtime.Standard` NuGet)
    with MSBuild codegen (`Antlr4BuildTasks`, which can fetch the Java tool at build time).
    Grammar stays declarative; can carry embedded actions near-as-is for a lower-risk first
    port, or pair with a generated visitor (Axis B). Keeps a Java build dependency.
  - **Parser combinators — Pidgin** (the researched alternative; recommend evaluating first).
    Pure C#, no Java, no codegen, no separate grammar file — the whole parser is ordinary C#,
    which directly addresses the "invisible to tooling / annoying to edit" pain. Pidgin is the
    mature, production-grade, strongly-typed option (Parlot is faster but lower-level/less
    ergonomic; Sprache/Superpower are older/less maintained). Trade-off: hand-written parser
    rather than a declarative grammar; no off-the-shelf grammar reuse.
  - **Recommendation:** time-box a one-rule spike in each (e.g. `ruleDecl` + `matrix`), then
    commit. Pidgin leads on the editing/tooling pain and dropping Java; ANTLR4 is the safe
    baseline if we want to keep a formal grammar artifact.
- [~] **3.2 Decide the parse-time model (Axis B), separately.** Inline-actions (minimal change)
  vs. **AST + visitor** (addresses the tooling/edit pain). Recommended as a deliberate, possibly
  incremental improvement — but scope it as optional so it can't block the Axis-A move. If
  chosen, the AST node types become the stable contract between parser and model construction.
- [x] **3.3 Port the grammar** to the chosen framework, preserving the model-construction logic
  in `Parser/Util.cs` (it should survive largely intact regardless of choice — and becomes the
  body of the visitor if Axis B is taken).
  > **Done on branch `parser-antlr4` (draft PR, competing with a Pidgin port).** Choices:
  > - *Axis A:* **ANTLR4** (`Antlr4.Runtime.Standard` 4.13.1). The parser is **generated at
  >   build time** by `Antlr4BuildTasks` from `Parser/Phonix.g4`; nothing generated is
  >   committed, so the grammar is the single source and can't drift from the code. Cost:
  >   building needs Java 11+ (CI installs it with `actions/setup-java`).
  > - *Axis B:* **action-free grammar + listener.** `Phonix.g4` has no actions. The model is
  >   built by `PhonologyBuilder`, a *parse* listener (not a visitor over the finished tree),
  >   because declarations must be added in order and errors must interleave with syntax
  >   errors exactly as before. `Util.cs` and `SemanticContext.cs` are unchanged.
  > - *Error compatibility:* `PhonixErrorStrategy` reproduces ANTLR3's reporting and recovery
  >   (every error printed, no single-token insertion/deletion, resync to the union of the
  >   follow sets in progress); `StrictPredictionSimulator` turns off an ANTLR4 prediction
  >   heuristic that reports errors later than ANTLR3 did; `PhonologyBuilder` reproduces how
  >   the old inline actions aborted a rule when a list element failed. All E2E tests pass
  >   unchanged except `CommentAtEndOfFileWithoutNewline` (ErrorRecovery), which is now a clean
  >   success. Differential fuzzing against the ANTLR3 binary was used to find divergences
  >   beyond the test suite.
  > - *Friendly errors (follow-up):* the byte-identical gate was then **relaxed for syntax
  >   error text**. The compatibility layer above was removed in favor of idiomatic ANTLR4
  >   error handling: an error listener (`ErrorReporter`) that words each syntax error as
  >   `<file> line <n>, column <c>: Expected X, but found Y` (with hints for unclosed brackets,
  >   misspelled keywords and unclosed quotes), and a small strategy
  >   (`DeclarationErrorStrategy`) that skips the rest of a broken declaration. Accepted and
  >   rejected programs, their output, the semantic error messages and the "Parsing errors in"
  >   line are unchanged. The `ErrorRecovery` test category is gone; the E2E tests pin the new
  >   messages.
- [x] **3.4 Preserve error reporting + `import` resolution** (`std.*` from embedded resources,
  recursive file imports) and the parse-begin/parse-end logging hooks in `PhonixParserExt.cs`.
  > **Done** with 3.3. The ANTLR3 parser-trace mode (`PhonixDebug`) was dropped.

## 4. Documentation tooling: off texinfo  *(decided: Markdown + mdBook)*

The manual (`doc/phonix.texinfo`, ~1950 lines / 47 sections) must keep producing multiple
readable formats; texinfo is just unpleasant to author now. Note `doc/` already contains
`docbook.xml` and `manpage.xml`, hinting a DocBook pipeline was once considered.

- [x] **4.1 Pick a replacement.** Author everything in Markdown/AsciiDoc from one source.
  Primary recommendation: **Asciidoctor** — purpose-built for technical manuals, pleasant to
  write, single source → HTML + PDF (`asciidoctor-pdf`) + **man page** + DocBook + EPUB (man
  output is something texinfo can't even do, and fits a CLI tool). Alternatives: **Pandoc**
  (pure Markdown → anything, maximum simplicity, least structure) or **Sphinx/MyST** (Python;
  heavier, strong cross-referencing — likely overkill here).
  > **Decided: Markdown, built with mdBook** (Jesse strongly prefers Markdown to AsciiDoc).
  mdBook is a single binary with no runtime: multi-page site with sidebar nav, search, and a
  single-page print view. Pandoc stays available for formats mdBook can't produce (PDF, man).
- [~] **4.2 Convert `phonix.texinfo`** (its "Installation"/running section still describes
  Mono and the `.deb`; rewrite it for the single-binary download while converting) to the chosen format (Pandoc can do the first-pass
  texinfo→target conversion to bootstrap). Verify PDF + HTML output and wire into the build.
  > **Converted verbatim:** texinfo → DocBook (`texi2any`) → GFM (Pandoc), split into one
  file per chapter under `doc/src/`. A word-level diff against `texi2any --plaintext` of the
  original shows no content changes (only section numbers and the generated TOC differ). The
  stdlib listings, Romanian example and license are `{{#include}}`d from the real files.
  `make doc` builds the site; CI builds it and uploads it as the `phonix-manual` artifact.
  `phonix.texinfo`, the stale generated `docbook.xml` and the unfinished Debian `manpage.xml`
  template are removed; the `.info` output is dropped.
  The content fixes (#8, the Mono/`.deb` install section) and a proofreading pass followed.
  **Still to do:** **PDF** output
  (Pandoc needs a PDF engine, e.g. Typst or LaTeX; meanwhile the site's print page prints
  to PDF); a real **man page** for the CLI (never existed); publishing the site to GitHub
  Pages.
- [ ] **4.3 Clarify doc scope vs. the wiki (see §5).** Narrative/how-to/install docs belong in
  the GitHub wiki; the formal *language reference* is the artifact that still needs
  offline/PDF formats. Scope the manual down to the reference once the wiki absorbs the rest.

## 5. Wiki: finish the move to GitHub project wiki

The `wiki/` git submodule (pointing at an external repo) is an abandoned/incomplete migration
and is currently empty locally.

- [x] **5.1 Stand up the GitHub project wiki** and move installation + usage + narrative docs
  there (the README already links to `/wikis/*-installation` pages that need real homes).
  > **Done as a direct copy of the manual** (`doc/src/`): one wiki page per chapter, with
  chapter links rewritten as page links, a `_Sidebar.md` in `SUMMARY.md` order, and the
  `{{#include}}`d files (stdlib listings, Romanian example, license) expanded inline, since
  the wiki can't include files. Nothing new was added. The old GitLab wiki
  (`gitlab.com:jaspax/phonix.wiki.git`) only held installation notes, made obsolete by the
  single-binary releases, so nothing was migrated from it.
  **`doc/src/` is the source of truth:** `doc/mkwiki.py` generates the wiki, and the CI
  `wiki` job republishes it on every push to `master` (after the tests and the docs build
  pass), so the wiki and the mdBook site can't drift.
- [x] **5.2 Remove the stale submodule** (`.gitmodules` + `wiki/`) once content is migrated.
- [x] **5.3 Reconcile README links** to point at the GitHub wiki.
  > The old `/wikis/*-installation` links were already gone; the README now links to the wiki
  for the full manual.

## 6. CI / GitHub integration

- [x] **6.1 GitHub Actions** for `dotnet build` + `dotnet test` on push/PR (matrix across OSes
  to prove cross-platform). Add doc build + `dotnet publish` artifact jobs.
  > **Done.** `.github/workflows/ci.yml` runs on Ubuntu, Windows and macOS: build, unit tests,
  E2E tests, then publish plus E2E against the published binary, and uploads the binary as an
  artifact. A `docs` job builds the manual with mdBook and uploads it as `phonix-manual`.
- [x] **6.2 Release automation** — tag → build self-contained binaries + manual (PDF/HTML) →
  attach to a GitHub Release. `CONTRIBUTING.md` currently describes an interim manual process
  (tag, then attach the CI artifacts). Asset names are already fixed by the README:
  `phonix-linux-x64`, `phonix-win-x64.exe`, `phonix-osx-arm64`. Note that
  `actions/upload-artifact` drops the Unix executable bit, so the release job should restore
  it or ship `.tar.gz` archives for Linux and macOS.
  > **Done.** Pushing a tag `v<version>` runs `.github/workflows/release.yml`. It checks the
  tag against `Resx/version` and `CHANGELOG.md`, runs the whole of `ci.yml` (now also a
  reusable workflow) on the tagged commit, then creates the GitHub Release with the
  changelog section as notes (`.github/release-notes.sh`) and the tested binaries
  attached under the README's names. Raw binaries rather than archives: a browser download
  never keeps the executable bit, so the README's `chmod +x` step is needed either way. The
  manual isn't attached; it lives on the wiki. First used for 0.9.
- [ ] **6.3 File these numbered items as GitHub issues.** (`CONTRIBUTING.md` has already been
  rewritten for the dotnet build.)

## 7. Behavioral safety net + test coverage  *(§7.1–7.3 are a precondition for §3)*

The existing suite is a strong foundation: a ~1,270-line fluent `PhonixWrapper` harness in
`TestE2E/` already drives the binary and asserts output and error messages (`Parser.cs`,
`Errors.cs`, `Syllable.cs`), plus golden-file comparison of complete programs (`Examples.cs`,
`examples/romanian.*`). The parser migration (§3) leans entirely on this; the work below
hardens it into a **behavioral-equivalence gate** *before* the parser is touched.

- [ ] **7.1 Capture a baseline snapshot from the pre-parser-migration build.** The right
  baseline point is the build **after §1/§2 but before §3** — i.e. the `dotnet` build still using
  the existing ANTLR3-generated parser. Run every E2E program and example through it and freeze
  stdout **and** stderr as golden files, checked into the repo. (This avoids needing to resurrect
  the dead Mono build, while still capturing the exact behavior the parser swap must preserve.)
  Include the exact `std.*` resources and version in the snapshot's provenance. If any
  behavioral drift is suspected from the Mono→.NET move itself, spot-check a few goldens against
  a one-time legacy run.
- [x] **7.2 Enrich the E2E corpus before migration.** Add `.phonix` programs that exercise
  language features the current corpus under-covers, each with frozen input→output fixtures.
  Target full coverage of the surface the parser must preserve: every feature type
  (unary/binary/scalar/node), feature-value groups, symbol/diacritic/composite declarations,
  `import` (including nested imports and `std.*`), all rule-segment constructs
  (action/context/step/backstep/deleting/inserting/multi), rule ordering/persistence,
  syllable declarations, and representative error cases with exact messages. These lock the
  contract so no unintentional behavior change can slip through §3.
  > **Done.** The E2E suite grew from 83 to 203 tests, organized by manual section in
  `Features.cs`, `Symbols.cs`, `Syntax.cs`, `Rules.cs`, `Imports.cs`, `Syllable.cs` and
  `CommandLine.cs`. The work was a gap analysis of `Phonix.g` and every section of the
  manual; each gap was probed against the current binary, and the tests record *current*
  behavior. Most new tests use `PhonixRun`, which asserts a run's exact stdout, stderr and
  exit code. Coverage now includes:
  - every feature type and parameter, plus each parameter error
  - every rule example in the manual, and all rule and syllable parameters
  - bare and quoted strings, comments
  - longest-match and multi-segment symbols, diacritics, symbol macros
  - nested and relative imports, the IPA resources
  - every CLI option and exit code
  - exact `-d`/`-v` traces, which print each rule's parsed structure
  
  Five tests were tagged `[Category("ErrorRecovery")]`, pinning ANTLR3 error-recovery
  artifacts (duplicated or misattributed "Unexpected" errors, errors silently dropped after a
  feature-type error, raw lexer messages) as allowed exceptions to the byte-identical gate.
  After the ANTLR4 port the gate was relaxed for all syntax error text (see §3.3), so the
  category was removed and these tests now pin the new, clearer messages.
  Not covered: a fractional `applicationRate` is random, so only its acceptance is tested.
  Also not covered: the bugs below, which crash or are recorded as current behavior.

  **Bugs found**, filed as GitHub issues and since fixed: crashes #4 (`filter=<symbol>`) and
  #5 (`import sub/file`), wrong results #6 (`// $ _`) and #7 (`-w` with `-q`), and the
  manual errors in #8 (fixed with the proofreading pass after the §4 conversion). Still
  open: precomposed Unicode input, a *possible* feature (#9), and an unclosed quote that
  doesn't fail the run (#17, low priority). Also noted: inconsistent message wording ("is
  not a BinaryFeature feature" / "ScalarFeature" vs "is not a unary or node feature";
  "Invalid value for nucleusPreference: <empty").
- [ ] **7.3 Make the gate executable in CI.** A job that runs the full E2E suite against the
  baseline snapshot and fails on *any* diff, wired to block the §3 PRs. Run it against both the
  old and the new parser during the transition so equivalence is proven continuously, not once.
- [ ] **7.4 Measure unit coverage** (once `dotnet test` is in place) and fill gaps — the rule
  engine and segment-transformation types are the highest-value targets. (Non-blocking; a
  general-quality follow-on, distinct from the behavioral gate above.)

---

## Suggested sequencing

1. **§1 + §2** first — get a reproducible `dotnet build`/`dotnet test` on .NET 8 with the
   existing ANTLR3-generated parser still in place (vendor the ANTLR3 runtime via NuGet short-
   term if needed). This is the foundation and de-risks everything else. §2.2 (re-homing E2E off
   dpkg/sudo) is required before the snapshot can run.
2. **§6.1 CI** as soon as the build is green, so the rest of the work is guarded.
3. **§7.1–7.3 behavioral gate — the hard precondition for §3.** Capture the baseline snapshot
   from this build, enrich the E2E corpus, and wire the zero-diff gate into CI. **Do not start
   §3 until this is green.**
4. **§3 parser** migration (the largest single chunk — spike the framework choice first), run
   continuously against the §7 gate until byte-identical equivalence is proven.
5. **§4 docs** and **§5 wiki** in parallel with the above; they're independent.
6. **§1.4 packaging**, **§6.2 release automation**, and **§7.4 unit coverage** as the finishing
   pass.

## Open decisions for Jesse

- **Parser framework — Axis A (§3.1):** ANTLR4 (keep a formal grammar + Java build dep) vs.
  **Pidgin** (recommended — pure C#, drops Java/codegen, best fit for the editing/tooling pain).
  Spike both before committing.
- **Parse-time model — Axis B (§3.2), decided separately:** keep inline actions (minimal) vs.
  **AST + visitor** (surfaces parser logic as analyzable C#, the fix for the actual pain point).
  On the table but not required; can be incremental.
- ~~**Doc tooling (§4.1)**~~ — Markdown + mdBook; see §4.
- ~~**Target framework (§1.1)**~~ — went with **.NET 10 LTS** (8 is out of support as of Nov 2026).
- ~~**Packaging (§1.4)**~~ — decided; see §1.4.
