using System;
using System.Collections.Generic;
using System.Linq;
using Phonix;

namespace Phonix.Test
{
    using NUnit.Framework;

    [TestFixture]
    public class SegmentTest
    {
        [Test]
        public void Ctor()
        {
            var test = new MutableSegment(Tier.Segment, FeatureMatrixTest.MatrixA, new Segment[] {});

            ClassicAssert.AreSame(Tier.Segment, test.Tier);
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixA, test.Matrix);
            ClassicAssert.AreEqual(0, test.Children.Count());
            ClassicAssert.AreEqual(0, test.Parents.Count());

            var test2 = new MutableSegment(Tier.Onset, FeatureMatrixTest.MatrixB, new Segment[] { test });

            ClassicAssert.AreSame(Tier.Onset, test2.Tier);
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixB, test2.Matrix);
            ClassicAssert.AreEqual(1, test2.Children.Count());
            ClassicAssert.AreEqual(1, test.Parents.Count());
            ClassicAssert.AreEqual(0, test2.Parents.Count());
        }

        [Test]
        public void Matrix()
        {
            var test = new MutableSegment(Tier.Segment, FeatureMatrixTest.MatrixA, new Segment[] {});

            test.Matrix = FeatureMatrixTest.MatrixB;
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixB, test.Matrix);

            try
            {
                test.Matrix = null;
                Assert.Fail("should have thrown exception");
            }
            catch (ArgumentNullException)
            {
            }
        }

        [Test]
        public void Children()
        {
            var midA = new MutableSegment(TierTest.MidA, FeatureMatrixTest.MatrixA, new Segment[] {});
            var midB = new MutableSegment(TierTest.MidB, FeatureMatrixTest.MatrixA, new Segment[] {});
            var top = new MutableSegment(TierTest.Top, FeatureMatrixTest.MatrixA, new Segment[] {});

            top.Children = new Segment[] { midA, midB };

            ClassicAssert.AreEqual(2, top.Children.Count());
            ClassicAssert.AreEqual(1, midA.Parents.Count());
            ClassicAssert.AreEqual(1, midB.Parents.Count());

            ClassicAssert.AreSame(top, midA.Parents.First());
            ClassicAssert.AreSame(top, midB.Parents.First());
            ClassicAssert.AreSame(midA, top.Children.First());
            ClassicAssert.AreSame(midB, top.Children.Last());

            top.Children = new Segment[] { midA };

            ClassicAssert.AreEqual(1, top.Children.Count());
            ClassicAssert.AreEqual(1, midA.Parents.Count());
            ClassicAssert.AreEqual(0, midB.Parents.Count());

            ClassicAssert.AreSame(top, midA.Parents.First());
            ClassicAssert.AreSame(midA, top.Children.Last());
        }

        [Test]
        public void Parents()
        {
            var bottom = new MutableSegment(TierTest.Bottom, FeatureMatrixTest.MatrixA, new Segment[] {});
            var midA = new MutableSegment(TierTest.MidA, FeatureMatrixTest.MatrixA, new Segment[] {});
            var midB = new MutableSegment(TierTest.MidB, FeatureMatrixTest.MatrixA, new Segment[] {});
            var top = new MutableSegment(TierTest.Top, FeatureMatrixTest.MatrixA, new Segment[] {});

            top.Children = new Segment[] { midA, midB };
            midA.Children = new Segment[] { bottom };
            midB.Children = new Segment[] { bottom };

            ClassicAssert.AreEqual(2, bottom.Parents.Count());
            ClassicAssert.AreEqual(1, midA.Parents.Count());
            ClassicAssert.AreEqual(1, midB.Parents.Count());
            ClassicAssert.AreEqual(0, top.Parents.Count());

            ClassicAssert.IsTrue(bottom.Parents.Contains(midA));
            ClassicAssert.IsTrue(bottom.Parents.Contains(midB));
            ClassicAssert.IsTrue(midA.Parents.Contains(top));
            ClassicAssert.IsTrue(midB.Parents.Contains(top));

            top.Children = new Segment[] { midA };

            ClassicAssert.AreEqual(2, bottom.Parents.Count());
            ClassicAssert.AreEqual(1, midA.Parents.Count());
            ClassicAssert.AreEqual(0, midB.Parents.Count());

            ClassicAssert.IsTrue(bottom.Parents.Contains(midA));
            ClassicAssert.IsTrue(bottom.Parents.Contains(midB));
            ClassicAssert.IsTrue(midA.Parents.Contains(top));
            ClassicAssert.IsFalse(midB.Parents.Contains(top));
        }

        [Test]
        public void Descendants()
        {
            var bottom = new MutableSegment(TierTest.Bottom, FeatureMatrixTest.MatrixA, new Segment[] {});
            var midA = new MutableSegment(TierTest.MidA, FeatureMatrixTest.MatrixA, new Segment[] { bottom });
            var midB = new MutableSegment(TierTest.MidB, FeatureMatrixTest.MatrixA, new Segment[] { bottom });
            var top = new MutableSegment(TierTest.Top, FeatureMatrixTest.MatrixA, new Segment[] { midA, midB });

            ClassicAssert.IsFalse(top.HasDescendant(TierTest.Top));
            ClassicAssert.IsTrue(top.HasDescendant(TierTest.MidA));
            ClassicAssert.IsTrue(top.HasDescendant(TierTest.MidB));
            ClassicAssert.IsTrue(top.HasDescendant(TierTest.Bottom));
            ClassicAssert.AreSame(top.FirstDescendant(TierTest.MidA), midA);
            ClassicAssert.AreSame(top.FirstDescendant(TierTest.MidB), midB);
            ClassicAssert.AreSame(top.FirstDescendant(TierTest.Bottom), bottom);

            ClassicAssert.IsFalse(midA.HasDescendant(TierTest.Top));
            ClassicAssert.IsFalse(midA.HasDescendant(TierTest.MidA));
            ClassicAssert.IsFalse(midA.HasDescendant(TierTest.MidB));
            ClassicAssert.IsTrue(midA.HasDescendant(TierTest.Bottom));
            ClassicAssert.AreSame(top.FirstDescendant(TierTest.Bottom), bottom);

            ClassicAssert.IsFalse(midB.HasDescendant(TierTest.Top));
            ClassicAssert.IsFalse(midB.HasDescendant(TierTest.MidA));
            ClassicAssert.IsFalse(midB.HasDescendant(TierTest.MidB));
            ClassicAssert.IsTrue(midB.HasDescendant(TierTest.Bottom));
            ClassicAssert.AreSame(top.FirstDescendant(TierTest.Bottom), bottom);

            ClassicAssert.IsFalse(bottom.HasDescendant(TierTest.Top));
            ClassicAssert.IsFalse(bottom.HasDescendant(TierTest.MidA));
            ClassicAssert.IsFalse(bottom.HasDescendant(TierTest.MidB));
            ClassicAssert.IsFalse(bottom.HasDescendant(TierTest.Bottom));
        }

        [Test]
        public void Ancestors()
        {
            var bottom = new MutableSegment(TierTest.Bottom, FeatureMatrixTest.MatrixA, new Segment[] {});
            var midA = new MutableSegment(TierTest.MidA, FeatureMatrixTest.MatrixA, new Segment[] { bottom });
            var midB = new MutableSegment(TierTest.MidB, FeatureMatrixTest.MatrixA, new Segment[] { bottom });
            var top = new MutableSegment(TierTest.Top, FeatureMatrixTest.MatrixA, new Segment[] { midA, midB });

            ClassicAssert.IsTrue(bottom.HasAncestor(TierTest.Top));
            ClassicAssert.IsTrue(bottom.HasAncestor(TierTest.MidA));
            ClassicAssert.IsTrue(bottom.HasAncestor(TierTest.MidB));
            ClassicAssert.IsFalse(bottom.HasAncestor(TierTest.Bottom));
            ClassicAssert.AreSame(bottom.FirstAncestor(TierTest.Top), top);
            ClassicAssert.AreSame(bottom.FirstAncestor(TierTest.MidA), midA);
            ClassicAssert.AreSame(bottom.FirstAncestor(TierTest.MidB), midB);

            ClassicAssert.IsTrue(midA.HasAncestor(TierTest.Top));
            ClassicAssert.IsFalse(midA.HasAncestor(TierTest.MidA));
            ClassicAssert.IsFalse(midA.HasAncestor(TierTest.MidB));
            ClassicAssert.IsFalse(midA.HasAncestor(TierTest.Bottom));
            ClassicAssert.AreSame(midA.FirstAncestor(TierTest.Top), top);

            ClassicAssert.IsTrue(midB.HasAncestor(TierTest.Top));
            ClassicAssert.IsFalse(midB.HasAncestor(TierTest.MidA));
            ClassicAssert.IsFalse(midB.HasAncestor(TierTest.MidB));
            ClassicAssert.IsFalse(midB.HasAncestor(TierTest.Bottom));
            ClassicAssert.AreSame(midB.FirstAncestor(TierTest.Top), top);

            ClassicAssert.IsFalse(top.HasAncestor(TierTest.Top));
            ClassicAssert.IsFalse(top.HasAncestor(TierTest.MidA));
            ClassicAssert.IsFalse(top.HasAncestor(TierTest.MidB));
            ClassicAssert.IsFalse(top.HasAncestor(TierTest.Bottom));
        }

        [Test]
        public void Detach()
        {
            var bottom = new MutableSegment(TierTest.Bottom, FeatureMatrixTest.MatrixA, new Segment[] {});
            var midA = new MutableSegment(TierTest.MidA, FeatureMatrixTest.MatrixA, new Segment[] { bottom });
            var midA2 = new MutableSegment(TierTest.MidA, FeatureMatrixTest.MatrixA, new Segment[] { bottom });
            var midB = new MutableSegment(TierTest.MidB, FeatureMatrixTest.MatrixA, new Segment[] { bottom });
            var top = new MutableSegment(TierTest.Top, FeatureMatrixTest.MatrixA, new Segment[] { midA, midA2, midB });

            bottom.Detach(TierTest.Top);

            // bottom should now be unattached
            ClassicAssert.IsFalse(bottom.HasAncestor(TierTest.MidA));
            ClassicAssert.IsFalse(bottom.HasAncestor(TierTest.MidB));
            ClassicAssert.IsFalse(bottom.HasAncestor(TierTest.Top));

            // midA and midB should be unaffected
            ClassicAssert.IsTrue(midA.HasAncestor(TierTest.Top));
            ClassicAssert.AreSame(top, midA.FirstAncestor(TierTest.Top));
            ClassicAssert.IsTrue(midA2.HasAncestor(TierTest.Top));
            ClassicAssert.AreSame(top, midA2.FirstAncestor(TierTest.Top));
            ClassicAssert.IsTrue(midB.HasAncestor(TierTest.Top));
            ClassicAssert.AreSame(top, midB.FirstAncestor(TierTest.Top));
        }
    }
}
