using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Phonix.Test
{
    using NUnit.Framework;

    [TestFixture]
    public class MutableSegmentEnumeratorTest
    {
        [Test]
        public void InsertBefore()
        {
            var word = WordTest.GetTestWord();
            var iter = word.Slice(Direction.Rightward).GetEnumerator();
            iter.MoveNext();

            var slice = iter.Current;
            var sliceIter = slice.GetMutableEnumerator();

            try
            {
                sliceIter.InsertBefore(new MutableSegment(FeatureMatrixTest.MatrixC));
                Assert.Fail("should have thrown exception");
            }
            catch (InvalidOperationException)
            {
            }

            ClassicAssert.IsTrue(sliceIter.MoveNext(), "first MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixA, sliceIter.Current.Matrix);
            sliceIter.InsertBefore(new MutableSegment(FeatureMatrixTest.MatrixC));

            ClassicAssert.IsTrue(sliceIter.MoveNext(), "second MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixB, sliceIter.Current.Matrix);
            sliceIter.InsertBefore(new MutableSegment(FeatureMatrixTest.MatrixC));

            ClassicAssert.IsTrue(sliceIter.MoveNext(), "third MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixC, sliceIter.Current.Matrix);
            sliceIter.InsertBefore(new MutableSegment(FeatureMatrixTest.MatrixC));

            ClassicAssert.IsFalse(sliceIter.MoveNext(), "last MoveNext()");
            sliceIter.InsertBefore(new MutableSegment(FeatureMatrixTest.MatrixC));

            iter = word.Slice(Direction.Rightward).GetEnumerator();
            iter.MoveNext();
            ClassicAssert.AreEqual("cacbccc", WordTest.SpellSlice(iter.Current));
        }

        [Test]
        public void InsertAfter()
        {
            var word = WordTest.GetTestWord();
            var iter = word.Slice(Direction.Rightward).GetEnumerator();
            iter.MoveNext();

            var slice = iter.Current;
            var sliceIter = slice.GetMutableEnumerator();

            sliceIter.InsertAfter(new MutableSegment(FeatureMatrixTest.MatrixC));
            ClassicAssert.IsTrue(sliceIter.MoveNext(), "zeroeth MoveNext() (inserted before starting)");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixC, sliceIter.Current.Matrix);

            ClassicAssert.IsTrue(sliceIter.MoveNext(), "first MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixA, sliceIter.Current.Matrix);
            sliceIter.InsertAfter(new MutableSegment(FeatureMatrixTest.MatrixC));
            ClassicAssert.IsTrue(sliceIter.MoveNext(), "second MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixC, sliceIter.Current.Matrix);

            ClassicAssert.IsTrue(sliceIter.MoveNext(), "third MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixB, sliceIter.Current.Matrix);
            sliceIter.InsertAfter(new MutableSegment(FeatureMatrixTest.MatrixC));
            ClassicAssert.IsTrue(sliceIter.MoveNext(), "fourth MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixC, sliceIter.Current.Matrix);

            ClassicAssert.IsTrue(sliceIter.MoveNext(), "fifth MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixC, sliceIter.Current.Matrix);
            sliceIter.InsertAfter(new MutableSegment(FeatureMatrixTest.MatrixC));
            ClassicAssert.IsTrue(sliceIter.MoveNext(), "sixth MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixC, sliceIter.Current.Matrix);

            ClassicAssert.IsFalse(sliceIter.MoveNext(), "last MoveNext()");

            try
            {
                sliceIter.InsertAfter(new MutableSegment(FeatureMatrixTest.MatrixC));
                Assert.Fail("should have thrown exception");
            }
            catch (InvalidOperationException)
            {
            }

            iter = word.Slice(Direction.Rightward).GetEnumerator();
            iter.MoveNext();
            ClassicAssert.AreEqual("cacbccc", WordTest.SpellSlice(iter.Current));
        }

        [Test]
        public void Delete()
        {
            var word = WordTest.GetTestWord();
            var iter = word.Slice(Direction.Rightward).GetEnumerator();
            iter.MoveNext();

            var slice = iter.Current;
            var sliceIter = slice.GetMutableEnumerator();

            ClassicAssert.IsTrue(sliceIter.MoveNext(), "first MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixA, sliceIter.Current.Matrix);
            sliceIter.Delete();

            ClassicAssert.IsTrue(sliceIter.MoveNext(), "second MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixB, sliceIter.Current.Matrix);
            sliceIter.Delete();

            ClassicAssert.IsTrue(sliceIter.MoveNext(), "third MoveNext()");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixC, sliceIter.Current.Matrix);
            sliceIter.Delete();

            ClassicAssert.IsFalse(sliceIter.MoveNext(), "last MoveNext()");

            iter = word.Slice(Direction.Rightward).GetEnumerator();
            ClassicAssert.IsFalse(iter.MoveNext());
        }
    }
}

