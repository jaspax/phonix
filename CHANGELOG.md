# Changelog

## Unreleased

<!-- Written at release time from the git history; PRs don't add entries here. -->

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
