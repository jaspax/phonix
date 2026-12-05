using System;
using System.Collections.Generic;
using System.Linq;
using Phonix;

namespace Phonix.Test
{
    using NUnit.Framework;

    [TestFixture]
    public class TierTest
    {
        public static Tier Bottom = new Tier("Bottom", new Tier[] {});
        public static Tier MidA = new Tier("MidA", new Tier[] { Bottom });
        public static Tier MidB = new Tier("MidB", new Tier[] { Bottom });
        public static Tier Top = new Tier("Top", new Tier[] { MidA, MidB });

        [Test]
        public void Ctor()
        {
            var tier = new Tier("test", new Tier[] {});

            ClassicAssert.AreEqual("test", tier.Name);
            ClassicAssert.AreEqual(0, tier.Parents.Count());
            ClassicAssert.AreEqual(0, tier.Children.Count());

            var tier2 = new Tier("test2", new Tier[] { tier });
            ClassicAssert.AreEqual("test2", tier2.Name);
            ClassicAssert.AreEqual(0, tier2.Parents.Count());
            ClassicAssert.AreEqual(1, tier2.Children.Count());

            // the original tier should now have a parent
            ClassicAssert.AreEqual(1, tier.Parents.Count());
        }

        [Test]
        public void HasParent()
        {
            ClassicAssert.IsTrue(Bottom.HasParent(MidA));
            ClassicAssert.IsTrue(Bottom.HasParent(MidB));
            ClassicAssert.IsTrue(MidA.HasParent(Top));
            ClassicAssert.IsTrue(MidB.HasParent(Top));

            ClassicAssert.IsFalse(Bottom.HasParent(Top));
            ClassicAssert.IsFalse(Top.HasParent(Bottom));
            ClassicAssert.IsFalse(Top.HasParent(MidA));
            ClassicAssert.IsFalse(Top.HasParent(MidB));
            ClassicAssert.IsFalse(Top.HasParent(null));
        }

        [Test]
        public void HasChild()
        {
            ClassicAssert.IsTrue(Top.HasChild(MidA));
            ClassicAssert.IsTrue(Top.HasChild(MidB));
            ClassicAssert.IsTrue(MidA.HasChild(Bottom));
            ClassicAssert.IsTrue(MidB.HasChild(Bottom));

            ClassicAssert.IsFalse(Top.HasChild(Bottom));
            ClassicAssert.IsFalse(Bottom.HasChild(Top));
            ClassicAssert.IsFalse(Bottom.HasChild(MidA));
            ClassicAssert.IsFalse(Bottom.HasChild(MidB));
            ClassicAssert.IsFalse(Bottom.HasChild(null));
        }

        [Test]
        public void AncestorMatcher()
        {
            var bottom = new Segment(Bottom, FeatureMatrix.Empty, new Segment[] {});
            var midA = new Segment(MidA, FeatureMatrix.Empty, new Segment[] { bottom });
            var midB = new Segment(MidB, FeatureMatrix.Empty, new Segment[] { bottom });
            var top = new Segment(Top, FeatureMatrix.Empty, new Segment[] { midA, midB });

            ClassicAssert.IsFalse(Bottom.AncestorMatcher.Matches(null, bottom));
            ClassicAssert.IsTrue(MidA.AncestorMatcher.Matches(null, bottom));
            ClassicAssert.IsTrue(MidB.AncestorMatcher.Matches(null, bottom));
            ClassicAssert.IsTrue(Top.AncestorMatcher.Matches(null, bottom));

            ClassicAssert.IsFalse(Bottom.AncestorMatcher.Matches(null, midA));
            ClassicAssert.IsFalse(MidA.AncestorMatcher.Matches(null, midA));
            ClassicAssert.IsFalse(MidB.AncestorMatcher.Matches(null, midA));
            ClassicAssert.IsTrue(Top.AncestorMatcher.Matches(null, midA));

            ClassicAssert.IsFalse(Bottom.AncestorMatcher.Matches(null, midB));
            ClassicAssert.IsFalse(MidA.AncestorMatcher.Matches(null, midB));
            ClassicAssert.IsFalse(MidB.AncestorMatcher.Matches(null, midB));
            ClassicAssert.IsTrue(Top.AncestorMatcher.Matches(null, midB));

            ClassicAssert.IsFalse(Bottom.AncestorMatcher.Matches(null, top));
            ClassicAssert.IsFalse(MidA.AncestorMatcher.Matches(null, top));
            ClassicAssert.IsFalse(MidB.AncestorMatcher.Matches(null, top));
            ClassicAssert.IsFalse(Top.AncestorMatcher.Matches(null, top));
        }
    }
}
