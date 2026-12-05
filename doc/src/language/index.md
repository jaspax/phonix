# The Phonix Language

This section covers the syntax and meaning of all aspects of a Phonix file in detail. The
Phonix language is simple but powerful, and it should be very easy for people who are
familiar with basic phonological concepts and rule notation. If you are not familiar with
the basics of generative phonology, you may find this section tough going.

The Phonix language is declarative: you use Phonix to create a description of your
phonology, and `phonix` reads your description and applies the rules contained therein to
the lexicon. There are three fundamental elements to a Phonix file: features, symbols, and
rules. Each of these is built up from the previous parts: features are the most basic
element, symbols are composed of features, and rules are composed from symbols and feature
matrices.
