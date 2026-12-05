# Machine-Readable Output

Tools that work with Phonix files, such as programs that generate, score or compare
phonologies, can get what Phonix makes of a file from Phonix itself, as JSON, instead of
parsing the file themselves.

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
declared again with the same type keeps its first declaration; with another type, it's
replaced (see [Features](language/features.md)).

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
