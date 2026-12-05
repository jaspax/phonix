using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Phonix.Test
{
    using NUnit.Framework;

    [TestFixture]
    public class SymbolTest
    {
        private static Symbol _symbolA;
        public static Symbol SymbolA
        {
            get
            {
                if (_symbolA == null)
                {
                    _symbolA = new Symbol("a", FeatureMatrixTest.MatrixA);
                }
                return _symbolA;
            }
        }

        private static Symbol _symbolB;
        public static Symbol SymbolB
        {
            get
            {
                if (_symbolB == null)
                {
                    _symbolB = new Symbol("b", FeatureMatrixTest.MatrixB);
                }
                return _symbolB;
            }
        }

        private static Symbol _symbolC;
        public static Symbol SymbolC
        {
            get
            {
                if (_symbolC == null)
                {
                    _symbolC = new Symbol("c", FeatureMatrixTest.MatrixC);
                }
                return _symbolC;
            }
        }

        [Test]
        public void Ctor()
        {
            Symbol s = new Symbol("s", FeatureMatrixTest.MatrixA);

            ClassicAssert.AreSame(FeatureMatrixTest.MatrixA, s.FeatureMatrix);
            ClassicAssert.AreEqual("s", s.Label);
            ClassicAssert.AreSame(s.Label, s.ToString());
        }

        [Test]
        public void Matches()
        {
            Symbol s = SymbolA;

            ClassicAssert.IsTrue(s.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)));
            ClassicAssert.IsFalse(s.Matches(null, new MutableSegment(FeatureMatrix.Empty)));
        }

        [Test]
        public void Combine()
        {
            Symbol s = SymbolA;

            var seg = new MutableSegment(FeatureMatrix.Empty);
            s.Combine(null, seg);
            ClassicAssert.AreSame(s.FeatureMatrix, seg.Matrix);

            seg = new MutableSegment(FeatureMatrixTest.MatrixA);
            s.Combine(null, seg);
            ClassicAssert.AreSame(s.FeatureMatrix, seg.Matrix);
        }
    }
}
