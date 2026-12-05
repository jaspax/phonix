#!/bin/sh
# Print the CHANGELOG.md section for a version (without its heading, or the blank lines
# around it), for use as GitHub Release notes. Fails if there is no such section.
# usage: .github/release-notes.sh <version>
set -eu
version="$1"
changelog="$(dirname "$0")/../CHANGELOG.md"
exec awk -v v="$version" '
  /^## / { if (found) exit; if ($2 == v) found = 1; next }
  found && /^$/ { blanks++; next }
  found { if (printed) for (; blanks > 0; blanks--) print ""; blanks = 0; printed = 1; print }
  END { if (!found) { print "No section for " v " in CHANGELOG.md" > "/dev/stderr"; exit 1 } }
' "$changelog"
