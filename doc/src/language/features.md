# Features

Phonological features are the contrastive elements that compose the phonemes in a
phonology. Features must be declared before they can be used in symbols or rules.

## Basic Features

The simplest feature declaration looks like this:

```text
feature feature-name
```

The name of a feature can generally be anything, so long as it doesn’t contain spaces or
characters with a special meaning in Phonix. For detailed rules, see [Strings](strings.md).
For example:

```text
feature voice
```

The preceding example creates `voice` as a binary feature, meaning that it may have the
values `+voice` and `-voice`. (There is also a third value `*voice` which will be talked
about shortly.) Phonix supports four types of features: unary, binary, scalar, and node. By
default all features are binary. To declare a feature of a different type, you must use
the extended syntax:

```text
feature feature-name (parameter-name=parameter-value)
```

Note that the parentheses around the parameter list are part of the syntax and cannot be
omitted. Currently the only parameters allowed on feature declarations are `type`, which
may have the values `unary`, `binary`, `scalar`, or `node`, and `children`, which is
discussed under [Node Features](#node-features).

These feature types are discussed in detail in the following sections.

A feature may be declared more than once, which commonly happens when two imported files
both declare it. A later declaration with the same type has no effect: the first one is
kept. A later declaration with a different type is an error, since the symbols and rules
declared in between would keep the old feature, which no later declaration could refer to.

## Unary Features

The following example declares a unary feature ‘`un`’:

```text
feature un (type=unary)
```

Unary features are either present or absent. A unary feature which is present is written
with the feature name and no other decoration: `un`. A unary feature which is absent is
preceded by ‘`*`’: `*un`.

Unary features are also called "privative features" in linguistic literature.

## Binary Features

The following example declares a binary feature ‘`bn`’:

```text
feature bn (type=binary)
```

Binary features have both positive and negative values, written as `+bn` and `-bn`
respectively. Additionally, a binary feature may be absent, which is written the same way
as for unary features: `*bn`. For example, the features ‘`anterior`’ and ‘`distributed`’
are not meaningful for labials, so a labial segment would have the value `*anterior`.

## Scalar Features

The following example declares a scalar feature:

```text
feature sc (type=scalar)
```

Scalar features may have any non-negative integer value, and are written as `sc=value`.
For example, `sc=0`, `sc=1`, and `sc=123456789` are all valid scalar feature values.
However, negative values such as `sc=-1` and strings such as `sc=foo` are not valid.
Scalar features may also be absent, in which case they are written `*sc`.

Scalar features may take two additional parameters `min` and `max` to specify the minimum
and maximum value for the feature, as in the following example:

```text
feature sc (type=scalar min=1 max=5)
```

Note that if you specify either `min` or `max`, you must specify both.

## Node Features

Node features are used to represent *feature trees*, which are used in many phonological
models. A node feature represents a collection of child features, and the value of a node
feature is the set of values of all of its children.

A node feature is declared with the parameter `type=node` and the `children` parameter.
For example:

```text
feature nd (type=node children=a,b,c)
```

The `children` parameter is required for node features, and forbidden on all other feature
types. Its value is a list of the child features, separated by commas. You cannot put
spaces after the commas unless you put the whole list in quotes, i.e. either
`children=a,b,c` or `children="a, b, c"`. The features that are named as children must be
declared before you declare the node feature.

Feature nodes can have any kind of feature as a child, including other nodes. This allows
you to create multi-level hierarchies. For an example of such a feature tree, see
[`std.features`](imports.md#stdfeatures).

Feature nodes are present if any of their child features are present (i.e. if any child
feature has a value other than `*feature`), otherwise they are absent. Feature nodes are
written the same way as unary features, so that `nd` indicates that a node is present and
`*nd` that it is absent. Note that there are some restrictions on where you can use node
feature values:

- Node feature values can’t be used at all in symbol declarations. Symbols can only
  contain non-node features.

- Node feature values that test for the presence of a node (such as `nd`) can only be used
  in the match and context portions of a rule. This is because it isn’t meaningful to
  assign a "present" value directly to a node.

- Node feature values that test for the absence of a node (such as `*nd`) can be used
  anywhere within a rule. Assigning a null value to a node within a rule implies assigning
  a null value to all children of that node.
