# Syllables

Many languages use syllables as an important phonological unit. For this reason Phonix
provides special syntax both for dividing input words into syllables with syllable
templates and for creating phonological rules that depend on syllable structure.

## Syllable templates

The `syllable` declaration is used to describe the valid templates that are used for
syllabification. The form of the syllable template is:

```text
syllable 
    onset onset-segments 
    nucleus nucleus-segments 
    coda coda-segments
```

The entries *onset-segments*, *nucleus-segments*, *coda-segments* are sequences of
segments (feature matrices or symbols) as used in the match portion of a rule. These
define the segments that are allowed at every position in the syllable. As a full example,
consider the following:

```text
syllable onset [+cons] nucleus [-cons +son] coda [+son]
```

This allows any `[+cons]` segment in syllable onsets, any `[-cons +son]` segment as a
nucleus, and only `[+son]` segments as the coda. This creates (C)V(C) syllables, since
onsets and codas are optional by default. Onset clusters and coda clusters are not allowed
by this template, since only one segment is allowed in the onset.

If we wanted to allow an optional liquid to follow a stop in the onset cluster, we can
rewrite the syllable template this way:

```text
syllable
    onset [+cons]
    onset [+cons -cont -son][+son +cont]
    nucleus [-cons +son]
    coda [+son]
```

Here `onset` appears twice, giving two alternate templates for syllable onsets, one which
allows any single `[+cons]` segment, and another which allows a stop
(`[+cons -cont -son]`) followed by a liquid (`[+son +cont]`). Phonix will attempt to
create syllables matching either of the given templates.

Any of the syllable parts `onset`, `nucleus`, and `coda` can be repeated as many times as
desired. You can also abbreviate optional segments in a syllable template with `()`, as in
the following example that allows an optional sonorant to precede a non-sonorant in a
syllable coda:

```text
syllable
    onset [+cons]
    nucleus [-cons +son]
    coda ([+son])[+cons -son]
```

However, `()` is the only regex-like operator that can be used in a syllable template. The
extended operators `()+` and `()*` are not allowed, and will result in parsing errors.

To specify that a syllable template should not allow codas (or, more rarely, allow no
onsets), the `coda` or `onset` element should be omitted:

```text
syllable
    onset [+cons]
    nucleus [-cons +son]
```

This creates (C)V syllables and does not allow codas. The `nucleus` element may not be
omitted.

## Syllable rules

A `syllable` template is actually a special kind of rule. All rules, including syllable
rules, apply only once, and apply in the order that they are declared. This means that:

- Not every segment will necessarily be assigned to a syllable if there is no syllable
  template that can cover every segment. Phonix does not do anything with unsyllabified
  segments by default. If you want to avoid this, you need to write your own rule to
  delete, add an epenthetic segment, or otherwise modify the unsyllabified segments.

- The syllabification built by a `syllable` rule persists after the syllable rule occurs,
  even if segments are inserted or deleted.

- Insertions, deletions, and other phonological modifications do not automatically trigger
  resyllabification. This means that an inserted segment is not automatically added to a
  syllable, and deleted segments may leave behind incomplete syllables.

- If you want to force a word to be resyllabified after every change, you may use the
  `persist` syllable parameter (see [Syllable parameters](#syllable-parameters)). However,
  since insertions and deletions often accompany changes in the syllable template, you may
  want to follow an insertion or deletion rule with a new `syllable` rule.

If you use the `-d` or `--debug` flags to `phonix`, then when a syllable rule applies, the
new syllabification of the word is printed. Every syllable is written inside angle
brackets (`<>`), with a double colon (`::`) between the onset and the nucleus, and a
single colon (`:`) between the nucleus and the coda. For example, the syllabification of
hypothetical word like `abarno` with a (C)V(C) template is presented as:

```text
<a> <b :: a : r> <n :: o>
```

The spacing is used to avoid confusing the syllable separators with the colon symbol.

## Syllable parameters

Syllable parameters affect the way that the syllable template is evaluated and the
syllable rule is applied. Syllable parameters appear in parenthesis directly immediately
after `syllable`, e.g.:

```text
syllable (parameter-list) 
    onset onset-segments 
    nucleus nucleus-segments 
    coda coda-segments 
```

### `onsetRequired` and `codaRequired`

The parameters `onsetRequired` and `codaRequired` cause the `onset` and `coda` portions of
the syllable template respectively to be required in all complete syllables. By default
the onset and the coda are optional. Because of this, the following syllable declaration
with no parameters creates (C)V(C) syllables:

```text
syllable
    onset [+cons]
    nucleus [-cons +son]
    coda [+cons]
```

Given an input string such as `alona`, this rule will present the syllabification
`<a> <l :: o> <n :: a>`, in which the first syllable has neither onset nor coda, and the
remaining syllables have no coda.

However, we can make onsets obligatory by adding `onsetRequired`:

```text
syllable (onsetRequired)
    onset [+cons]
    nucleus [-cons +son]
    coda [+cons]
```

Given the input `alona`, this syllabifies `a <l :: o> <n :: a>`, leaving the initial `a`
unsyllabified, since no onset can be found for that nucleus. Only the latter two syllables
are constructed, since only those syllables can onsets as required.

Likewise, we can require both onsets and codas:

```text
syllable (onsetRequired codaRequired)
    onset [+cons]
    nucleus [-cons +son]
    coda [+cons]
```

This will syllabify `alona` as `a <l :: o : n> a`, leaving both the initial and the final
`a` unsyllabified, since the medial `lon` is the only syllable that can be constructed
with both an onset and a coda.

Finally, in the unusual case that we wish to require codas but not onsets, we can create
the following:

```text
syllable (codaRequired)
    onset [+cons]
    nucleus [-cons +son]
    coda [+cons]
```

This syllabifies `alona` as `<a : l> <o : n> a`, with the first two syllables having no
onsets, and the final `a` unsyllabified since no coda can be found for it.

### `nucleusPreference`

The `nucleusPreference` parameter controls whether syllable nuclei prefer to fall to the
right or to the left in situations where there is ambiguity as to where the nucleus should
fall. It takes two values, `right` and `left`. The value `right` is the default.

This in turn controls whether rising diphthongs or falling diphthongs are preferred in
situations where either one is allowed by the syllable template. Consider an underlying
vowel sequence /ui/ with allophonic rules that allow /u/ to be both \[u\] and \[w\], and
/i/ to be \[i\] and \[j\]. We’ll represent this by the following extremely simplified
syllable template:

```text
syllable
    onset []([+son])
    nucleus [-cons +son]
    coda []
```

This template requires vowels in the nuclear position, but allows anything into onsets and
codas. Onsets may also form clusters with sonorants as the second element. Given this
template, the input string `bui` could be syllabified as `<bu :: i>` (i.e. \[bwi\]) or
`<b :: u : i>` (i.e. \[buj\]).

The default case is to produce `<bu :: i>`, which is equivalent to
`nucleusPreference=right`. To force the nucleus to the left, use `nucleusPreference=left`:

```text
syllable (nucleusPreference=left)
    onset []([+son])
    nucleus [-cons +son]
    coda []
```

This template will produce syllables with the nuclei aligned to the left whenever
possible, creating `<b :: u : i>` (\[buj\]) as the syllabification of `bui`.

### `persist`

The `persist` parameter has the same affect as the `persist` parameter on rule
declarations: it causes the syllabification rule to apply after every other rule, ensuring
that words are automatically resyllabified after every change.

## Using syllable elements in rules

To write a rule that is triggered by a particular syllable position, you can include the
syllable position inside angle brackets (`<>`) inside a feature matrix, as if it were a
special feature value. The recognized syllable features are `<syllable>`, `<onset>`,
`<nucleus>`, and `<coda>`. For example, the following rule devoices non-sonorant
obstruents in coda positions:

```text
rule coda-devoice
    [-son +cons <coda>] => [-vc]
```

In the same vein, the following rule ensures that all nuclear segments are marked as
`+syll`:

```text
rule nucleus-syllabic
    [<nucleus>] => [+syll]
```

The syllable features `<onset>`, `<nucleus>`, and `<coda>` work exactly as expected,
matching any segment which is assigned to the onset, nucleus, and coda portions of the
syllable, respectively. The `<syllable>` feature matches any segment that has been
assigned to any syllable, and fails to match only when the segment in question is
unsyllabified.

There are also features that match segments *not* in a particular syllable portion, marked
with an asterisk (`*`) inside the angle brackets, as with null feature values: `<*onset>`,
`<*nucleus>`, `<*coda>`, and `<*syllable>`. The following rule deletes segments which
could not be assigned to any syllable:

```text
rule delete-unsyllabified
    [<*syllable>] => *
```

Likewise, the following inserts an epenthetic /i/ before unsyllabified consonants:

```text
rule epenthetic-i
    * => i / _ [+cons <*syllable>]
```
