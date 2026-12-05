using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Phonix.Test
{
    using NUnit.Framework;

    [TestFixture]
    public class SymbolSetTest
    {
        public static SymbolSet GetTestSet()
        {
            SymbolSet ss = new SymbolSet();
            ss.Add(SymbolTest.SymbolA);
            ss.Add(SymbolTest.SymbolB);
            ss.Add(SymbolTest.SymbolC);
            return ss;
        }

        [Test]
        public void Add()
        {
            SymbolSet ss = new SymbolSet();
            ss.Add(SymbolTest.SymbolA);

            ClassicAssert.IsTrue(ss.BaseSymbols.ContainsKey(SymbolTest.SymbolA.Label));
            ClassicAssert.AreSame(SymbolTest.SymbolA, ss.BaseSymbols[SymbolTest.SymbolA.Label]);
            ClassicAssert.IsTrue(ss.BaseSymbols.ContainsValue(SymbolTest.SymbolA));
        }

        [Test]
        public void Spell()
        {
            SymbolSet ss = GetTestSet();
            ss.Add(new Symbol("z", FeatureMatrix.Empty));

            Symbol a = ss.Spell(FeatureMatrixTest.MatrixA);
            ClassicAssert.AreSame(a, SymbolTest.SymbolA);

            Symbol b = ss.Spell(FeatureMatrixTest.MatrixB);
            ClassicAssert.AreSame(b, SymbolTest.SymbolB);

            Symbol c = ss.Spell(FeatureMatrixTest.MatrixC);
            ClassicAssert.AreSame(c, SymbolTest.SymbolC);

            Symbol z = ss.Spell(FeatureMatrix.Empty);
            ClassicAssert.AreEqual("z", z.Label);

            var fms = new FeatureMatrix[] { FeatureMatrix.Empty, FeatureMatrixTest.MatrixA };
            var syms = ss.Spell(fms);

            ClassicAssert.AreEqual(2, syms.Count);
            ClassicAssert.AreSame(z, syms[0]);
            ClassicAssert.AreSame(a, syms[1]);
        }

        [Test]
        public void SpellException()
        {
            SymbolSet ss = new SymbolSet();
            Assert.Throws<SpellingException>(() => ss.Spell(FeatureMatrixTest.MatrixA));
        }

        [Test]
        public void Pronounce()
        {
            SymbolSet ss = GetTestSet();

            var list = ss.Pronounce("abc");

            ClassicAssert.AreEqual(3, list.Count);
            ClassicAssert.AreSame(SymbolTest.SymbolA.FeatureMatrix, list[0]);
            ClassicAssert.AreSame(SymbolTest.SymbolB.FeatureMatrix, list[1]);
            ClassicAssert.AreSame(SymbolTest.SymbolC.FeatureMatrix, list[2]);
        }

        [Test]
        public void PronounceTwo()
        {
            SymbolSet ss = GetTestSet();
            ss.Add(new Symbol("z!", FeatureMatrix.Empty));

            var list = ss.Pronounce("az!b");

            ClassicAssert.AreEqual(3, list.Count);
            ClassicAssert.AreSame(ss.BaseSymbols["a"].FeatureMatrix, list[0]);
            ClassicAssert.AreSame(ss.BaseSymbols["z!"].FeatureMatrix, list[1]);
            ClassicAssert.AreSame(ss.BaseSymbols["b"].FeatureMatrix, list[2]);
        }

        [Test]
        public void PronounceThree()
        {
            SymbolSet ss = GetTestSet();
            ss.Add(new Symbol("z!", FeatureMatrix.Empty));

            var list = ss.Pronounce("z!ab");

            ClassicAssert.AreEqual(3, list.Count);
            ClassicAssert.AreSame(ss.BaseSymbols["z!"].FeatureMatrix, list[0]);
            ClassicAssert.AreSame(ss.BaseSymbols["a"].FeatureMatrix, list[1]);
            ClassicAssert.AreSame(ss.BaseSymbols["b"].FeatureMatrix, list[2]);
        }

        [Test]
        public void PronounceException()
        {
            SymbolSet ss = new SymbolSet();
            ss.Add(SymbolTest.SymbolA);
            Assert.Throws<SpellingException>(() => ss.Pronounce("z"));
        }

        [Test]
        public void SymbolDefined()
        {
            int calledDefined = 0;
            Symbol gotSymbol = null;

            var ss = new SymbolSet();
            var ts = new Symbol("test", FeatureMatrixTest.MatrixA);

            ss.SymbolDefined += s => { calledDefined++; gotSymbol = s; };

            ss.Add(ts);

            ClassicAssert.AreEqual(1, calledDefined);
            ClassicAssert.AreSame(ts, gotSymbol);
        }

        [Test]
        public void SymbolRedefined()
        {
            int calledRedefined = 0;
            Symbol newSymbol = null;
            Symbol oldSymbol = null;

            var ss = new SymbolSet();
            var os = new Symbol("test", FeatureMatrixTest.MatrixA);
            var ns = new Symbol("test", FeatureMatrixTest.MatrixB);

            ss.SymbolRedefined += (old, newer) => { calledRedefined++; oldSymbol = old; newSymbol = newer; };

            ss.Add(os);
            ss.Add(ns);

            ClassicAssert.AreEqual(1, calledRedefined);
            ClassicAssert.AreSame(os, oldSymbol);
            ClassicAssert.AreSame(ns, newSymbol);
        }

        [Test]
        public void SymbolDuplicate()
        {
            int calledDuplicate = 0;
            Symbol newSymbol = null;
            Symbol oldSymbol = null;

            var ss = new SymbolSet();
            var os = new Symbol("y", FeatureMatrixTest.MatrixA);
            var ns = new Symbol("x", FeatureMatrixTest.MatrixA);

            ss.SymbolDuplicate += (old, newer) => { calledDuplicate++; oldSymbol = old; newSymbol = newer; };

            ss.Add(os);
            ss.Add(ns);

            ClassicAssert.AreEqual(1, calledDuplicate);
            ClassicAssert.AreNotSame(oldSymbol, newSymbol);
            ClassicAssert.IsTrue(oldSymbol == os || oldSymbol == ns);
            ClassicAssert.IsTrue(newSymbol == os || newSymbol == ns);
        }

        [Test]
        public void PronounceDiacritic()
        {
                SymbolSet ss = GetTestSet();
                ss.AddDiacritic(new Diacritic("+", FeatureMatrix.Empty));

                var list = ss.SplitSymbols("a+bc");

                ClassicAssert.AreEqual(3, list.Count);
                ClassicAssert.IsTrue(list[0] is CompositeSymbol);

                var compos = list[0] as CompositeSymbol;
                ClassicAssert.AreSame(ss.BaseSymbols["a"].FeatureMatrix, compos.BaseSymbol.FeatureMatrix);
                ClassicAssert.IsTrue(compos.Diacritics.Contains(ss.Diacritics["+"] as Diacritic));

                ClassicAssert.AreEqual(ss.BaseSymbols["a"].FeatureMatrix, list[0].FeatureMatrix);
                ClassicAssert.AreSame(ss.BaseSymbols["b"], list[1]);
                ClassicAssert.AreSame(ss.BaseSymbols["c"], list[2]);
        }

        [Test]
        public void PronounceDiacriticTwo()
        {
                SymbolSet ss = GetTestSet();
                ss.AddDiacritic(new Diacritic("+", FeatureMatrix.Empty));

                var list = ss.SplitSymbols("abc+");

                ClassicAssert.AreEqual(3, list.Count);
                ClassicAssert.IsTrue(list[2] is CompositeSymbol);

                var compos = list[2] as CompositeSymbol;
                ClassicAssert.AreSame(ss.BaseSymbols["c"].FeatureMatrix, compos.BaseSymbol.FeatureMatrix);
                ClassicAssert.IsTrue(compos.Diacritics.Contains(ss.Diacritics["+"] as Diacritic));

                ClassicAssert.AreSame(ss.BaseSymbols["a"], list[0]);
                ClassicAssert.AreSame(ss.BaseSymbols["b"], list[1]);
                ClassicAssert.AreEqual(ss.BaseSymbols["c"].FeatureMatrix, list[2].FeatureMatrix);
        }

        [Test]
        public void PronounceDiacriticThree()
        {
                SymbolSet ss = GetTestSet();
                ss.AddDiacritic(new Diacritic("+", FeatureMatrix.Empty));

                var list = ss.SplitSymbols("acac+");

                ClassicAssert.AreEqual(4, list.Count);
                ClassicAssert.IsTrue(list[3] is CompositeSymbol);

                var compos = list[3] as CompositeSymbol;
                ClassicAssert.AreSame(ss.BaseSymbols["c"].FeatureMatrix, compos.BaseSymbol.FeatureMatrix);
                ClassicAssert.IsTrue(compos.Diacritics.Contains(ss.Diacritics["+"] as Diacritic));

                ClassicAssert.AreSame(ss.BaseSymbols["a"], list[0]);
                ClassicAssert.AreSame(ss.BaseSymbols["c"], list[1]);
                ClassicAssert.AreEqual(ss.BaseSymbols["a"], list[2]);
        }

        [Test]
        public void SpellDiacritic()
        {
            SymbolSet ss = GetTestSet();
            ss.AddDiacritic(new Diacritic("+", new FeatureMatrix(
                            new FeatureValue[] { FeatureSetTest.GetTestSet().Get<UnaryFeature>("un2").Value })));

            var aPlusFvs = SymbolTest.SymbolA.FeatureMatrix.ToList();
            aPlusFvs.AddRange(ss.Diacritics["+"].FeatureMatrix);
            var aPlusFm = new FeatureMatrix(aPlusFvs);

            Symbol aPlus = ss.Spell(aPlusFm);
            ClassicAssert.IsTrue(aPlus is CompositeSymbol);
            ClassicAssert.AreEqual("a+", aPlus.Label);
            ClassicAssert.AreSame(SymbolTest.SymbolA, (aPlus as CompositeSymbol).BaseSymbol);
            ClassicAssert.IsTrue((aPlus as CompositeSymbol).Diacritics.Contains(ss.Diacritics["+"] as Diacritic));
        }

        [Test]
        public void SpellDiacriticException()
        {
            SymbolSet ss = GetTestSet();
            ss.AddDiacritic(new Diacritic("+", new FeatureMatrix(
                            new FeatureValue[] { FeatureSetTest.GetTestSet().Get<UnaryFeature>("un2").Value })));

            var notFoundFvs = SymbolTest.SymbolA.FeatureMatrix.ToList();
            notFoundFvs.Add(FeatureSetTest.GetTestSet().Get<ScalarFeature>("sc2").Value(5));
            var notFoundFm = new FeatureMatrix(notFoundFvs);

            Assert.Throws<SpellingException>(() => ss.Spell(notFoundFm));
        }

        // Spellings with diacritics (#26). Each diacritic overrides the values
        // it sets, so the order of diacritics matters.

        private static readonly BinaryFeature F1 = new BinaryFeature("sp1");
        private static readonly BinaryFeature F2 = new BinaryFeature("sp2");
        private static readonly BinaryFeature F3 = new BinaryFeature("sp3");

        private static FeatureMatrix Matrix(params FeatureValue[] values)
        {
            return new FeatureMatrix(values);
        }

        [Test]
        public void SpellWithOverridingDiacritics()
        {
            var ss = new SymbolSet();
            ss.Add(new Symbol("a", Matrix(F1.MinusValue, F2.MinusValue)));
            ss.AddDiacritic(new Diacritic("^", Matrix(F2.PlusValue)));
            ss.AddDiacritic(new Diacritic("!", Matrix(F1.PlusValue, F3.PlusValue)));
            ss.AddDiacritic(new Diacritic("~", Matrix(F3.MinusValue)));

            // `!` sets +sp3, which `~` must then override
            ClassicAssert.AreEqual("a!~", ss.Spell(Matrix(F1.PlusValue, F2.MinusValue, F3.MinusValue)).Label);
            ClassicAssert.AreEqual("a^!~", ss.Spell(Matrix(F1.PlusValue, F2.PlusValue, F3.MinusValue)).Label);
            ClassicAssert.AreEqual("a^!", ss.Spell(Matrix(F1.PlusValue, F2.PlusValue, F3.PlusValue)).Label);
        }

        [Test]
        public void SpellPrefersFewestDiacriticsThenEarliestSymbols()
        {
            var target = Matrix(F1.PlusValue, F2.PlusValue);
            var ss = new SymbolSet();
            ss.Add(new Symbol("a", Matrix(F1.MinusValue, F2.MinusValue)));
            ss.Add(new Symbol("b", Matrix(F1.PlusValue, F2.MinusValue)));
            ss.AddDiacritic(new Diacritic("^", Matrix(F2.PlusValue)));
            ss.AddDiacritic(new Diacritic("!", Matrix(F1.PlusValue)));

            // fewest diacritics, even on a later base symbol
            ClassicAssert.AreEqual("b^", ss.Spell(target).Label);
            // then the earliest base symbol, even with a later diacritic
            ss.AddDiacritic(new Diacritic("?", Matrix(F1.PlusValue, F2.PlusValue)));
            ClassicAssert.AreEqual("a?", ss.Spell(target).Label);
            // then the earliest diacritics
            ss.AddDiacritic(new Diacritic("=", Matrix(F1.PlusValue, F2.PlusValue)));
            ClassicAssert.AreEqual("a?", ss.Spell(target).Label);
        }

        [Test]
        public void SpellUnmatchedWithManyDiacritics()
        {
            // no diacritic sets -sp1, so nothing can spell it; finding that out
            // used to take time exponential in the number of diacritics
            var ss = new SymbolSet();
            ss.Add(new Symbol("a", Matrix(F1.PlusValue)));
            for (int i = 0; i < 40; i++)
            {
                var f = new BinaryFeature("many" + i);
                ss.AddDiacritic(new Diacritic(i.ToString(), Matrix(f.PlusValue)));
            }
            Assert.Throws<SpellingException>(() => ss.Spell(Matrix(F1.MinusValue)));
        }

        [Test]
        public void SpellOverridingChainWithManyUnrelatedDiacritics()
        {
            // Each of `1`..`5` sets a value that the next must override. The 40
            // other diacritics set values the target already has, so they
            // mustn't multiply the search (they used to: #26 review).
            var g = new BinaryFeature("chain-g");
            var h = Enumerable.Range(0, 5).Select(i => new BinaryFeature("chain-h" + i)).ToArray();
            var u = Enumerable.Range(0, 40).Select(i => new BinaryFeature("chain-u" + i)).ToArray();

            var ss = new SymbolSet();
            ss.Add(new Symbol("a", new FeatureMatrix(
                h.Select(f => f.MinusValue).Concat(u.Select(f => f.PlusValue)).Append(g.MinusValue))));
            foreach (var f in u)
            {
                ss.AddDiacritic(new Diacritic(f.Name, Matrix(f.PlusValue)));
            }
            ss.AddDiacritic(new Diacritic("1", Matrix(g.PlusValue, h[0].PlusValue)));
            for (int i = 1; i < 5; i++)
            {
                ss.AddDiacritic(new Diacritic((i + 1).ToString(), Matrix(h[i - 1].MinusValue, h[i].PlusValue)));
            }
            ss.AddDiacritic(new Diacritic("6", Matrix(h[4].MinusValue)));

            var target = new FeatureMatrix(
                h.Select(f => f.MinusValue).Concat(u.Select(f => f.PlusValue)).Append(g.PlusValue));
            ClassicAssert.AreEqual("a123456", ss.Spell(target).Label);
        }
    }
}
