# Symbols

A symbol in Phonix is a string of text that corresponds to a given feature matrix.

Symbols in Phonix are used for three things:

1.  To define the phonetic symbols represented by the strings in your lexicon files.

2.  To provide a convenient shortcut for writing rules that refer to specific phonemes.

3.  To define the strings used to represent feature matrices in output.

## Basic symbols

A basic symbol declaration looks like this:

```text
symbol symbol-string feature-matrix
```

For example, this is the declaration of the symbol ‘`s`’ in the standard symbol set:

```text
symbol s [+cons -son +cont +str -vc +ant -dist]
```

Having this symbol declaration does three things:

1.  Allows you to use the string `s` in your input to Phonix.

2.  Allows you to use `s` as a shorthand for `[+cons -son +cont +str -vc +ant -dist]` in
    your rules.

3.  Causes the feature matrix `[+cons -son +cont +str -vc +ant -dist]` to be translated to
    `s` in Phonix output.

Every character you use in your [lexicon file](../usage.md#the-lexicon) must be defined
as a symbol. If a word contains a character that isn’t, Phonix prints an error message
naming the characters it couldn’t match, writes a blank line in place of that word, and
goes on to the next one. If your rules result in an
output feature matrix for which there is no symbol, Phonix prints a warning and writes the
feature matrix itself in place of a symbol. For example, with the standard features and
symbols, a rule that nasalizes /a/ turns `ta` into:

```text
t[-bk -cons -fr -hi +lo +nas +son +str +syll]
```

with the warning `Unable to match any symbol to [-bk -cons -fr -hi +lo +nas +son +str +syll]`.

Any Unicode character that doesn’t have a special meaning in Phonix can be used as a
symbol. So if you want to define ☃ (Unicode snowman) as a symbol in your phonology, you’re
welcome to do so.

Symbols can have any number of characters in them. Phonix always maps input strings to the
longest matching symbol, however. For example, say you define the following symbols:

```text
symbol s  [...]
symbol k  [...]
symbol sk [...]
```

If your input or rules contain the characters ‘`sk`’, these will be mapped to the symbol
/sk/, and not to the sequence /s/ followed by /k/.

For many examples of symbol definitions, see [`std.symbols`](imports.md#stdsymbols).

## Diacritic Symbols

Phonix allows you to define certain symbols as diacritics, which are modifiers applied to
other symbols. Diacritics are defined like this:

```text
symbol diacritic-string (diacritic) feature-matrix
```

For example, the following is the declaration of the nasality diacritic in the standard
diacritic set:

```text
symbol ~ (diacritic) [+nas]
```

Diacritics differ from basic symbols in several ways:

1.  A diacritic is not a segment of its own, but rather adds its features to the symbol
    that it modifies. Take the symbol /s/ defined above, together with the nasality
    diacritic /~/. The combination of these symbols /s~/ results in a single feature
    matrix with the features `[+cons -son +cont +str -vc +ant -dist +nas]`. These are the
    feature values for /s/, with the `+nas` value of /~/ added to them.

2.  Diacritics must follow a base symbol in your input. If /s/ is a base symbol and /~/ is
    a diacritic, then `s` is a valid input string, as is `s~`. However, `~` and `~s` are
    not valid input strings. Phonix prints an error and writes a blank line in place of
    any word containing such a string.

3.  When representing the output of your rules with symbols, Phonix will first look for a
    base symbol that matches the output feature matrix. It then adds diacritics as
    necessary. Phonix uses as few diacritics as possible to represent your output; if
    several spellings use equally few, it chooses the base symbol, and then the
    diacritics, declared first.

For many examples of diacritic definitions, see
[`std.symbols.diacritics`](imports.md#stdsymbolsdiacritics).

## Symbol Macros

When applying phonological rules, Phonix matches symbols *strictly*. If you use a symbol
in the match portion of a rule (see [Parts of a rule](rules.md#parts-of-a-rule)), an input segment
must have exactly the same feature values as the symbol, and likewise if you use a symbol
in the action portion of a rule, the output will have exactly the feature values of the
symbol you assign it to.

However, sometimes one wants to match a symbol less strictly, allowing a symbol to match
input segments that consist of the same base symbol but have some diacritics. For this
case, you can use a symbol macro. A symbol macro may occur anywhere inside a feature
matrix, and is formed by putting a symbol inside parentheses `()`: `[(symbol)]`.

Consider the following example, which declares the features it uses (the standard
feature set has no `stress` feature):

```text
feature cons
feature son
feature syll
feature hi
feature lo
feature fr
feature bk
feature stress

symbol a    [-cons +son +syll -hi +lo -fr +bk]
symbol e    [-cons +son +syll -hi -lo +fr -bk]

# The quote character must itself be quoted: a bare string can't begin with '
symbol "'" (diacritic) [+stress]

rule match-strictly
    a => e

rule match-with-macros
    [(a)] => [(e)]
```

Here, the rule `match-strictly` will only match the input `a`. It will *not* match `a'`,
where `a` carries the stress diacritic. Likewise, if the input segment matches the `a`,
then it will be replaced with exactly `e`, preserving none of the original values from the
input segment.

The rule `match-with-macros`, on the other hand, will match any input segment that has the
features that are specified for `a`, i.e. `[-cons +son +syll -hi +lo -fr +bk]`. Since
`[+stress]` is not specified for `a`, both `a` and `a'` can match this rule. In the same
way, only the features specified by the symbol `e` will be replaced by this rule action,
leaving the value for `stress` unchanged.

You can freely combine symbol macros with regular feature values in a feature matrix:

```text
rule match-with-stress
    [(a) +stress] => [(e)]
```

Symbol macros are expanded when your Phonix file is parsed. If you run your file in
verbose mode (`-v`), Phonix will show you what your rules look like after macros have been
expanded (see [Debugging your rules](../usage.md#debugging-your-rules)).
