# Feature Matrices

A feature matrix is a set of features and their values, enclosed in ‘`[]`’. The following
line represents a feature matrix.

```text
[+cons -son -cont -str -vc -ro]
```

Features that are present in your phonology but which are not listed in a feature matrix
are assumed to have the absent value. In the feature matrix above, the vocalic feature
`fr` (front) is unspecified, so it has the default value of `*fr`.

Feature matrices are used to define symbols and rules. However, only unary, binary, and
scalar feature values can appear in symbols. Node feature values and variable feature
values cannot be used in symbol declarations, though they can be used in rules.

## Feature Macros

Sometimes when you declare symbols or write rules, you find that certain clusters of
feature values occur together frequently. To reduce repetition of these frequently
occurring sets of feature values, you can create a feature macro. A feature macro is
declared with the `feature` keyword followed by the macro name in brackets, followed by a
feature matrix:

```text
feature [V] [-cons +son +syll]
```

Once it is declared, a feature macro can be used anywhere inside a feature matrix. A
feature macro is enclosed in square brackets `[]` both when it is declared and when it is
used.

```text
# These feature values are common to all vowels
feature [V] [-cons +son +syll]

# The feature macro [V] can be used inside symbol declarations
symbol a    [[V] -hi +lo -fr +bk]
symbol e    [[V] -hi -lo +fr -bk]
# etc...

# You can also use [V] inside a rule
rule lower-all-vowels
    [[V]] => [-hi +lo]
```

Note that you *must* include the second set of brackets around a feature macro, as shown
in the example above.

Feature macros are expanded when your Phonix file is parsed. If you run your file in
verbose mode (`-v`), Phonix will show you what your rules look like after macros have been
expanded (see [Debugging your rules](../usage.md#debugging-your-rules)).
