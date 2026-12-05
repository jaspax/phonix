
using System;
using System.Collections.Generic;
using System.Linq;
using Phonix;

namespace Phonix.Test
{
    using NUnit.Framework;

    [TestFixture]
    public class MatrixMatcherTest
    {
        [Test]
        public void Ctor()
        {
            var test = new MatrixMatcher(FeatureMatrixTest.MatrixA);

            bool hasNull = false;
            foreach (FeatureValue fv in test)
            {
                ClassicAssert.AreSame(fv, FeatureMatrixTest.MatrixA[fv.Feature]);
                if (fv == fv.Feature.NullValue)
                {
                    hasNull = true;
                }
            }

            ClassicAssert.IsTrue(hasNull);
        }

        [Test]
        public void Match()
        {
            var test = new MatrixMatcher(FeatureMatrixTest.MatrixA);
            var test2 = new MatrixMatcher(FeatureMatrixTest.MatrixB);

            ClassicAssert.IsTrue(test.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)), "test matches A");
            ClassicAssert.IsFalse(test.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixB)), "test matches B");
            ClassicAssert.IsFalse(test.Matches(null, new MutableSegment(FeatureMatrix.Empty)), "test matches empty");

            ClassicAssert.IsFalse(test2.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)), "test2 matches A");
            ClassicAssert.IsTrue(test2.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixB)), "test2 matches B");
            ClassicAssert.IsFalse(test2.Matches(null, new MutableSegment(FeatureMatrix.Empty)), "test2 matches empty");

            ClassicAssert.IsTrue(MatrixMatcher.AlwaysMatches.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)), "ALWAYS matches A");
            ClassicAssert.IsTrue(MatrixMatcher.AlwaysMatches.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixB)), "ALWAYS matches B");
            ClassicAssert.IsTrue(MatrixMatcher.AlwaysMatches.Matches(null, new MutableSegment(FeatureMatrix.Empty)), "ALWAYS matches empty");
        }

        [Test]
        public void MatchVariable()
        {
            var fs = FeatureSetTest.GetTestSet();
            var un = fs.Get<UnaryFeature>("un");
            var sc = fs.Get<ScalarFeature>("sc");
            var test = new MatrixMatcher(new IMatchable[] { un.VariableValue, sc.VariableValue });
            var ctx = new RuleContext();

            ClassicAssert.IsTrue(test.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixA)), "test matches A");
            ClassicAssert.IsTrue(ctx.VariableFeatures.ContainsKey(un), "context has un value");
            ClassicAssert.IsTrue(ctx.VariableFeatures.ContainsKey(sc), "context has sc value");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixA[un], ctx.VariableFeatures[un], "context un equals A un");
            ClassicAssert.AreSame(FeatureMatrixTest.MatrixA[sc], ctx.VariableFeatures[sc], "context sc equals A sc");

            ClassicAssert.IsFalse(test.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixB)), "test matches B");
            ClassicAssert.IsFalse(test.Matches(ctx, new MutableSegment(FeatureMatrix.Empty)), "test matches empty");
        }

        [Test]
        public void MatchVariableException()
        {
            var fs = FeatureSetTest.GetTestSet();
            var un = fs.Get<UnaryFeature>("un");
            var sc = fs.Get<ScalarFeature>("sc");
            var test = new MatrixMatcher(new IMatchable[] { un.VariableValue, sc.VariableValue });

            // this should throw InvalidOperationException since the context is
            // null and there are variables
            Assert.Throws<InvalidOperationException>(
                () => test.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)));
        }

        [Test]
        public void MatchNode()
        {
            var fs = FeatureSetTest.GetTestSet();
            var node = fs.Get<NodeFeature>("Node1");
            var test = new MatrixMatcher(new IMatchable[] { node.ExistsValue });

            ClassicAssert.IsTrue(test.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)));

            var node2 = fs.Get<NodeFeature>("Node2");
            var test2 = new MatrixMatcher(new IMatchable[] { node2.ExistsValue });

            ClassicAssert.IsFalse(test2.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixB)));
        }

        [Test]
        public void MatchNodeVariable()
        {
            var fs = FeatureSetTest.GetTestSet();
            var node = fs.Get<NodeFeature>("Node1");
            var test = new MatrixMatcher(new IMatchable[] { node.VariableValue });
            var ctx = new RuleContext();

            ClassicAssert.IsTrue(test.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixA)), "test matches A");
            ClassicAssert.IsTrue(ctx.VariableNodes.ContainsKey(node), "context has node value");
            ClassicAssert.AreEqual(FeatureMatrixTest.MatrixA[node], ctx.VariableNodes[node], "context node equals A node");

            ClassicAssert.IsFalse(test.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixB)), "test matches B");
            ClassicAssert.IsFalse(test.Matches(ctx, new MutableSegment(FeatureMatrix.Empty)), "test matches empty");
        }

    }
}
