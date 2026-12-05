/*
 * The Phonix language grammar.
 *
 * This grammar only describes syntax: it has no embedded actions. The
 * Phonology model is built by PhonologyBuilder (a parse listener), and errors
 * are reported and recovered from by PhonixErrorStrategy. C# code for the
 * lexer, parser and listener interfaces is generated from this file at build
 * time (see Core/Phonix.csproj).
 *
 * The rule structure deliberately follows the original ANTLR3 grammar rule
 * for rule: error recovery resynchronizes on the follow sets of the rules
 * being parsed, so splitting or merging rules can change which tokens are
 * skipped after a syntax error, and with them the error messages.
 */
grammar Phonix;

/* Declarations */

parseRoot
    : phonixDecl* EOF
    ;

phonixDecl
    : importDecl
    | featureDecl
    | featureValueGroupDecl
    | symbolDecl
    | ruleDecl
    | syllableDecl
    ;

importDecl
    : IMPORT str
    ;

/* Features */

featureDecl
    : FEATURE str paramList?
    ;

// references to a declared feature, of any type or of a specific type
feature
    : str
    ;

binaryFeature
    : str
    ;

scalarFeature
    : str
    ;

/* Feature value groups */

featureValueGroupDecl
    : FEATURE LBRACE str RBRACE matrix
    ;

featureValueGroup
    : LBRACE str RBRACE
    ;

/* Symbols */

symbolDecl
    : SYMBOL str paramList? matrix
    ;

// a string of one or more symbols, e.g. `a` or `str`
symbolStr
    : str
    ;

/* Rules */

ruleDecl
    : RULE str paramList? ruleBody
    ;

ruleBody
    : ruleAction
      ( SLASH ( context=ruleContext SLASH? )?
        ( SLASH excluded=ruleContext )?
      )?
    ;

ruleAction
    : nullableMatchTerm+ ARROW actionTerm+
    ;

matchTerm
    : matchableMatrix
    | symbolStr
    ;

nullableMatchTerm
    : matchTerm
    | NULL
    ;

optionalMatchTerm
    : LPAREN matchTerm+ RPAREN
    ;

actionTerm
    : combinableMatrix
    | symbolStr
    | NULL
    ;

ruleContext
    : leftBoundary=BOUNDARY? left+=contextTerm*
      UNDERSCORE
      right+=contextTerm* rightBoundary=BOUNDARY?
    ;

contextTerm
    : matchableMatrix
    | symbolStr
    | multiTerm
    ;

// `(...)` is optional, `(...)*` repeats zero or more times, `(...)+` one or more
multiTerm
    : optionalMatchTerm repeat=( NULL | PLUS )?
    ;

/* Syllables */

syllableDecl
    : SYLLABLE paramList?
      ( ONSET onsets+=syllableTermList )*
      ( NUCLEUS nuclei+=syllableTermList )+
      ( CODA codas+=syllableTermList )*
    ;

syllableTermList
    : ( matchTerm | optionalMatchTerm )+
    ;

/* Feature matrices: concrete (in symbols), matchable (in rule match terms
 * and contexts) and combinable (in rule actions) */

matrix
    : LBRACE matrixElement* RBRACE
    ;

matchableMatrix
    : LBRACE matrixElement* RBRACE
    ;

combinableMatrix
    : LBRACE matrixElement* RBRACE
    ;

matrixElement
    : matrixVal
    | featureValueGroup
    | symbolMatrix
    ;

// the feature values of a single symbol, e.g. `[(a) -vc]`
symbolMatrix
    : LPAREN symbolStr RPAREN
    ;

/* Feature values */

matrixVal
    : scalarVal
    | scalarCmp
    | scalarOp
    | binaryVal
    | bareVal
    | nullVal
    | variableVal
    | tierVal
    ;

scalarVal
    : scalarFeature EQ NUMBER
    ;

scalarCmp
    : scalarFeature LANGLE RANGLE NUMBER    # scalarNotEqual
    | scalarFeature LANGLE NUMBER           # scalarLessThan
    | scalarFeature LANGLE EQ NUMBER        # scalarLessThanOrEqual
    | scalarFeature RANGLE NUMBER           # scalarGreaterThan
    | scalarFeature RANGLE EQ NUMBER        # scalarGreaterThanOrEqual
    ;

scalarOp
    : scalarFeature EQ PLUS NUMBER          # scalarAdd
    | scalarFeature EQ MINUS NUMBER         # scalarSubtract
    ;

binaryVal
    : sign=( PLUS | MINUS ) binaryFeature
    ;

nullVal
    : NULL feature
    ;

variableVal
    : BOUNDARY feature
    ;

// a unary feature value, or a node feature's "exists" value
bareVal
    : feature
    ;

// syllable tier membership, e.g. `<onset>` or `<*coda>`
tierVal
    : LANGLE nulled=NULL? ( tier=( SYLLABLE | ONSET | NUCLEUS | CODA ) | unknownTier=str ) RANGLE
    ;

/* Parameters, e.g. `(type=scalar min=0 max=3)` or `(persist)` */

paramList
    : LPAREN param* RPAREN
    ;

param
    : label ( EQ paramVal )?
    ;

paramVal
    : str
    | matrix
    ;

/* Strings */

str
    : STR
    | QSTR
    | LABEL
    | NUMBER
    ;

label
    : LABEL
    | NUMBER
    ;

/* Lexer rules. Keywords and punctuation come first, so that they win over
 * the string rules below when both match the same text. */

IMPORT: 'import';
FEATURE: 'feature';
SYMBOL: 'symbol';
RULE: 'rule';
SYLLABLE: 'syllable';
ONSET: 'onset';
NUCLEUS: 'nucleus';
CODA: 'coda';

PLUS: '+';
MINUS: '-';
NULL: '*';
EQ: '=';
ARROW: '=>';
LBRACE: '[';
RBRACE: ']';
LPAREN: '(';
RPAREN: ')';
LANGLE: '<';
RANGLE: '>';
SLASH: '/';
UNDERSCORE: '_';
BOUNDARY: '$';

NUMBER: DIGIT+;
LABEL: ( ALPHA | DIGIT )+;
// a bare string: it can't start with any punctuation that has a meaning of
// its own, and can't contain brackets, angle brackets, `=` or `$`
STR: CHAR_START CHAR_MID*;
// a quoted string, which may contain anything but its own quote character
QSTR: '\'' ~'\''* '\'' | '"' ~'"'* '"';

COMMENT: '#' ~[\r\n]* -> skip;
WS: [ \t\r\n]+ -> skip;

fragment DIGIT: [0-9];
fragment ALPHA: [a-zA-Z];
fragment CHAR_START: ~[ \t\r\n+\-*=[\]()<>/#_$"'];
fragment CHAR_MID: ~[ \t\r\n[\]()<>=$];
