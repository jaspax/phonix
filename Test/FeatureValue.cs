using Phonix;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Phonix.Test
{
    using NUnit.Framework;

    [TestFixture]
    public class FeatureValueTest
    {
        [Test]
        public void Unary()
        {
            var fs = FeatureSetTest.GetTestSet();
            var un = fs.Get<UnaryFeature>("un");

            ClassicAssert.IsTrue(un.Value.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)));
            ClassicAssert.IsFalse(un.Value.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixB)));
        }

        [Test]
        public void Binary()
        {
            var fs = FeatureSetTest.GetTestSet();
            var bn = fs.Get<BinaryFeature>("bn");

            ClassicAssert.IsTrue(bn.PlusValue.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)));
            ClassicAssert.IsFalse(bn.PlusValue.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixC)));

            ClassicAssert.IsTrue(bn.MinusValue.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixC)));
            ClassicAssert.IsFalse(bn.MinusValue.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)));
        }

        [Test]
        public void Scalar()
        {
            var fs = FeatureSetTest.GetTestSet();
            var sc = fs.Get<ScalarFeature>("sc");

            // check that scalar feature values are the same every invocation
            ClassicAssert.AreSame(sc.Value(2), sc.Value(2));
            ClassicAssert.AreNotEqual(sc.Value(1), sc.Value(2));

            ClassicAssert.IsTrue(sc.Value(1).Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)));
            ClassicAssert.IsFalse(sc.Value(1).Matches(null, new MutableSegment(FeatureMatrixTest.MatrixB)));
        }

        [Test]
        public void Variable()
        {
            var fs = FeatureSetTest.GetTestSet();
            var bn = fs.Get<BinaryFeature>("bn");
            var ctx = new RuleContext();

            ClassicAssert.IsTrue(bn.VariableValue.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixA)));
            ClassicAssert.IsTrue(ctx.VariableFeatures.ContainsKey(bn));
            ClassicAssert.AreSame(ctx.VariableFeatures[bn], FeatureMatrixTest.MatrixA[bn]);

            ClassicAssert.IsTrue(bn.VariableValue.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixB)));
            ClassicAssert.IsFalse(bn.VariableValue.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixC)));
        }

        [Test]
        public void NodeExists()
        {
            var fs = FeatureSetTest.GetTestSet();
            var node = fs.Get<NodeFeature>("Node2");

            ClassicAssert.IsTrue(node.ExistsValue.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)));
            ClassicAssert.IsFalse(node.ExistsValue.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixB)));

            var root = fs.Get<NodeFeature>("ROOT");
            ClassicAssert.IsTrue(root.ExistsValue.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixA)));
            ClassicAssert.IsTrue(root.ExistsValue.Matches(null, new MutableSegment(FeatureMatrixTest.MatrixB)));
        }

        [Test]
        public void NodeVariable()
        {
            var fs = FeatureSetTest.GetTestSet();
            var node = fs.Get<NodeFeature>("Node2");
            var ctx = new RuleContext();

            ClassicAssert.IsTrue(node.VariableValue.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixA)));
            ClassicAssert.IsTrue(ctx.VariableNodes.ContainsKey(node));

            ClassicAssert.IsTrue(node.VariableValue.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixA)));
            ClassicAssert.IsFalse(node.VariableValue.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixB)));
            ClassicAssert.IsFalse(node.VariableValue.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixC)));

            foreach (var fv in node.VariableValue.CombineValues(ctx, null))
            {
                ClassicAssert.AreSame(FeatureMatrixTest.MatrixA[fv.Feature], fv);
            }

            var root = fs.Get<NodeFeature>("ROOT");
            ClassicAssert.IsTrue(root.VariableValue.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixA)));
            ClassicAssert.IsTrue(ctx.VariableNodes.ContainsKey(root));

            ClassicAssert.IsTrue(root.VariableValue.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixA)));
            ClassicAssert.IsFalse(root.VariableValue.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixB)));
            ClassicAssert.IsFalse(root.VariableValue.Matches(ctx, new MutableSegment(FeatureMatrixTest.MatrixC)));

            foreach (var fv in root.VariableValue.CombineValues(ctx, null))
            {
                ClassicAssert.AreSame(FeatureMatrixTest.MatrixA[fv.Feature], fv);
            }
        }

        [Test]
        public void NodeNull()
        {
            var fs = FeatureSetTest.GetTestSet();
            var node = fs.Get<NodeFeature>("Node2");

            var values = node.NullValue.CombineValues(null, null);
            ClassicAssert.AreEqual(node.Children.Count(), values.Count());
            foreach (var child in values)
            {
                ClassicAssert.AreEqual(child.Feature.NullValue, child);
            }
        }

        [Test]
        public void ScalarNotEqual()
        {
            var fs = FeatureSetTest.GetTestSet();
            var sc = fs.Get<ScalarFeature>("sc");
            var scNe = sc.NotEqual(1);
            FeatureMatrix fm;

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(0) });
            ClassicAssert.IsTrue(scNe.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(1) });
            ClassicAssert.IsFalse(scNe.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(2) });
            ClassicAssert.IsTrue(scNe.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] {});
            ClassicAssert.IsTrue(scNe.Matches(null, new MutableSegment(fm)));
        }

        [Test]
        public void ScalarGreaterThan()
        {
            var fs = FeatureSetTest.GetTestSet();
            var sc = fs.Get<ScalarFeature>("sc");
            var scGT = sc.GreaterThan(1);
            FeatureMatrix fm;

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(0) });
            ClassicAssert.IsFalse(scGT.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(1) });
            ClassicAssert.IsFalse(scGT.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(2) });
            ClassicAssert.IsTrue(scGT.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] {});
            ClassicAssert.IsFalse(scGT.Matches(null, new MutableSegment(fm)));
        }

        [Test]
        public void ScalarLessThan()
        {
            var fs = FeatureSetTest.GetTestSet();
            var sc = fs.Get<ScalarFeature>("sc");
            var scLT = sc.LessThan(1);
            FeatureMatrix fm;

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(0) });
            ClassicAssert.IsTrue(scLT.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(1) });
            ClassicAssert.IsFalse(scLT.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(2) });
            ClassicAssert.IsFalse(scLT.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] {});
            ClassicAssert.IsFalse(scLT.Matches(null, new MutableSegment(fm)));
        }

        [Test]
        public void ScalarGreaterThanOrEqual()
        {
            var fs = FeatureSetTest.GetTestSet();
            var sc = fs.Get<ScalarFeature>("sc");
            var scGTE = sc.GreaterThanOrEqual(1);
            FeatureMatrix fm;

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(0) });
            ClassicAssert.IsFalse(scGTE.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(1) });
            ClassicAssert.IsTrue(scGTE.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(2) });
            ClassicAssert.IsTrue(scGTE.Matches(null, new MutableSegment(fm)));

            fm = new FeatureMatrix(new FeatureValue[] {});
            ClassicAssert.IsFalse(scGTE.Matches(null, new MutableSegment(fm)));
        }

        [Test]
        public void ScalarLessThanOrEqual()
        {
            var fs = FeatureSetTest.GetTestSet();
            var sc = fs.Get<ScalarFeature>("sc");
            var scLTE = sc.LessThanOrEqual(1);
            FeatureMatrix fm;
            MutableSegment seg;

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(0) });
            seg = new MutableSegment(fm);
            ClassicAssert.IsTrue(scLTE.Matches(null, seg));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(1) });
            seg = new MutableSegment(fm);
            ClassicAssert.IsTrue(scLTE.Matches(null, seg));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(2) });
            seg = new MutableSegment(fm);
            ClassicAssert.IsFalse(scLTE.Matches(null, seg));

            fm = new FeatureMatrix(new FeatureValue[] {});
            seg = new MutableSegment(fm);
            ClassicAssert.IsFalse(scLTE.Matches(null, seg));
        }

        [Test]
        public void ScalarAdd()
        {
            var sc = new ScalarFeature("sc", 0, 2);
            var scAdd = sc.Add(1);
            FeatureMatrix fm;
            MutableSegment seg;

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(0) });
            seg = new MutableSegment(fm);
            ClassicAssert.AreSame(scAdd.CombineValues(null, seg).First(), sc.Value(1));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(1) });
            seg = new MutableSegment(fm);
            ClassicAssert.AreSame(scAdd.CombineValues(null, seg).First(), sc.Value(2));

            try
            {
                seg = new MutableSegment(FeatureMatrix.Empty);
                scAdd.CombineValues(null, seg).First();
                Assert.Fail("should have thrown exception combining with null value");
            }
            catch (InvalidScalarOpException)
            {
            }

            try
            {
                seg = new MutableSegment(new FeatureMatrix(new FeatureValue[] { sc.Value(2) }));
                scAdd.CombineValues(null, seg);
                Assert.Fail("should have thrown exception going out of range");
            }
            catch (ScalarValueRangeException)
            {
            }
        }

        [Test]
        public void ScalarSubtract()
        {
            var sc = new ScalarFeature("sc", 0, 2);
            var scSubtract = sc.Subtract(1);
            FeatureMatrix fm;
            MutableSegment seg;

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(1) });
            seg = new MutableSegment(fm);
            ClassicAssert.AreSame(scSubtract.CombineValues(null, seg).First(), sc.Value(0));

            fm = new FeatureMatrix(new FeatureValue[] { sc.Value(2) });
            seg = new MutableSegment(fm);
            ClassicAssert.AreSame(scSubtract.CombineValues(null, seg).First(), sc.Value(1));

            try
            {
                seg = new MutableSegment(FeatureMatrix.Empty);
                scSubtract.CombineValues(null, seg).First();
                Assert.Fail("should have thrown exception combining with null value");
            }
            catch (InvalidScalarOpException)
            {
            }

            try
            {
                seg = new MutableSegment(new FeatureMatrix(new FeatureValue[] { sc.Value(0) }));
                scSubtract.CombineValues(null, seg);
                Assert.Fail("should have thrown exception going out of range");
            }
            catch (ScalarValueRangeException)
            {
            }
        }
    }
}
