using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Phonix.Test
{
    using NUnit.Framework;

    [TestFixture]
    public class SegmentEnumeratorTest
    {
        [Test]
        public void MoveNextPrev()
        {
            var word = WordTest.GetTestWord();
            var slice = word.Slice(Direction.Rightward).GetEnumerator();
            slice.MoveNext();
            var iter = slice.Current.GetEnumerator();

            try
            {
                Assert.Fail("should not be able to access iter.Current" + iter.Current);
            }
            catch (InvalidOperationException)
            {
            }

            // should be able to MoveNext three times
            ClassicAssert.IsTrue(iter.MoveNext());
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixA, iter.Current.Matrix);
            ClassicAssert.IsTrue(iter.MoveNext());
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixB, iter.Current.Matrix);
            ClassicAssert.IsTrue(iter.MoveNext());
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixC, iter.Current.Matrix);
            ClassicAssert.IsFalse(iter.MoveNext());
            ClassicAssert.IsFalse(iter.MoveNext()); // check that this MoveNext()=false repeats

            try
            {
                Assert.Fail("should not be able to access iter.Current" + iter.Current);
            }
            catch (InvalidOperationException)
            {
            }

            // should be able to MovePrev three times
            ClassicAssert.IsTrue(iter.MovePrev());
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixC, iter.Current.Matrix);
            ClassicAssert.IsTrue(iter.MovePrev());
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixB, iter.Current.Matrix);
            ClassicAssert.IsTrue(iter.MovePrev());
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixA, iter.Current.Matrix);
            ClassicAssert.IsFalse(iter.MovePrev());
            ClassicAssert.IsFalse(iter.MovePrev()); // check that this MovePrev()=false repeats

            try
            {
                Assert.Fail("should not be able to access iter.Current" + iter.Current);
            }
            catch (InvalidOperationException)
            {
            }

            // should be able to MoveNext again after moving back
            ClassicAssert.IsTrue(iter.MoveNext());
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixA, iter.Current.Matrix);
            ClassicAssert.IsTrue(iter.MoveNext());
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixB, iter.Current.Matrix);
            ClassicAssert.IsTrue(iter.MoveNext());
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixC, iter.Current.Matrix);
            ClassicAssert.IsFalse(iter.MoveNext());

        }
    }
}
