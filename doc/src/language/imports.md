# Imports

You can include Phonix files from other Phonix files using the `import` command. There are
also several built-in resources that you can use, which are covered in this section.

## Importing files

You may import one Phonix file into another with the following declaration:

```text
import filename
```

The filename given to the import command follows the same rules as other Phonix strings,
which means that you need to quote it if it contains certain characters that have special
meaning for Phonix. For details, See [Strings](strings.md). Examples:

```text
import other-phonology.phonix
import "/home/linguist/latin.phonix"
import "C:\greek.phonix"
```

If the file name that you give after `import` is not an absolute path, Phonix looks for
the file you imported in the following places:

1.  In the current directory.

2.  In the same directory as the Phonix file currently being parsed (if that directory is
    different from the current directory).

3.  In a named resource.

The named resources that Phonix looks for are special "filenames" that represent built-in
feature or symbol sets meant to simplify common linguistic tasks. The following sections
describe these resources.

## `std.features`

The standard feature set contains the commonly used features that you probably learned
about in your introductory Phonology class. You include the standard feature set by
writing `import std.features`. All of the features in the standard set are binary features
given in their abbreviated forms. The features are gathered into a feature tree following
this naming convention: leaf features are written in lower case, node features are written
in initial caps, and the `ROOT` feature is written in all caps. The tree has the following
structure:

```text
+ROOT
    +Place
        +Labial
            -ro
        +Coronal
            -ant
            -dist
        +Dorsal
            -hi
            -lo
            -bk
            -fr
    +Glottal
        -vc
        -sg
        -cg
    +Manner
        -cont
        -nas
        -str
        -lat
        -dr
        +Class
            -cons
            -syll
            -son
```

The `std.features` file itself looks like this:

```text
{{#include ../../../Resx/std.features}}
```

## `std.symbols`

The standard symbol set contains over 100 phonetic symbols that you can use for input and
output. In order to use the standard symbol set, you have to first import the standard
feature set `std.features`, since the standard symbols depend on the features defined in
that set. You include the standard symbols by writing `import std.symbols`. The standard
symbol set uses only 7-bit ASCII characters and is based on the X-SAMPA IPA encoding.

```text
{{#include ../../../Resx/std.symbols}}
```

## `std.symbols.diacritics`

The standard diacritic set includes diacritics intended for use with `std.symbols`. These
diacritics are 7-bit ASCII characters based on the X-SAMPA IPA encoding.

```text
{{#include ../../../Resx/std.symbols.diacritics}}
```

## `std.symbols.ipa`

The IPA symbol set contains the same notional symbols as `std.symbols`, but it uses IPA
Unicode characters instead of ASCII X-SAMPA. To use the IPA symbol set, write
`import std.features` and `import std.symbols.ipa` at the top of your file.

```text
{{#include ../../../Resx/std.symbols.ipa}}
```

## `std.symbols.ipa.diacritics`

This set contains IPA diacritics for use with `std.symbols.ipa`. The diacritics contained
here are the same as those in `std.symbols.diacritics`, but rendered in IPA Unicode.

```text
{{#include ../../../Resx/std.symbols.ipa.diacritics}}
```
