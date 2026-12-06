# Developer Guide

## Build requirements

* The [.NET 10 SDK](https://dotnet.microsoft.com/download)
* Optional: `make`, for the convenience targets below
* Java 11 or later (`JAVA_HOME`, or `java` on the `PATH`): every build runs the ANTLR4 tool
  on `Parser/Phonix.g4` to generate the lexer and parser into `obj/` (its jar is downloaded
  on the first build)
* Optional: [mdBook](https://rust-lang.github.io/mdBook/) (a single binary from its
  [releases page](https://github.com/rust-lang/mdBook/releases)), only to build the manual

Development works on Linux, macOS and Windows.

## Building and testing

The build is plain `dotnet` against `Phonix.slnx`:

    dotnet build
    dotnet test                                     # unit + end-to-end tests
    dotnet run --project Core -- prog.phonix -i words.txt -o out.txt

The `Makefile` wraps the common cases:

`make build`, `make test` - as above (`make unittest` / `make teste2e` run one suite)

`make publish` - build the native (AOT-compiled) release binary for this machine into
`dist/<rid>/` (override with e.g. `make publish RID=win-x64`; supported RIDs are
`linux-x64`, `win-x64` and `osx-arm64`)

`make testpublish` - publish, then run the end-to-end suite against the published binary

`make stdlib` - regenerate `Parser/PrecompiledLibrary.Generated.cs`, the precompiled standard
library, after changing a `Resx/std.*` file (a unit test fails until you do)

`make doc` - build the manual (Markdown in `doc/src/`, one file per chapter, ordered by
`doc/src/SUMMARY.md`) into a website in `doc/book/`; `make docserve` serves it locally and
rebuilds on every change. The standard library listings, the Romanian example and the
license are pulled in with `{{#include}}` from the real files, so they can't go stale

**The manual's source is `doc/src/`.** The [project wiki](https://github.com/jaspax/phonix/wiki)
is generated from it by `doc/mkwiki.py` (one page per chapter, with a sidebar and the
included files expanded), and republished by CI on every push to `master`. Edits made on the
wiki itself are overwritten, so change the Markdown in `doc/src/` instead

CI (`.github/workflows/ci.yml`) runs the build, both test suites, and a publish plus
end-to-end run of the published binary on Linux, Windows and macOS for every push to
`master` and every pull request. The published binaries are attached to each CI run as
artifacts, and so is the built manual (`phonix-manual`). On pushes to `master`, once
everything else passes, CI also republishes the wiki from `doc/src/`.

# Release Checklist

1. Update `Resx/version` to the new version number (e.g. `0.9`)
2. Write the new version's section in `CHANGELOG.md` (`## 0.9 (05 Dec 2026)`) from the
   history since the last release (`git log v$PREVIOUS..master`, plus the merged PRs and
   closed issues). PRs don't add changelog entries themselves, so this is where they're
   written. The section becomes the release notes
3. Ensure that all issues slated for the release are fixed
4. Merge those changes to `master` and make sure CI is green
5. Tag the release, as below

## Release Process

Releases are automated (`.github/workflows/release.yml`). Tag the `master` commit you're
releasing with `v` plus the version in `Resx/version`, and push the tag:

    git tag -a v$VERSION -m "Phonix $VERSION"
    git push origin v$VERSION

The workflow then:

1. checks that the tag matches `Resx/version` and that `CHANGELOG.md` has a section for
   that version, and stops if not;
2. runs the full CI (`ci.yml`) on the tagged commit: build, unit and E2E tests, publish,
   and E2E against the published binary on Linux, Windows and macOS;
3. creates the GitHub Release "Phonix $VERSION" with that changelog section as its notes,
   attaching the binaries CI built and tested under the names the README tells users to
   download: `phonix-linux-x64`, `phonix-win-x64.exe` and `phonix-osx-arm64`.

If a step fails, fix the problem, then delete the tag (`git push origin :v$VERSION`) and
push it again. (`.github/release-notes.sh $VERSION` prints the notes the release will get.)
The manual needs no release step: the wiki is republished from `doc/src/` on every push
to `master`.
