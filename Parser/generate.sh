#!/bin/sh
# Regenerate PhonixLexer.cs / PhonixParser.cs from Phonix.g using the vendored
# ANTLR 3.1.3 tool. The generated files are committed, so this is only needed
# after editing the grammar. Requires a Java runtime (`java` on PATH, or JAVA_HOME).
#
# ANTLR 3.1.3 predates Java 8 and always reports a spurious internal error
# ("Can't get property indirectDelegates ... NullPointerException") and exits
# non-zero on modern JVMs. That error concerns composite grammars, which Phonix
# does not use, and the generated code is unaffected; so we ignore the exit
# status and instead check that both output files were written.
#
# Usage: Parser/generate.sh [-debug]   (run from anywhere)

set -e
cd "$(dirname "$0")/.."

JAVA=java
if [ -n "$JAVA_HOME" ]; then JAVA="$JAVA_HOME/bin/java"; fi

OUT=$(mktemp -d)
trap 'rm -rf "$OUT"' EXIT

"$JAVA" -jar lib/antlr-3.1.3.jar "$@" -o "$OUT" Parser/Phonix.g > "$OUT/antlr.log" 2>&1 || true

for f in PhonixLexer.cs PhonixParser.cs; do
    if [ ! -s "$OUT/Parser/$f" ]; then
        cat "$OUT/antlr.log" >&2
        echo "generate.sh: ANTLR did not produce $f" >&2
        exit 1
    fi
    # drop the generation timestamp from the header so regenerating is diff-stable
    sed '1s/^\(\/\/ \$ANTLR 3\.1\.3 .* Parser\/Phonix\.g\) .*$/\1/' "$OUT/Parser/$f" > "Parser/$f"
done
echo "Generated Parser/PhonixLexer.cs and Parser/PhonixParser.cs"
