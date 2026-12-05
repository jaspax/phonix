using System;
using System.Diagnostics;
using System.IO;
using Phonix;

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    [TestFixture]
    public class ExamplesTest
    {
        [Test]
        public void Romanian()
        {
            var examples = Path.Combine(PhonixWrapper.RepoRoot, "examples");
            var testOutput = Path.GetTempFileName();

            var phonix = new PhonixWrapper(Path.Combine(examples, "romanian.phonix"));
            phonix.Start(Path.Combine(examples, "romanian.input"), testOutput);
            phonix.End();
            phonix.CompareFiles(Path.Combine(examples, "romanian.output"), testOutput);
        }
    }
}
