# Quick Start Guide

You are a busy person. You have sound changes to apply and phonologies to crunch and you
do not have time to read a whole manual.

This section is for you.

Writing your first phonology in Phonix is very easy: all that you need to do is open up a
text file and type the following:

```text
import std.features
import std.symbols
```

The first line above automatically adds the standard feature set to your phonology. The
second line adds the standard symbol set. Together, these provide you with a set of
contrastive features and phonetic symbols to allow you to express whatever phonological
processes you desire. You can find out exactly what these imports contain by reading
[`std.features`](language/imports.md#stdfeatures) and [`std.symbols`](language/imports.md#stdsymbols).

But you’ve only started. Your phonology contains rules and processes that convert
underlying forms to surface forms, and the first and most important rule in your phonology
is *I-Nasal*. This rule is expressed in English as: "every front vowel must be /i/ if the
next segment is /n/". (This is, perhaps, not a very realistic rule, but we’re doing this
for the sake of simplicity.) In Phonix, you will write this as such:

```text
rule i-nasal
    [-cons +fr] => i / _ n
```

A well-educated phonologist such as yourself will immediately recognize the notation being
used here. The string `[-cons +fr]` is a feature matrix that specifies non-consonantal
front segments a.k.a. front vowels, and the notation `=> i` may be read as "becomes /i/".
The portion following the `/` is the context, and the context for this rule is `_ n`,
which we read as "when followed by /n/".

If you didn’t understand that, you should read [Rules](language/rules.md), which has a much fuller
explanation. You may also look at the [Romanian](examples.md#romanian) example for other Phonix
rules.

Save your phonology in a file called `my.phonix`. Let’s assume that you already have a
file `lexicon.txt` with a list of underlying forms for your transformations, with one word
on each line. Conveniently, this is exactly the format that Phonix uses (see
[The lexicon](usage.md#the-lexicon)). You can then
apply your rules to your lexicon by typing the following on the command line:

`phonix my.phonix -i lexicon.txt`

This will print the output of your sound changes to the screen, one word on each line.
Should you wish to have Phonix save them to a file, simply provide the filename with `-o`:

`phonix my.phonix -i lexicon.txt -o output.txt`

This barely scratches the surface of what Phonix can do, but it should give you an idea of
how Phonix works and what you can do with it. There are many, many more features in Phonix
which the rest of this manual will describe.
