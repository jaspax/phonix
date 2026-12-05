using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;

namespace Phonix
{
    public class SymbolSet : IEnumerable<Symbol>
    {
        internal readonly SymbolTable BaseSymbols = new SymbolTable();
        internal readonly SymbolTable Diacritics = new SymbolTable();

        private readonly Dictionary<FeatureMatrix, Symbol> _symbolCache = new Dictionary<FeatureMatrix, Symbol>();
        // spellings that need diacritics, or null for a matrix with no spelling
        private readonly Dictionary<FeatureMatrix, Symbol> _spellingCache = new Dictionary<FeatureMatrix, Symbol>();

        public event Action<Symbol> SymbolDefined;
        public event Action<Symbol, Symbol> SymbolRedefined;
        public event Action<Symbol, Symbol> SymbolDuplicate;

        public SymbolSet()
        {
            // add null event handlers
            SymbolDefined += (s) => {};
            SymbolRedefined += (s1, s2) => {};
            SymbolDuplicate += (s1, s2) => {};
            
            // Handle events coming from symbol tables
            BaseSymbols.SymbolDefined += s => SymbolDefined(s);
            BaseSymbols.SymbolRedefined += (s1, s2) => SymbolRedefined(s1, s2);
            BaseSymbols.SymbolDuplicate += (s1, s2) => SymbolDuplicate(s1, s2);

            Diacritics.SymbolDefined += s => SymbolDefined(s);
            Diacritics.SymbolRedefined += (s1, s2) => SymbolRedefined(s1, s2);
            Diacritics.SymbolDuplicate += (s1, s2) => SymbolDuplicate(s1, s2);
        }

        public int Count
        {
            get
            {
                return BaseSymbols.Count + Diacritics.Count;
            }
        }

#region IEnumerable members

        public IEnumerator<Symbol> GetEnumerator()
        {
            foreach (Symbol s in BaseSymbols.Values)
            {
                yield return s;
            }
            foreach (Symbol s in Diacritics.Values)
            {
                yield return s;
            }
            yield break;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

#endregion

        public void Add(Symbol s)
        {
            BaseSymbols.Add(s);
            _symbolCache[s.FeatureMatrix] = s;
            _spellingCache.Clear();
        }

        public void AddDiacritic(Diacritic d)
        {
            Diacritics.Add(d);
            _spellingCache.Clear();
        }

        public Symbol Spell(FeatureMatrix matrix)
        {
            var sym = TrySpell(matrix);
            if (sym == null)
            {
                throw new SpellingException("Unable to match any symbol to " + matrix);
            }
            return sym;
        }

        // Like Spell(), but returns null if no symbol matches
        public Symbol TrySpell(FeatureMatrix matrix)
        {
            Symbol sym;
            if (_symbolCache.TryGetValue(matrix, out sym))
            {
                return sym;
            }
            if (!_spellingCache.TryGetValue(matrix, out sym))
            {
                sym = SpellWithDiacritics(matrix);
                _spellingCache[matrix] = sym;
            }
            return sym;
        }

        public List<Symbol> Spell(IEnumerable<FeatureMatrix> segments)
        {
            return segments.ToList().ConvertAll(fm => this.Spell(fm));
        }

        // Spells `target` as a base symbol followed by diacritics, or returns
        // null if no such spelling exists. Each diacritic overrides the values
        // of the features it sets, so later diacritics override earlier ones.
        //
        // The spelling chosen uses as few diacritics as possible; among those,
        // the earliest base symbol, then the earliest diacritics in the order
        // they were declared. (This is the spelling that trying every base
        // symbol with every sequence of 1, 2, ... diacritics finds first, but
        // that search takes time exponential in the number of diacritics,
        // which made spelling a segment with no spelling hang: #26.)
        //
        // Sets of features are bit masks over Feature.Index. Think of a
        // spelling from its last diacritic backwards: the last diacritic must
        // agree with the target on every feature it sets; each earlier one
        // must agree on every feature it sets that no later diacritic sets;
        // and the base symbol must agree on every feature no diacritic sets.
        // So all that matters about a sequence of diacritics is the set of
        // features it covers, and the sets of features that can be covered
        // with k diacritics are found breadth-first, base symbol aside.
        //
        // Only some features matter: those on which a base symbol that could
        // be spelled differs from the target, and those that a diacritic which
        // sets a feature that matters sets wrongly (a later diacritic must
        // cover them). Recording others in the sets would only multiply them
        // with every diacritic that sets nothing that matters, which a
        // shortest spelling never uses.
        private Symbol SpellWithDiacritics(FeatureMatrix target)
        {
            var diacritics = Diacritics.Values.Cast<Diacritic>().ToList();
            var sets = diacritics.ConvertAll(d => FeatureMask(d.FeatureMatrix));
            var conflicts = diacritics.ConvertAll(d => ConflictMask(d.FeatureMatrix, target));

            // The features that some sequence can cover: keep adding any
            // diacritic that fits until none adds anything. A base symbol has a
            // spelling only if it differs from the target just in these.
            var closure = BigInteger.Zero;
            bool grew = true;
            while (grew)
            {
                grew = false;
                for (int i = 0; i < diacritics.Count; i++)
                {
                    if (IsSubset(conflicts[i], closure) && !IsSubset(sets[i], closure))
                    {
                        closure |= sets[i];
                        grew = true;
                    }
                }
            }

            var candidates = BaseSymbols.Values
                .Where(b => IsSubset(DifferenceMask(b.FeatureMatrix, target), closure))
                .ToList();
            if (candidates.Count == 0)
            {
                return null;
            }

            var relevant = BigInteger.Zero;
            foreach (var b in candidates)
            {
                relevant |= DifferenceMask(b.FeatureMatrix, target);
            }
            var useful = new List<int>();
            grew = true;
            while (grew)
            {
                grew = false;
                for (int i = 0; i < diacritics.Count; i++)
                {
                    if (!useful.Contains(i) && IsSubset(conflicts[i], closure) && !(sets[i] & relevant).IsZero)
                    {
                        useful.Add(i);
                        relevant |= conflicts[i];
                        grew = true;
                    }
                }
            }

            // reachable[k]: the sets of relevant features first coverable with
            // k diacritics.
            var reachable = new List<List<BigInteger>> { new List<BigInteger> { BigInteger.Zero } };
            var seen = new HashSet<BigInteger> { BigInteger.Zero };
            Func<FeatureMatrix, int, bool> spellableWith = (matrix, k) =>
            {
                var diff = DifferenceMask(matrix, target);
                return reachable.Take(k + 1).Any(layer => layer.Any(covered => IsSubset(diff, covered)));
            };

            while (true)
            {
                var layer = new List<BigInteger>();
                foreach (var covered in reachable.Last())
                {
                    foreach (int i in useful)
                    {
                        if (IsSubset(conflicts[i], covered))
                        {
                            var next = (covered | sets[i]) & relevant;
                            if (seen.Add(next))
                            {
                                layer.Add(next);
                            }
                        }
                    }
                }
                if (layer.Count == 0)
                {
                    return null; // unreachable: every candidate is spellable by now
                }
                reachable.Add(layer);
                int count = reachable.Count - 1;

                var baseSymbol = candidates.FirstOrDefault(b => spellableWith(b.FeatureMatrix, count));
                if (baseSymbol == null)
                {
                    continue;
                }

                // Choose each diacritic in turn: the earliest one after which
                // the rest can still be spelled with the remaining number.
                var chosen = new List<Diacritic>();
                var matrix = baseSymbol.FeatureMatrix;
                for (int remaining = count - 1; remaining >= 0; remaining--)
                {
                    foreach (var d in diacritics)
                    {
                        var next = new FeatureMatrix(matrix.Concat(d.FeatureMatrix));
                        if (!chosen.Contains(d) && spellableWith(next, remaining))
                        {
                            chosen.Add(d);
                            matrix = next;
                            break;
                        }
                    }
                }

                var spelling = new CompositeSymbol(baseSymbol, chosen.ToArray());
                Debug.Assert(chosen.Count == count && spelling.FeatureMatrix.Equals(target));
                return spelling;
            }
        }

        private static bool IsSubset(BigInteger features, BigInteger of)
        {
            return (features & of) == features;
        }

        // the features that `matrix` sets
        private static BigInteger FeatureMask(FeatureMatrix matrix)
        {
            var mask = BigInteger.Zero;
            foreach (var fv in matrix)
            {
                mask |= BigInteger.One << fv.Feature.Index;
            }
            return mask;
        }

        // the features that `matrix` sets to a value other than the target's
        private static BigInteger ConflictMask(FeatureMatrix matrix, FeatureMatrix target)
        {
            var mask = BigInteger.Zero;
            foreach (var fv in matrix)
            {
                if (target[fv.Feature] != fv)
                {
                    mask |= BigInteger.One << fv.Feature.Index;
                }
            }
            return mask;
        }

        // the features on which `matrix` and the target differ
        private static BigInteger DifferenceMask(FeatureMatrix matrix, FeatureMatrix target)
        {
            return ConflictMask(matrix, target) | ConflictMask(target, matrix);
        }

        public List<Symbol> SplitSymbols(string word)
        {
            var list = new List<Symbol>();

            // diacritics follow the base symbol. so match as many base symbols
            // as you can, then diacritics, then repeat. if we ever match zero
            // base symbols, then we have bad input.
            while (word.Length > 0)
            {
                var baseSymbols = BaseSymbols.TakeSymbols(word, out word);
                if (baseSymbols.Count == 0)
                {
                    // bad mojo--couldn't recognize any symbols here
                    throw new SpellingException("Couldn't find symbol to match '" + word + "'");
                }
                list.AddRange(baseSymbols);

                if (word.Length > 0)
                {
                    var lastSymbol = list.Last();
                    list.RemoveAt(list.Count - 1);

                    var diacritics = Diacritics.TakeSymbols(word, out word).ConvertAll(s => s as Diacritic);
                    list.Add(new CompositeSymbol(lastSymbol, diacritics.ToArray()));
                }
            }

            return list;
        }

        public List<FeatureMatrix> Pronounce(string word)
        {
            return SplitSymbols(word).ConvertAll(s => s.FeatureMatrix);
        }

        internal class SymbolTable : Dictionary<string, Symbol>
        {
            public event Action<Symbol> SymbolDefined;
            public event Action<Symbol, Symbol> SymbolRedefined;
            public event Action<Symbol, Symbol> SymbolDuplicate;

            private int _longestSymbol = 0;

            public SymbolTable()
            {
                // add null event handlers
                SymbolDefined += (s) => {};
                SymbolRedefined += (s1, s2) => {};
                SymbolDuplicate += (s1, s2) => {};
            }

            public void Add(Symbol s)
            {
                if (s == null)
                {
                    throw new ArgumentNullException("s");
                }

                SymbolDefined(s);

                if (this.ContainsKey(s.Label))
                {
                    SymbolRedefined(this[s.Label], s);
                }

                foreach (var existing in Values)
                {
                    if (existing.FeatureMatrix.Equals(s.FeatureMatrix))
                    {
                        SymbolDuplicate(existing, s);
                    }
                }

                if (s.Label.Length > _longestSymbol)
                {
                    _longestSymbol = s.Label.Length;
                }

                this[s.Label] = s;
            }

            // Take as many symbols as are recognized can from `word`, and return
            // them. The out param `leftover` contains the unrecognized portion of
            // `word`.
            public List<Symbol> TakeSymbols(string word, out string leftover)
            {
                var list = new List<Symbol>();

                // search through the symbols for the input word, taking the longest
                // possible existing symbol every time

                while (word.Length > 0)
                {
                    string symbol = word.Substring(0, Math.Min(_longestSymbol, word.Length));
                    while (symbol.Length > 0 && !this.ContainsKey(symbol)) 
                    {
                        symbol = symbol.Substring(0, symbol.Length - 1);
                    }

                    if (symbol.Length == 0)
                    {
                        // we can't find any more symbols in this string
                        break;
                    }

                    list.Add(this[symbol]);

                    word = word.Substring(symbol.Length);
                }

                leftover = word;
                return list;
            }
        }
    }
}
