# Changelog

## Unreleased

<!-- Written at release time from the git history; PRs don't add entries here. -->

- Rebuilt on .NET 10; Mono is no longer needed or supported
- Releases are now single self-contained executables for Linux x64, Windows x64 and
  macOS arm64, with no runtime to install; the Debian package is discontinued
- On a crash, phonix prints the error and writes `PhonixCrashReport.txt` instead of
  prompting to open a (long-dead) bug-report page
- The parser was rebuilt on ANTLR4. A comment on the last line of a file no longer
  needs a trailing newline
- Fixed excluded contexts (`//`) when either context contains a word boundary `$`: e.g.
  `// $ _` now excludes word-initial segments instead of never matching (#6)
- `-w` now works together with `-q`: phonix stops at the first warning, prints only that warning and exits with status 4

## 0.8.2 (29 Dec 2015)

- Fixed the build process to handle setup on a clean machine
- Updated multiple toolsets to current versions

## 0.8.1 (08 Aug 2012)

- Fixed some bugs in feature value groups
- Better messages for scalar ranges

## 0.8.0 (21 Apr 2011)

- First debian package
- Additional documentation formats
