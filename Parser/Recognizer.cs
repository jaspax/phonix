using System;
using System.Collections.Generic;
using System.IO;
using Pidgin;

namespace Phonix.Parse
{
    // Decides whether a rule (or alternative) applies, given the upcoming tokens
    // (always at least one: the token stream ends with EOF).
    internal delegate bool Prediction(ReadOnlySpan<Token> lookahead);

    // Chooses an alternative (by index) given the upcoming tokens, or throws
    // NoViableAltException.
    internal delegate int Predictor(ReadOnlySpan<Token> lookahead);

    // A syntax error found while predicting an alternative. The offending token
    // may lie beyond the current position.
    internal sealed class NoViableAltException : Exception
    {
        public readonly Token Token;

        public NoViableAltException(Token token)
        {
            Token = token;
        }
    }

    // The error handling of the original ANTLR3 parser, reproduced on top of
    // Pidgin so that erroneous programs get exactly the same messages as before.
    //
    // Each grammar rule is a GrammarRule (see Rule() below), which handles
    // errors the way every ANTLR3-generated rule did:
    //
    //  - A syntax error (the rule's body fails) is reported as
    //    "<file> line N: Unexpected '<token>'". The parser then skips tokens
    //    until one that could follow any rule in progress (see FollowedBy) and
    //    the rule returns as if it had succeeded, so its caller carries on.
    //  - A PhonixException thrown by a semantic action (an unknown feature, a
    //    bad parameter, ...) is reported against the line of the last token
    //    read, and the rule returns at once, leaving the rest of its input
    //    unread for its caller to deal with.
    //  - Once any error has been reported, a NullReferenceException or
    //    ArgumentNullException from an action is ignored in the same way: it
    //    is the usual result of a failed rule having returned null.
    //
    // A rule that stops early returns its "partial" value (see Partial()), or
    // null. This is how one error can lead to others: e.g. after an unknown
    // feature in `[+nope] => a`, the matrix is null, the rule action stops
    // before `=>`, and `=>` is then reported as unexpected.
    //
    // Decisions (optional parts, loops, alternatives) look only at upcoming
    // tokens, never trying an alternative and backtracking: a GrammarRule is
    // entered only if it is predicted (see Predicts), and once entered it
    // always succeeds. Use the Opt/Star/Plus/Alt helpers below to invoke a
    // rule in a decision; a rule used directly in a sequence is invoked
    // unconditionally, so that a missing rule is reported inside it, as before.
    internal sealed class Recognizer
    {
        private readonly string _fileName;
        private readonly IReadOnlyList<Token> _tokens;
        private readonly TextWriter _errors;

        // the rules in progress, innermost last
        private readonly List<Invocation> _invocations = new List<Invocation>();

        // where the last syntax error was recovered from, to guarantee progress
        private long _lastErrorIndex = -1;

        public Recognizer(string fileName, IReadOnlyList<Token> tokens, TextWriter errors)
        {
            _fileName = fileName;
            _tokens = tokens;
            _errors = errors;
        }

        public bool HasErrors { get; private set; }

        private sealed class Invocation
        {
            public TokenSet Follow;
            public object Partial;
        }

        public GrammarRule<T> Rule<T>(string name, TokenSet first, Parser<Token, T> body)
        {
            return new GrammarRule<T>(this, name, first, null, TokenSet.Empty, body);
        }

        // A parser that consumes nothing and returns a fresh value; use this
        // to give each invocation of a rule its own accumulator.
        public static Parser<Token, T> New<T>(Func<T> create)
        {
            return Parser<Token>.Return(Unit.Value).Select(_ => create());
        }

        // Like New, but also makes the value the current rule's result should
        // the rule stop early because of an error.
        public Parser<Token, T> Partial<T>(Func<T> create)
        {
            return New(create).Select(value =>
            {
                _invocations[_invocations.Count - 1].Partial = value;
                return value;
            });
        }

        internal void Enter(TokenSet follow)
        {
            _invocations.Add(new Invocation { Follow = follow });
        }

        internal object Exit()
        {
            var partial = _invocations[_invocations.Count - 1].Partial;
            _invocations.RemoveAt(_invocations.Count - 1);
            return partial;
        }

        internal void SyntaxError(Token unexpected, ref ParseState<Token> state)
        {
            Report(unexpected.Line, "Unexpected " + unexpected.ErrorDisplay);
            Recover(ref state);
        }

        internal void SemanticError(PhonixException ex, ref ParseState<Token> state)
        {
            Report(_tokens[(int) state.Location - 1].Line, ex.Message);
        }

        private void Report(int line, string message)
        {
            HasErrors = true;
            _errors.WriteLine("{0} line {1}: {2}", _fileName, line, message);
        }

        // Skip to a token that could follow one of the rules in progress.
        private void Recover(ref ParseState<Token> state)
        {
            if (_lastErrorIndex == state.Location)
            {
                Consume(ref state);
            }
            _lastErrorIndex = state.Location;

            var recoverySet = TokenSet.Empty;
            foreach (var invocation in _invocations)
            {
                recoverySet |= invocation.Follow;
            }
            while (Current(ref state).Type != TokenType.EOF && !recoverySet.Contains(Current(ref state).Type))
            {
                Consume(ref state);
            }
        }

        internal static Token Current(ref ParseState<Token> state)
        {
            return state.HasCurrent ? state.Current : Token.Eof;
        }

        private static void Consume(ref ParseState<Token> state)
        {
            if (Current(ref state).Type != TokenType.EOF)
            {
                state.Advance(1);
            }
        }
    }

    // A grammar rule: see Recognizer.
    internal sealed class GrammarRule<T> : Parser<Token, T>
    {
        private readonly Recognizer _recognizer;
        private readonly Prediction _prediction;
        private readonly TokenSet _follow;
        private readonly Parser<Token, T> _body;

        public readonly string Name;

        // the tokens that can start this rule
        public readonly TokenSet First;

        internal GrammarRule(Recognizer recognizer, string name, TokenSet first, Prediction prediction, TokenSet follow, Parser<Token, T> body)
        {
            _recognizer = recognizer;
            Name = name;
            First = first;
            _prediction = prediction;
            _follow = follow;
            _body = body;
        }

        // This invocation of the rule, declaring the tokens that may follow
        // it here, for error recovery. These are the FOLLOW sets of the
        // original ANTLR3 parser.
        public GrammarRule<T> FollowedBy(params TokenType[] follow)
        {
            return new GrammarRule<T>(_recognizer, Name, First, _prediction, TokenSet.Of(follow), _body);
        }

        // This rule, predicted by more than its first token.
        public GrammarRule<T> PredictedBy(Prediction prediction)
        {
            return new GrammarRule<T>(_recognizer, Name, First, prediction, _follow, _body);
        }

        public bool Predicts(ReadOnlySpan<Token> lookahead)
        {
            return _prediction != null ? _prediction(lookahead) : First.Contains(Decision.LA(lookahead, 1));
        }

        public override bool TryParse(ref ParseState<Token> state, ref PooledList<Expected<Token>> expecteds, out T result)
        {
            _recognizer.Enter(_follow);
            try
            {
                if (_body.TryParse(ref state, ref expecteds, out result))
                {
                    _recognizer.Exit();
                    return true;
                }
                _recognizer.SyntaxError(Recognizer.Current(ref state), ref state);
            }
            catch (NoViableAltException ex)
            {
                _recognizer.SyntaxError(ex.Token, ref state);
            }
            catch (PhonixException ex)
            {
                _recognizer.SemanticError(ex, ref state);
            }
            catch (ArgumentNullException) when (_recognizer.HasErrors)
            {
            }
            catch (NullReferenceException) when (_recognizer.HasErrors)
            {
            }
            catch
            {
                _recognizer.Exit();
                throw;
            }

            result = _recognizer.Exit() is T partial ? partial : default;
            return true;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    // Decisions: invoking rules optionally, repeatedly, or as one of several
    // alternatives. A decision involving a GrammarRule must use these (or
    // When), so that the rule is only entered if predicted; see Recognizer.
    // Token-led alternatives can use plain Pidgin parsers, which fail without
    // consuming input if their first token doesn't match.
    internal static class Decision
    {
        // ANTLR's LA(i): the type of the i'th upcoming token (from 1)
        public static TokenType LA(ReadOnlySpan<Token> lookahead, int i)
        {
            return LT(lookahead, i).Type;
        }

        // ANTLR's LT(i): the i'th upcoming token (from 1)
        public static Token LT(ReadOnlySpan<Token> lookahead, int i)
        {
            return i <= lookahead.Length ? lookahead[i - 1] : Token.Eof;
        }

        // the rule if it's predicted, else fail without consuming input
        public static Parser<Token, T> When<T>(GrammarRule<T> rule)
        {
            return new Guard<T>(rule.Predicts, rule);
        }

        // the parser if prediction holds, else fail without consuming input
        public static Parser<Token, T> When<T>(Prediction prediction, Parser<Token, T> parser)
        {
            return new Guard<T>(prediction, parser);
        }

        // When(rule), mapped
        public static Parser<Token, U> Alt<T, U>(GrammarRule<T> rule, Func<T, U> select)
        {
            return When(rule).Select(select);
        }

        // rule? (null if absent)
        public static Parser<Token, T> Opt<T>(GrammarRule<T> rule)
        {
            return Opt(When(rule));
        }

        // (...)? (null if absent)
        public static Parser<Token, T> Opt<T>(Parser<Token, T> parser)
        {
            return parser.Optional().Select(maybe => maybe.GetValueOrDefault());
        }

        // rule*, with an action for each
        public static Parser<Token, Unit> Star<T>(GrammarRule<T> rule, Action<T> each = null)
        {
            return new Loop<T>(When(rule), 0, each);
        }

        // (...)*, with an action for each
        public static Parser<Token, Unit> Star<T>(Parser<Token, T> parser, Action<T> each = null)
        {
            return new Loop<T>(parser, 0, each);
        }

        // rule+, with an action for each
        public static Parser<Token, Unit> Plus<T>(GrammarRule<T> rule, Action<T> each = null)
        {
            return new Loop<T>(When(rule), 1, each);
        }

        // (...)+, with an action for each
        public static Parser<Token, Unit> Plus<T>(Parser<Token, T> parser, Action<T> each = null)
        {
            return new Loop<T>(parser, 1, each);
        }

        // The alternative chosen by predictor, for decisions that need more
        // than one token of lookahead. Unlike the other decisions, a predictor
        // can report a syntax error at a token beyond the next one.
        public static Parser<Token, T> Decide<T>(Predictor predictor, params Parser<Token, T>[] alternatives)
        {
            return new Decider<T>(predictor, alternatives);
        }

        // Throw a syntax error at the i'th upcoming token.
        public static int NoViableAlt(ReadOnlySpan<Token> lookahead, int i)
        {
            throw new NoViableAltException(LT(lookahead, i));
        }

        // Run an action on a parser's result.
        public static Parser<Token, T> Do<T>(this Parser<Token, T> parser, Action<T> action)
        {
            return parser.Select(value =>
            {
                action(value);
                return value;
            });
        }

        private sealed class Guard<T> : Parser<Token, T>
        {
            private readonly Prediction _prediction;
            private readonly Parser<Token, T> _parser;

            public Guard(Prediction prediction, Parser<Token, T> parser)
            {
                _prediction = prediction;
                _parser = parser;
            }

            public override bool TryParse(ref ParseState<Token> state, ref PooledList<Expected<Token>> expecteds, out T result)
            {
                if (!_prediction(state.LookAhead(2)))
                {
                    state.SetError(Maybe.Just(Recognizer.Current(ref state)), false, state.Location, null);
                    result = default;
                    return false;
                }
                return _parser.TryParse(ref state, ref expecteds, out result);
            }
        }

        // Like Pidgin's Many/AtLeastOnce, but allows an iteration that consumes
        // no input: after a syntax error a rule may recover without consuming
        // anything (Recognizer guarantees progress on the next error).
        private sealed class Loop<T> : Parser<Token, Unit>
        {
            private readonly Parser<Token, T> _element;
            private readonly int _min;
            private readonly Action<T> _each;

            public Loop(Parser<Token, T> element, int min, Action<T> each)
            {
                _element = element;
                _min = min;
                _each = each;
            }

            public override bool TryParse(ref ParseState<Token> state, ref PooledList<Expected<Token>> expecteds, out Unit result)
            {
                result = Unit.Value;
                for (int count = 0; ; count++)
                {
                    var start = state.Location;
                    if (!_element.TryParse(ref state, ref expecteds, out var value))
                    {
                        // a failure part way through an element is an error, as
                        // is stopping short of the minimum
                        return state.Location == start && count >= _min;
                    }
                    _each?.Invoke(value);
                }
            }
        }

        private sealed class Decider<T> : Parser<Token, T>
        {
            private readonly Predictor _predictor;
            private readonly Parser<Token, T>[] _alternatives;

            public Decider(Predictor predictor, Parser<Token, T>[] alternatives)
            {
                _predictor = predictor;
                _alternatives = alternatives;
            }

            public override bool TryParse(ref ParseState<Token> state, ref PooledList<Expected<Token>> expecteds, out T result)
            {
                int alt = _predictor(state.LookAhead(4));
                return _alternatives[alt].TryParse(ref state, ref expecteds, out result);
            }
        }
    }
}
