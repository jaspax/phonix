using System;
using System.Collections.Generic;
using System.Linq;
using Phonix;

namespace Phonix.Test
{
    using NUnit.Framework;

    [TestFixture]
    public class FeatureTest
    {
        private const string TEST = "Test";

        public class TestFeature : Feature
        {
            public TestFeature(string name)
                : base(name)
            {
            }
        }

        [Test]
        public void Base()
        {
            Feature f = new TestFeature(TEST);

            ClassicAssert.AreEqual(TEST, f.Name);
            ClassicAssert.AreEqual(f.Name, f.ToString());

            ClassicAssert.IsNotNull(f.NullValue);
            ClassicAssert.AreSame(f, ((FeatureValue) f.NullValue).Feature);
            ClassicAssert.AreEqual("*" + TEST, f.NullValue.ToString());

            ClassicAssert.IsNotNull(f.VariableValue);
            ClassicAssert.AreEqual("$" + TEST, f.VariableValue.ToString());
        }

        [Test]
        public void Unary()
        {
            UnaryFeature f = new UnaryFeature(TEST);

            ClassicAssert.IsNotNull(f.Value);
            ClassicAssert.AreSame(f, f.Value.Feature);
            ClassicAssert.AreEqual(TEST, f.Value.ToString());
        }

        [Test]
        public void Binary()
        {
            BinaryFeature f = new BinaryFeature(TEST);

            ClassicAssert.IsNotNull(f.PlusValue);
            ClassicAssert.AreSame(f, f.PlusValue.Feature);
            ClassicAssert.AreEqual("+" + TEST, f.PlusValue.ToString());

            ClassicAssert.IsNotNull(f.MinusValue);
            ClassicAssert.AreSame(f, f.MinusValue.Feature);
            ClassicAssert.AreEqual("-" + TEST, f.MinusValue.ToString());
        }

        [Test]
        public void Scalar()
        {
            ScalarFeature f = new ScalarFeature(TEST);
            const int value = 3;

            var fv = f.Value(value);
            ClassicAssert.IsNotNull(fv);
            ClassicAssert.AreSame(f, fv.Feature);
            ClassicAssert.AreEqual(String.Format("{0}={1}", TEST, value), fv.ToString());

            var fv2 = f.Value(value);
            ClassicAssert.IsNotNull(fv2);
            ClassicAssert.AreSame(fv, fv2);
        }

        [Test]
        public void ScalarBounds()
        {
            int min = 1;
            int max = 3;
            ScalarFeature f = new ScalarFeature(TEST, min, max);

            ClassicAssert.AreEqual(min, f.Min);
            ClassicAssert.AreEqual(max, f.Max.Value);

            for (int i = min - 1; i < max + 1; i++)
            {
                try
                {
                    var fv = f.Value(i);
                    if (i < min || i > max)
                    {
                        Assert.Fail(String.Format("should have thrown exception, i={0}", i));
                    }
                    ClassicAssert.IsNotNull(fv);
                    ClassicAssert.AreSame(f, fv.Feature);
                    ClassicAssert.AreEqual(String.Format("{0}={1}", TEST, i), fv.ToString());
                }
                catch (ScalarValueRangeException ex)
                {
                    if (i >= min && i <= max)
                    {
                        Assert.Fail(String.Format("should not have thrown exception: {0}", ex.Message));
                    }
                }
            }

            try
            {
                f = new ScalarFeature(TEST, max, min);
                Assert.Fail("should have thrown exception with " + f);
            }
            catch (ArgumentException)
            {
            }
        }

        [Test]
        public void Node()
        {
            var flist = new Feature[] 
            {
                new UnaryFeature(TEST + "Unary"),
                new BinaryFeature(TEST + "Binary"),
                new ScalarFeature(TEST + "Scalar")
            };
            NodeFeature node = new NodeFeature(TEST, flist);

            ClassicAssert.AreEqual(node.Name, TEST);

            var exists = node.ExistsValue;
            ClassicAssert.IsNotNull(exists);
        }
    }
}
