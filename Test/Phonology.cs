using System;
using System.Collections.Generic;
using System.Linq;
using Phonix;

namespace Phonix.Test
{
    using NUnit.Framework;

    [TestFixture]
    public class PhonologyTest
    {
        [Test]
        public void Ctor()
        {
            var phono = new Phonology();

            ClassicAssert.IsNotNull(phono.FeatureSet);
            ClassicAssert.IsNotNull(phono.SymbolSet);
            ClassicAssert.IsNotNull(phono.RuleSet);
        }

        [Test]
        public void Ctor2()
        {
            var fs = FeatureSetTest.GetTestSet();
            var ss = SymbolSetTest.GetTestSet();
            var rs = RuleSetTest.GetTestSet();
            var phono = new Phonology(fs, ss, rs);

            ClassicAssert.AreSame(fs, phono.FeatureSet);
            ClassicAssert.AreSame(ss, phono.SymbolSet);
            ClassicAssert.AreSame(rs, phono.RuleSet);
        }
    }
}
