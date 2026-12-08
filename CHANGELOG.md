# Changelog

## Unreleased

<!-- Written at release time from the git history; PRs don't add entries here. -->

## 0.10.1 (08 Dec 2026)

### Performance

- Release binaries are now compiled ahead of time (Native AOT) instead of being JIT-compiled
  at startup. A short run starts about 25 times faster (e.g. 248 ms to 9 ms for one word with
  the standard features and symbols), and the binary shrinks from about 13 MB to 3 MB.
  Crash reports from release binaries no longer have file and line numbers (#36)
- The standard library (`std.*`) is precompiled into the binary instead of parsed at each
  import, which roughly halves a short run again (#37)

### Language

- An excluded context (`//`) is now found wherever it ends at the rule's action. Phonix
  aligned it with the rule as if every element were one segment wide, so an excluded
  context, or a main left context, with an optional or repeated element (`(x)`, `(x)*`,
  `(x)+`) was tested at the wrong position, and the rule applied where it was excluded
  (#39, #40, #41)
- A rule no longer starts a match at a segment it has itself inserted. An insertion whose
  context matches its own result, such as `* => a / a _ b`, used to apply again at each new
  segment and never finish; now it applies at most once at each segment of the word as it
  was before the rule. An inserted segment can still be part of the context of a later
  match (#38)

### Standard library

- The open rounded vowels `ɶ` and `ɒ` (`&` and `Q` in `std.symbols`) are now `+ro`; they
  were `-ro`, the value the standard symbols use for labial consonants. Rules that match
  on `ro` may give different results for these two vowels (#45)

## 0.10 (06 Dec 2026)

### Machine-readable output

New options for tools that work with Phonix files, so that they can get what Phonix makes
of a file from Phonix itself instead of parsing the file, the `-d` trace or the error
messages (#28). The formats are described in the manual's
[Machine-Readable Output](https://github.com/jaspax/phonix/wiki/Machine-Readable-Output) chapter, and each
carries a `schemaVersion`.

- `--dump-json` prints the compiled phonology as JSON and exits: every file and its
  imports, the features, symbols and feature value groups in effect, and every rule and
  syllable declaration in order, each with the file and line where it's declared, as
  written and with its matrices resolved
- `--trace-json FILE` writes what happens to each word to FILE as JSON Lines: the word as
  read, every rule application (with the rule's file and line, the whole word before and
  after, and the span that changed), each syllabification, and the word as written out.
  An unreadable word is an `error` event, and every event carries the word's line in the
  lexicon
- `--check` checks a file and its imports and prints its errors and warnings as JSON, each
  with its file, line and (for syntax errors) column, then exits: 0 with no errors, 2 with
  errors. It keeps checking after a missing import or an import with errors, and adds a
  warning for a variable in a rule's action that appears in neither its match nor its
  context, which Phonix otherwise only reports, without a location, each time the rule
  applies

### Language

- An insertion rule's excluded context on the right is now checked at the insertion point;
  it was checked one segment too far to the right (#25)
- Declaring a feature again with a different type is now an error: symbols and rules
  declared in between kept the old feature, which nothing could name any more. (It was a
  warning, after which the new declaration replaced the old.) Declaring it again with the
  same type still keeps the first declaration
- `applicationRate=NaN` (or `Infinity`) is now an error, as any other value that isn't a
  number from 0 to 1 is

### Running Phonix

- A word in the lexicon that can't be read now gives a blank output line, as well as the
  error, so that each output line still matches its input line. It used to be left out,
  shifting every later line (#24)
- Writing out a segment that no symbol matches, with several diacritics declared, no
  longer takes time exponential in the number of diacritics (#26)
- `-o` can no longer name the Phonix file or the `-i` file, which it would have emptied
- After a crash, writing `PhonixCrashReport.txt` no longer empties the `-o` file

### Documentation

- The manual describes the lexicon format and the `-d` trace, with examples (#23)

## 0.9 (05 Dec 2026)

### Installing and running

- Phonix is now a single self-contained executable for Linux (x64), Windows (x64) and
  macOS (Apple Silicon), downloaded from the GitHub Releases page. There is no runtime to
  install: Mono and the .NET Framework are no longer needed or supported
- The Debian package is discontinued
- `-w` (`--warn-fatal`) now works together with `-q` (`--quiet`): Phonix stops at the first
  warning, prints only that warning, and exits with status 4 (#7)
- `phonix -h` lists the long options correctly (`--in`/`--out`, not `--input`/`--output`)
  and points to the project page for documentation
- On a crash, Phonix prints the error and writes `PhonixCrashReport.txt`, instead of
  prompting to open a long-dead bug-report page

### Language

- A rule's `filter` parameter may be a symbol, as documented, instead of crashing (#4)
- `import sub/file.phonix` finds the file relative to the importing file, instead of
  crashing when `sub/` isn't in the working directory (#5)
- Excluded contexts (`//`) work when either context contains a word boundary `$`: e.g.
  `// $ _` now excludes word-initial segments instead of never matching (#6)
- A comment on the last line of a file no longer needs a trailing newline

### Error messages

- The parser was rebuilt on ANTLR4, with new syntax error messages that give the line and
  column of the problem, say what was expected in plain words, and report each mistake
  once. Hints cover common slips: an unclosed bracket or quote, a misspelled keyword, or a
  keyword used as a name. Which programs are accepted is unchanged

### Documentation

- The manual moved from texinfo to Markdown and is published on the
  [project wiki](https://github.com/jaspax/phonix/wiki)
- Fixed examples and statements in the manual that didn't match Phonix's behavior (#8),
  and proofread the whole manual

## 0.8.2 (29 Dec 2015)

- Fixed the build process to handle setup on a clean machine
- Updated multiple toolsets to current versions

## 0.8.1 (08 Aug 2012)

- Fixed some bugs in feature value groups
- Better messages for scalar ranges

## 0.8.0 (21 Apr 2011)

- First debian package
- Additional documentation formats
