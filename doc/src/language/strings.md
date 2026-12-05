# Strings

Any time that Phonix expects you to provide a string, as for feature names, symbols, or
rule names, you can type almost anything you want. The only exception is if the contents
of the string somehow confuse the Phonix compiler. Don’t do that. Everything else is fine.

The long, boring, technical version follows.

Phonix recognizes two types of strings: bare strings and quoted strings. Most of the time
you can use bare strings, which keeps your Phonix file nice and uncluttered. The rules for
bare strings are extremely forgiving, to minimize the situations where you must use a
quoted string:

- A bare string cannot contain whitespace. More specifically, whitespace is always
  interpreted as a token delimiter outside of a quoted string, which implicitly means it
  cannot be part of a string.

- A bare string cannot contain any of the characters `[]()<>$=` *at all*.

- A bare string cannot begin with any of the characters `+-*/#_"'`. However, these
  characters can appear in the middle of strings.

This should be enough for almost all cases, but in case it’s not, you can also create a
quoted string by surrounding a string with single quotes (`'`) or double quotes (`"`). If
you are using a quoted string in a rule or a symbol declaration, the opening quote must be
preceded by a space. Anything at all can appear inside a quoted string, except for another
quote, of course. There is no mechanism for escaping quotes, so if you need to include a
single quote then surround your quote with double quotes, and vice versa.

The following are valid strings that could be used for feature names, rule names, or
symbols:

```text
foo
foo-bar
foo+
bar?
!   
b*a*z
blu" 
"+++" 
'_'    
'"'
```

The following are NOT valid strings and cannot be used for feature names, rule names, or
symbols:

```text
-foo        # looks like a feature value
_foo        # ambiguous in rule context
foo()       # cannot use parentheses
foo$        # cannot use dollar sign
```
