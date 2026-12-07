# Machine-Readable Output

Tools that work with Phonix files, such as programs that generate, score or compare
phonologies, can get what Phonix makes of a file, what its rules do to each word, and what's
wrong with it, from Phonix itself, as JSON, instead of parsing the file, the `-d` trace or
the error messages themselves.

## The compiled phonology: `--dump-json`

```text
phonix phonix-file --dump-json [-o output.json]
```

parses the *phonix-file* and its imports and prints the result as a single JSON object,
then exits without reading a lexicon. If the file has errors, they're printed as usual and
there's no JSON (exit status 2). Warnings are still printed to the standard error stream.

The JSON is UTF-8. Symbols are written as themselves, not as `\u` escapes.

For example, for this file:

```text
import std.features
import std.symbols
feature [V] [-cons +syll]
rule lower (direction=right-to-left) [[V] +hi] => [-hi] / _ (t)* $
```

the output is, shortened:

```json
{
  "schemaVersion": 1,
  "phonixVersion": "0.9",
  "files": [
    {"path": "lower.phonix", "imports": ["std.features", "std.symbols"]},
    {"path": "std.features", "imports": []},
    {"path": "std.symbols", "imports": []}
  ],
  "features": [
    {"name": "cons", "type": "binary", "file": "std.features", "line": 2},
    {"name": "Class", "type": "node", "children": ["cons", "son", "syll"], "file": "std.features", "line": 5}
  ],
  "symbols": [
    {"symbol": "p", "diacritic": false,
     "features": {"cons": "+", "son": "-", "vc": "-", "cont": "-", "ro": "-"},
     "file": "std.symbols", "line": 7}
  ],
  "featureValueGroups": [
    {"name": "V", "file": "lower.phonix", "line": 3, "written": "[-cons +syll]",
     "elements": [{"feature": "cons", "value": "-"}, {"feature": "syll", "value": "+"}]}
  ],
  "rules": [
    {
      "index": 0, "kind": "rule", "name": "lower", "file": "lower.phonix", "line": 4,
      "written": "rule lower (direction=right-to-left) [[V] +hi] => [-hi] / _ (t)* $",
      "params": {"direction": "right-to-left", "persist": false, "applicationRate": 1, "filter": null},
      "match": [{"type": "matrix", "written": "[[V] +hi]", "elements": [
        {"feature": "cons", "value": "-", "group": "V"},
        {"feature": "syll", "value": "+", "group": "V"},
        {"feature": "hi", "value": "+"}]}],
      "action": [{"type": "matrix", "written": "[-hi]", "elements": [{"feature": "hi", "value": "-"}]}],
      "context": {"leftBoundary": false, "left": [],
                  "right": [{"type": "group", "repeat": "*", "terms": [
                    {"type": "symbol", "written": "t", "features": {
                      "cons": "+", "son": "-", "vc": "-", "cont": "-", "ant": "+", "dist": "-"}}]}],
                  "rightBoundary": true},
      "excluded": null
    }
  ]
}
```

### The top level

- `schemaVersion`: the version of this format, now 1. It changes when the format changes
  in a way that could break a tool reading it; new fields can be added without changing it.
- `phonixVersion`: the version of Phonix that wrote it.
- `files`: every file parsed, in the order Phonix began parsing them, each with the files
  it imports, in order. A path is as Phonix found the file: the file named on the command
  line as given, an imported file by its path, and a standard library file by its name
  (`std.features`).
- `features`, `symbols`, `featureValueGroups`, `rules`: below.

Wherever there's a `file` and `line`, they're where the declaration is: the file's path as
in `files`, and the line on which the declaration begins.

### Features

The features in effect, in the order they were declared: `name`, `type` (`binary`,
`unary`, `scalar` or `node`), and for a scalar feature its `min` and `max` (`max` is
`null` if there's none), and for a node feature its `children`, by name. A feature
declared again keeps its first declaration (see [Features](language/features.md)).

### Symbols

The symbols in effect, base symbols first and then diacritics, each in the order they
were declared: `symbol`, `diacritic` (`true` or `false`), and `features`, an object of
feature names to values. A symbol declared again is listed once, as last declared.

### Feature values

A feature's value is, in `features` objects and in elements (below):

| value | means |
|---|---|
| `"+"`, `"-"` | the value of a binary feature |
| `"present"` | a unary feature; in a rule, also a node feature, which matches a segment with any of the node's features |
| a number | the value of a scalar feature |
| `null` | no value (`*feature` in a rule) |
| `"$"` | a variable (`$feature`) |

### Feature value groups

Every feature value group (`feature [name] [...]`; see [Feature
Matrices](language/feature-matrices.md)), in the order declared, with its `name`, the
matrix as `written`, and its `elements`. A group can only be used in the file that
declares it, so two files can each have a group of the same name.

### Rules

Every rule, in the order declared, imports included where they're imported. This is the
order in which ordinary rules are applied; a rule with `"persist": true` is applied
throughout instead (see [Rules](language/rules.md)). A rule's `index` is its position in
this list. Two rules can have the same name; `index` and `file` and `line` tell them apart.

A rule has `"kind": "rule"`, its `name`, the whole declaration as `written`, and:

- `params`: `direction` (`left-to-right` or `right-to-left`), `persist`, `applicationRate`
  (from 0 to 1), and `filter`: `null`, or the filter's matrix or symbol as `written` with
  its `elements`.
- `match` and `action`: the terms before and after `=>`.
- `context` and `excluded`: the context after `/` and the excluded context after `//`, or
  `null` if there's none. Each has `left` and `right`, the terms before and after `_`, and
  `leftBoundary` and `rightBoundary`, whether it has a word boundary `$` at that end.

A syllable declaration is a rule with `"kind": "syllable"` and the name `syllabify`. Its
`params` are `onsetRequired`, `codaRequired`, `nucleusPreference` (`neutral`, `left` or
`right`) and `persist`. Its `onsets`, `nuclei` and `codas` are lists of the alternatives
declared, each a list of terms. A syllable without `onsetRequired` can also have no
onset, and one without `codaRequired` no coda, though the lists don't show it.

### Terms

Each term of a rule or syllable is an object with a `type`:

- `matrix`: a feature matrix, as `written` and with its `elements`.
- `symbol`: a symbol (with any diacritics), as `written` and with its `features`. A string
  of several symbols, such as `str`, is a term for each symbol.
- `null`: `*`, which inserts a segment (in `match`) or deletes one (in `action`).
- `group`: terms in parentheses, with how they `repeat`: `"?"` for `(...)` (optional),
  `"*"` for `(...)*` and `"+"` for `(...)+`, and the `terms`.

### Elements

The elements of a matrix are its values, in order. Each is an object with the `feature`
and its `value`, or, for a scalar comparison or arithmetic, its `op` and `value`:

| written | element |
|---|---|
| `+hi` | `{"feature": "hi", "value": "+"}` |
| `*hi` | `{"feature": "hi", "value": null}` |
| `$hi` | `{"feature": "hi", "value": "$"}` |
| `tone=2` | `{"feature": "tone", "value": 2}` |
| `tone<2` (and `<=`, `>`, `>=`, `<>`) | `{"feature": "tone", "op": "<", "value": 2}` |
| `tone=+1`, `tone=-1` | `{"feature": "tone", "op": "+", "value": 1}`, `{"feature": "tone", "op": "-", "value": 1}` |
| `<coda>`, `<*coda>` | `{"tier": "coda", "value": "present"}`, `{"tier": "coda", "value": null}` |

A feature value group or a symbol in a matrix (`[V]`, `(a)`) is replaced by its values,
each marked with the `group` or `symbol` it came from, e.g. `{"feature": "cons", "value":
"-", "group": "V"}`.

## The rule-application trace: `--trace-json`

```text
phonix phonix-file -i lexicon --trace-json trace.jsonl
```

runs Phonix as usual, and also writes what happens to each word to the file named, as
[JSON Lines](https://jsonlines.org/): one JSON object per line, each an *event*. The
output is the same as without `--trace-json`. If the *phonix-file* has errors, the trace
file is left empty. The trace file can't be the *phonix-file*, the lexicon or the `-o`
file.

For example, with this file:

```text
feature cons
feature vc
symbol a [-cons]
symbol t [+cons -vc]
symbol d [+cons +vc]
rule voice t => d / a _ a
```

and the lexicon

```text
ata
ax
```

the trace is (each event is one line in the file):

```json
{"event":"begin","schemaVersion":1,"phonixVersion":"0.9"}
{"word":0,"event":"input","text":"ata","segments":[{"symbol":"a","features":{"cons":"-"}},{"symbol":"t","features":{"cons":"+","vc":"-"}},{"symbol":"a","features":{"cons":"-"}}]}
{"word":0,"event":"applied","rule":"voice","ruleIndex":0,"file":"voice.phonix","line":6,
 "changed":{"start":1,"beforeEnd":2,"afterEnd":2},
 "before":[{"symbol":"a","features":{"cons":"-"}},{"symbol":"t","features":{"cons":"+","vc":"-"}},{"symbol":"a","features":{"cons":"-"}}],
 "after":[{"symbol":"a","features":{"cons":"-"}},{"symbol":"d","features":{"cons":"+","vc":"+"}},{"symbol":"a","features":{"cons":"-"}}]}
{"word":0,"event":"output","text":"ada","segments":[{"symbol":"a","features":{"cons":"-"}},{"symbol":"d","features":{"cons":"+","vc":"+"}},{"symbol":"a","features":{"cons":"-"}}]}
{"word":1,"event":"error","text":"ax","message":"Couldn't find symbol to match 'x'"}
```

### Events

The first line is a `begin` event, with the `schemaVersion` of this format (now 1; it
changes as for `--dump-json`) and the `phonixVersion`. Every other event has the `word` it
belongs to, the word's line in the lexicon counting from 0, and an `event`:

- `input`: the word as read: its `text` and its `segments`.
- `error`: the word couldn't be read: its `text` and the error `message`. There are no
  other events for that word, and its output line is blank.
- `applied`: a rule applied to the word. There's one for every place the rule applied,
  including those of persistent rules, in the order they happened. It has the `rule`'s
  name; its `ruleIndex`, its index in the `rules` of `--dump-json`; the `file` and `line`
  where it's declared; the whole word `before` and `after`, as `segments`; and what
  `changed` (below).
- `syllabified`: a syllable declaration divided the word into syllables, or removed the
  syllables it had because it found none (then `syllables` is empty). It has the
  `rule` (`syllabify`), `ruleIndex`, `file` and `line`, as for `applied`, and the
  `syllables`, in order, each with the `onset`, `nucleus` and `coda`, as lists of the
  indexes of their segments in the word as of the last event. A segment in no syllable is
  in none of the lists. Syllabifying changes no segment, so there's no `before` or
  `after`.
- `output`: the word as written out: its `text` and its `segments`.

### Segments

A list of segments is the whole word, each segment an object with its `symbol`, as it
would be written out, and its `features`, as in `--dump-json`. A segment that no symbol
matches has `"symbol": null`; it's written out as its features, and Phonix prints an
error to the standard error stream.

### What changed

`changed` gives the span of the word that a rule application changed: segments `start` up
to (not including) `beforeEnd` of `before` became segments `start` up to `afterEnd` of
`after`; the segments before and after the span are unchanged. The span is as small as it
can be, and when a rule deletes one of two identical segments, it's the one that was
deleted. When an application changed nothing (`a => a`), the span is empty, with all three
the same.

## Errors and warnings: `--check`

```text
phonix phonix-file --check [-o output.json]
```

parses the *phonix-file* and its imports, then prints the errors and warnings found as a
single JSON object, instead of printing them to the standard error stream, and exits
without reading a lexicon. The exit status is 0 if there are no errors (warnings alone
don't count, even with `-w`), 2 if there are, and 3 if the *phonix-file* doesn't exist.

For example, for this file:

```text
import std.features
import std.symbols
symbol a [-cons +son +syll]
rule lenite [+cons -son] => [+cont $vc] / [+syll] _ [+syll]
rule lenite [+cons] => [+nasal]
```

the output is:

```json
{
  "schemaVersion": 1,
  "phonixVersion": "0.9",
  "ok": false,
  "diagnostics": [
    {
      "severity": "warning",
      "file": "lenite.phonix",
      "line": 3,
      "message": "Symbol a changed from [-bk -cons -fr -hi +lo +son +str +syll] to [-cons +son +syll]"
    },
    {
      "severity": "warning",
      "file": "lenite.phonix",
      "line": 4,
      "message": "In rule 'lenite': variable $vc appears in the action but not in the match or context, so it has no value"
    },
    {
      "severity": "error",
      "file": "lenite.phonix",
      "line": 5,
      "message": "Feature 'nasal' not found"
    }
  ]
}
```

- `schemaVersion` and `phonixVersion` are as for `--dump-json`.
- `ok`: `true` if there are no errors.
- `diagnostics`: each error and warning, in the order found, which is the order of the
  files and lines, with imported files where they're imported. Each has its `severity`
  (`error` or `warning`), the `file` (named as in `--dump-json`), the `line`, for a syntax
  error the `column`, counting from 1, and the `message`. An error about the
  *phonix-file* itself, such as that it doesn't exist, has no `line`.

The errors are those Phonix prints when it runs the file. They're each reported once, and
the rest of the file is still checked; this includes the files that import a file with
errors, or one that doesn't exist, which is an error at the `import`. The warnings are
those Phonix prints as it parses a file: a symbol or rule redefined, and two identical
symbols. A warning is at the line where the declaration it's about begins.

`--check` also warns about a variable (`$feature`) in a rule's action that appears in
neither its match nor its context. A variable takes its value from the segment it matches,
so such a variable has none, and when the rule runs, Phonix warns and leaves that part of
the rule out. (A variable in the excluded context doesn't count, since the rule only
applies when that doesn't match.)

It also warns about a feature matrix in a rule that can't match any segment, because no
symbol has the values it asks for: in the rule's match, its context, its excluded context
or its filter. Most often, a value is written as minus for segments that have no value for
that feature at all. A missing value isn't minus: if the vowels are declared without `ro`
except the rounded ones, `[+syll -ro]` matches no vowel, and the warning says so:

```text
In rule 'unround': [+syll -ro] matches no symbol, since no symbol with +syll has -ro
```

Write `[+syll *ro]` to match a vowel with no value for `ro`. A segment can also get a value
no symbol has, from a diacritic or from a rule, so a value that some diacritic or the action
of some rule sets isn't held against a matrix. These warnings are only given when the files
have no errors, since then some symbols or rules may be missing.
