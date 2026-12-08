# Rules

The rule is the most complex and the most variable object in Phonix. A rule describes the
conditions under which one phonological unit is transformed into another.

## Parts of a rule

A complete rule has the following syntax:

```text
rule name (parameters) match => action / context // excluded-context
```

- The name of the rule can be any Phonix string. See [Strings](strings.md).

- The parameters are optional and define characteristics of how the rule is applied. If
  you don’t apply any parameters, you can omit the parentheses.

- The match is a sequence of feature matrices or symbols that matches the segments that
  the transformation works on.

- The action is a sequence of feature matrices or symbols that defines the transformations
  applied to the match.

- The context defines the conditions under which the transformation occurs. These are the
  adjacent segments which aren’t themselves altered, but which are required to trigger the
  rule. If the rule is unconditional and does not depend on the surrounding segments, you
  can omit the context and the excluded context.

- The excluded-context defines conditions under which the rule should not apply. These are
  exceptions to the conditions in the context.

These are described in more detail in the following sections.

## Basic transformations

The simplest transformation is one that has no context or parameters and acts only on a
single phoneme, as in the following example.

```text
rule s-to-z
    s => z
```

The match here is the segment /s/, and the action is to turn all such segments into /z/.
Since /s/ and /z/ differ only by voice, we can also write this rule like this (using the
abbreviation `vc` for voice, as in the standard feature set):

```text
rule s-voicing
    s => [+vc]
```

Here the action is a feature matrix rather than a segment. The effect of this is to take
whichever value for `vc` the input previously had and replace it with `+vc`. You can
also use a feature matrix in the match portion of the rule to match against a class of
segments:

```text
rule continuant-voicing
    [+cont] => [+vc]
```

The matrix `[+cont]` causes this rule to match all segments that have the feature `+cont`,
and applies the feature `+vc` to them.

Most rules do not apply everywhere, however, but have some context. The context in Phonix
consists of, at minimum, the character `_` with any number of feature matrices or symbols
before or after it. The `_` character stands for the segment(s) of the match/action.
Regardless of how many segments are matched or transformed, you must write only one
underscore. For example, let’s modify our previous rule to only apply after a nasal:

```text
rule postnasal-voicing
    [+cont] => [+vc] / [+nas] _
```

In this case, the context `/ [+nas] _` indicates that the segments matched must be
preceded by a segment with the feature `+nas`.

To indicate word boundaries we use `$`. The `$` character can stand for either the
beginning or the end of a word. It can only appear as the first or the last character of
the rule context (or both), but it cannot appear internal to a rule. Suppose that we wish
to further restrict our rule to only apply at the end of a word. In this case, we write
this:

```text
rule final-postnasal-voicing
    [+cont] => [+vc] / [+nas] _ $
```

If we wish to add an exception to this rule, we use the *excluded context*. This is
indicated by a double-slash `//` after the context. If the rule includes an excluded
context, then Phonix will check both that the context matches the input and that the
excluded context does *not* match. For example:

```text
rule postnasal-voicing-with-exception
    [+cont] => [+vc] / [+nas] _ // N _
```

Here we voice continuants after nasals, *except* after /N/ (the velar nasal).

If you wish, you can also indicate the excluded context without the context:

```text
rule voicing-with-exception
    [+cont] => [+vc] // $ _
```

This voices all continuants unless they are the first segment in the word. Note that we
could accomplish the exact same thing with:

```text
rule voicing-with-exception
    [+cont] => [+vc] / [] _
```

Here, we specify that voicing occurs when the continuant is preceded by any segment. (A
feature matrix with no values, indicated by `[]`, acts as a match for any segment.) This
illustrates that an excluded context can usually be indicated by a properly constructed
matching context and vice versa. The excluded context construct is provided only to make
rules clearer and easier to understand.

## Inserting and deleting

Insertion and deletion rules are written with the help of the special character `*`, which
you should think of as "nothing". To write an insertion rule, specify that "nothing"
becomes something:

```text
rule e-epenthesis
    * => e / $ _ s[-cont]
```

This is a familiar rule found in many Romance languages, which adds an epenthetic /e/
following an initial cluster with /s/.

A rule doesn't look for matches that begin at a segment it has inserted, so an insertion
rule can't feed itself forever. For example, `* => a / a _ b` turns `ab` into `aab`, not
`aaab` and so on: after the insertion, the new `a` is followed by `b` too, but the rule
doesn't start a new match there. An inserted segment can still be part of a later match
that begins at an older segment.

The opposite of insertion is deletion, in which something becomes nothing. E.g.:

```text
rule final-cons-deletion
    [-son] => * / _ $
```

Here, the "something" is any non-sonorant (`-son`), which becomes "nothing" when followed
by the word boundary.

Our nothing character is important when writing rules in which multiple segments become
one. For example, to express that /s/+/k/ becomes /S/, you *cannot* write the following:

```text
# DOES NOT WORK - Phonix will not compile this rule
rule sk-coalescence
    sk => S
```

The problem with this is that you must have the same number of segments both before and
after the `=>` symbol. To accomplish what you want, just specify that one of the input
segments is deleted:

```text
rule sk-coalescence
    sk => S *
```

This rule will compile and function as expected. Note the space between `S` and `*`:
written together, `S*` would be read as a single symbol string.

## Rule variables

It is common for linguistic rules to operate when two segments share the same value for
some feature, regardless of what the particular value of that feature is. The linguistic
literature traditionally indicates such values with Greek letters to represent the
variables. Phonix allows you to indicate such rules without the Greek using variable
feature values, which are indicated by `$` preceding a feature name.

Consider the following rule:

```text
rule cluster-spirantization
    [$vc -son] => [+cont +str] / _ [$vc -son]
```

This rule in English reads as "spirantize any non-sonorant when followed by another
non-sonorant of the same voicing". The feature values `-son`, `+cont` and `+str` are
ordinary feature values. (The labial fricatives /f/ and /v/ in the standard symbol set
are strident, so the rule sets `+str` as well as `+cont`.) The feature value `$vc` is
different: it doesn’t stipulate `+vc` or `-vc`, but rather requires that the value for
`vc` be the same in both the match and context segments. This rule will change `apta` into
`afta` since both /p/ and /t/ have the same voicing, and it will change `abda` into `avda`
since /b/ and /d/ have the same voicing.
However, it won’t change `abta` at all, because the segments in that word are of different
voicing.

Variables may also occur in rule actions. The following illustrates a nasal assimilation
rule:

```text
rule nasal-assimilate
    [-cont] => [$nas $son] / _ [-cont $nas $son]
```

This rule reads as "any non-continuant takes the nasality and sonority of a following
non-continuant segment". The values `$nas $son` in the rule action have the effect of
setting `nas` and `son` in the matched segment to whatever value they have in the context
segment. For example, the /d/ in /dm/ becomes nasal and sonorant (an /n/-like segment),
while the /n/ in /nb/ loses its nasality and sonority (a /d/-like segment). With the
standard symbol set, these results don’t exactly match /n/ and /d/, which also differ in
the features `vc` and `lat`. So Phonix writes them as feature matrices, as described in
[Basic symbols](symbols.md#basic-symbols).

In order for a variable feature value to be meaningful, it has to occur at least twice in
a rule. Consider the following modified example:

```text
rule nasal-assimilate-mod
    [-cont] => [$nas] / _ [-cont $nas $son]
```

This rule parses and executes without any warning, but the value `$son` in the rule
context has no effect, since there is no other instance of `$son` to match against.

The following example, however, will generate a warning message:

```text
rule nasal-assimilate-mod2
    [-cont] => [$nas $son] / _ [-cont $nas]
```

In this case we are trying to set the value of `son` in the rule action, but the value for
`son` is not defined anywhere else in the rule. Since this usually indicates a mistake,
Phonix issues a warning each time the rule applies, and leaves the segment whose action
uses `$son` unchanged: here it doesn't set `nas` either. (If that segment is one the rule
inserts, it isn't inserted.) The rule's other segments still change. The same holds for a
variable of any kind of feature, including node features such as `$Place`. The `--check`
option (see [Errors and warnings](../json.md#errors-and-warnings---check)) reports such
variables, with their line, without running the rule.

## Node feature values

Node features are features with one or more child features (see [Node
Features](features.md#node-features)), and they have some special properties.

A node feature is present if one or more of its children is present. Node features don’t
have any value of their own. Within a rule you can use the same syntax that is used for
unary values to test for the presence of a node:

```text
rule postlabial-centralization
    [+fr -bk] => [-fr] / [Labial] _
```

In this case we are testing for the presence of the `Labial` node. This is especially
convenient because it allows us to capture both `+ro` segments (rounded vowels) and `-ro`
segments (labial consonants), which otherwise can’t be represented in a natural class.

Conversely, you can test for the absence of a particular node by preceding the node name
with `*`, as with other features. For example, the following rule centralizes vowels after
non-`Coronal` segments.

```text
rule nonlabial-centralization
    [+fr -bk] => [-fr] / [*Coronal] _
```

This rule will apply whenever the action segment is preceded by something that has no
non-null values for features that occur under the `Coronal` node. You could also write
`[*Coronal]` as `[*ant *dist]`, since `ant` and `dist` are the only two features under
`Coronal`. These two forms have exactly the same meaning, though the former is clearer and
easier to understand.

Within the action portion of a rule, you can use this syntax to set an entire group of
segments to their absent values. For example, the following rule reduces all stops in
final position to /?/ by removing every feature under the `Place` node.

```text
rule final-glottalization
    [-cont] => [*Place] / _ $
```

As this rule illustrates, you may use the `*Node` syntax in a rule action, but you cannot
use the `Node` syntax in an action, because it makes no sense to assign a value directly
to a node.

## Assimilation and gemination

Node features (see [Node Features](features.md#node-features)) are especially useful for assimilation
and gemination rules, as we’ll see.

A common phonological process is *nasal place assimilation*, by which nasals in coda
positions take on the place of the following segments. These rules can be written with a
flat feature set by writing a complex rule that assigns every feature value corresponding
to the notion of "place". However, this can get very cumbersome—consider that to write a
*total* assimilation rule, you would need to include every single feature as a variable!

However, these processes are considerably simplified by using node features. For example,
using [`std.features`](imports.md#stdfeatures), we can write a nasal place assimilation rule as
follows:

```text
rule nasal-place-assimilation
    [+nas] => [$Place] / _ [+cons $Place]
```

This rule is greatly simplified by using the `Place` node, which has as its children all
of the features that contribute to place of articulation. The effect of the `$Place`
variable is the same as any other rule variable: it copies the value of `Place` from the
context to the action segment. However, because `Place` is a node, every single feature
value under `Place` in the feature hierarchy is copied as well.

You can extend this even further for a gemination rule that duplicates *all* of the
features for a given segment:

```text
rule intervocalic-gemination
    * => [$ROOT] / [-cons][+cons $ROOT] _ [-cons]
```

Here a consonantal segment is doubled when surrounded on either side by non-consonantal
segments. The feature `ROOT` has as its children every feature in `std.features`, and so
the inserted segment copies every value from the preceding segment.

## Scalar feature value operators

There are a few special operators that can be used with scalar feature values to perform
integer operations and comparisons. Scalar feature values are unlike other feature value
types in that they represent a range of integer values, and so it’s often useful to
perform simple numeric operations on them.

### Comparison operators

Scalar comparison operators can be used anywhere within a feature matrix that does
matching, i.e. in the match portion of the rule, or to the left of the arrow in the
action. The most basic scalar comparison is for equality, which has the same format as a
regular scalar value:

```text
[sc=2]
```

This feature matrix will match any segment for which the scalar feature `sc` has the value
`2`.

You can also check for inequality with `<>`:

```text
[sc<>2]
```

This matrix will match any segment which has a value for `sc` other than `2`. This
includes values like `sc=3`, `sc=1`, and even null values like `*sc`.

There are also operators for greater than, greater than or equal, less than, and less than
or equal, which have the familiar numeric notation:

```text
sc>2    # matches sc=3, sc=4, etc.
sc>=2   # matches sc=2, sc=3, etc.
sc<2    # matches sc=1, sc=0
sc<=2   # matches sc=2, sc=1, sc=0
```

These numeric comparison operators will only match if the segment they’re matching against
has a defined value for `sc`. They will always return false when comparing against `*sc`.

### Addition and subtraction operators

You can use addition and subtraction operators to add to or subtract from a scalar feature
value. These operators can only be used in a rule action, on the right-hand side of the
arrow.

The `=+` operator is used to add to a scalar feature value. (Note that the equal sign
comes first, unlike most programming languages.)

```text
rule add-two
    [sc>0] => [sc=+2]
```

This rule matches any segment that has a value for `sc` greater than zero, and adds two to
that value. An input segment with `sc=1` would have `sc=3` after this rule applied.

The subtraction operator `=-` works much the same way:

```text
rule subtract-one
    [sc>2] => [sc=-1]
```

This rule matches any segment that has a value for `sc` greater than two, and subtracts
one from that value. An input segment with `sc=3` would have `sc=2` after this rule
applied.

These operators may generate non-fatal warnings under a few conditions:

- If the scalar feature value is null (e.g. `*sc`) and you attempt to apply the addition
  or subtraction operator, Phonix will issue a warning and leave the value unchanged.

- If the scalar feature has a minimum and a maximum (see [Scalar
  Features](features.md#scalar-features)) and applying the addition or subtraction operator causes
  the scalar to go out of range, Phonix will issue a warning and leave the value
  unchanged.

## Optional and repeated segments

You often need to make some segments in your rule *optional*. In traditional linguistic
notation, this is indicated by enclosing the optional segment(s) in parentheses, and the
same convention is followed by Phonix.

```text
rule optional-r
    a => i / k(r) _
```

This rule will take the sequences /ka/ and /kra/ and convert them to /ki/ and /kri/
respectively. The `(r)` in the rule context indicates that the /r/ optionally follows the
/k/.

This syntax can be extended to indicate that a segment is repeated *zero or more times* or
*one or more times*. These are indicated by using the operators `*` or `+` respectively,
together with the parentheses.

The operator `*` following a parenthesized segment indicates that the segment may appear
zero or more times.

```text
rule multiple-r
    a => i / k(r)* _
```

This rule will match against /ka/ and /kra/, like the one above, but it also matches /krra/
or /krrrrrrrrrra/ or any number of other repetitions of /r/.

The operator `+` following a parenthesized segment indicates that the segment may appear
one or more times.

```text
rule at-least-one-r
    a => i / k(r)+ _
```

This rule, unlike the ones above, does *not* match /ka/. It does, however, match /kra/,
/krra/, and any other input with at least one /r/.

### Differences from regular expressions

The `*` and `+` operators are similar to the equivalent regular expression operators.
However, Phonix is *not* a regular expression engine, and there are important differences
between regular expressions and the Phonix engine.

- The parentheses around segment(s) preceding the `*` or `+` are not optional.

- Phonix does not do backtracking, so a rule context involving multiple `*` or `+`
  expressions may not work as expected.

- Phonix matches are always greedy (taking in as many segments as they can). There are no
  non-greedy match operators in Phonix.

Many rules using multiple match segments can be expressed more succinctly by using a
filter instead. See [`filter`](#filter).

## Rule parameters

Rule parameters alter the execution of your rule in some way that can’t be indicated in
the rule itself. Parameters take the form `param-name=param-value`, and are enclosed in
parentheses after the rule name, with spaces between them if there are more than one. The
following rule example specifies the `direction` and `filter` parameters:

```text
rule leftward-example (direction=right-to-left filter=[+cons]) s => z
```

There are two different parameters given in this example: `direction=right-to-left` and
`filter=[+cons]`. Note that the parameters are separated by a space, not by a comma.

Supported rule parameters are discussed below.

### `direction`

The `direction` parameter defines the direction in which the rule scans for matching
contexts. This can be important if one application of a rule may create the context for
further applications. To specify the direction for a rule, specify the parameter
`direction=direction-value`. Valid direction values are `left-to-right` and
`right-to-left`, with `left-to-right` as the default.

A good example for a direction-sensitive rule is voice agreement. Suppose we have a rule
that all consonants in a cluster must agree with the voice of the last consonant. The
following rule does not accomplish that:

```text
# This doesn't work as expected
rule voicing-agreement
    [+cons] => [+vc] / _ [+cons +vc]
```

Given an input word like `astga`, the output of this rule will be `asdga`—only the middle
consonant in the cluster is affected! This is because the default rule direction is left to
right. First the /s/ is evaluated, but this /s/ is followed by /t/, so the rule does not
apply. Then /t/ followed by /g/ is evaluated. This does match the required context, so /t/
becomes /d/. However, the /s/ is never re-evaluated, leaving `asdga` as the result. To fix
this, specify that the rule applies from the right to the left:

```text
rule voicing-agreement (direction=right-to-left)
    [+cons] => [+vc] / _ [+cons +vc]
```

This rule will transform `astga` into `azdga` as expected. First /t/ followed by /g/ is
evaluated, transforming the /t/ into /d/. Then /s/ followed by /d/ is evaluated, and the
/s/ becomes /z/.

### `filter`

Rule filters are a powerful way to express rules that only apply to certain classes of
segments and ignore intervening segments. A familiar real-world example of this kind of
rule is *vowel harmony*, which typically works on vowels regardless of intervening
consonants. To add a filter to a rule, specify the parameter `filter=filter-value`, where
the filter-value may be a feature matrix or a symbol.

When you apply a filter, the rule acts as if those segments not matching the filter were
not present at all in the input. Take the following vowel harmony rule:

```text
rule vowel-harmony (filter=[+syll])
    [-fr] => [+fr -bk] / _ [+fr]
```

This rule turns back vowels into front vowels when followed by other front vowels, and
will work correctly regardless of how many non-vowel segments intervene between the
vowels. The filter `[+syll]` effectively removes all non-syllabic consonants from the input
for the duration of the rule. Therefore, the context of the rule is written as if the
front vowel that triggers vowel harmony immediately follows the matching vowel.

### `persist`

A persistent rule is a rule that applies at all stages of the phonology, rather than at a
specific point in the derivation of the output form. Persistent rules in Phonix are
indicated with the rule parameter `persist`, which does not take any value. The usual
purpose of a persistent rule is to ensure that redundant feature values are maintained.
For example, in most languages all segments that are `+syll` are also `+vc`. If we wanted
to enforce this redundancy, we could do so with the following persistent rule:

```text
rule voiced-syllabics (persist)
    [+syll] => [+vc]
```

Of course, this rule only serves some purpose if there are other processes which might
make a voiceless segment syllabic.

Persistent rules are applied once at the start of rule application, and thereafter every
time that some other rule changes the input. This is true regardless of where in your
Phonix file the persistent rule is defined—persistent rules ignore normal rule ordering.
However, the ordering of persistent rules relative to each other is maintained.

### `applicationRate`

A sporadic rule is a rule that does not apply to every word in the input lexicon, but
rather applies randomly to some words and not others. Phonix allows you to create this
kind of rule with the rule parameter `applicationRate=ratio`. The *ratio* parameter to
`applicationRate` must be a decimal between 0 and 1. Examples:

```text
# This rule deletes /b/ 25% of the time
rule sometimes-delete (applicationRate=0.25) b => *

# With applicationRate=1, the rule applies 100% of the time. This is
# equivalent to omitting the applicationRate parameter entirely.
rule always-delete (applicationRate=1) a => *

# With applicationRate=0, the rule applies 0% of the time. This is
# equivalent to leaving the rule out.
rule never-delete (applicationRate=0) c => *
```

Setting the value for `applicationRate` to less than 0 or more than 1 is an error: Phonix
reports it and stops without processing any words.

Note that if you create sporadic rules in this fashion, Phonix’s output will no longer be
predictable or consistent from run to run. There is no way to ensure that a sporadic rule
will always apply to a given word, nor can you predict which words will be affected by which
rules in any given invocation.
