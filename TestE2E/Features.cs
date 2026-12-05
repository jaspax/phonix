using System;

namespace Phonix.TestE2E
{
    using NUnit.Framework;

    // Feature declarations and feature values: manual §"Features" and
    // §"Feature Matrices". Programs here are self-contained (no std imports)
    // so the tests pin down exactly the constructs under test.
    [TestFixture]
    public class FeaturesTest
    {
        // scalar feature with spellable values 0..3 plus null
        private const string ScalarDefs = """
            feature sc (type=scalar min=0 max=3)
            symbol scX [*sc]
            symbol sc0 [sc=0]
            symbol sc1 [sc=1]
            symbol sc2 [sc=2]
            symbol sc3 [sc=3]

            """;

        [Test]
        public void DefaultFeatureTypeIsBinary()
        {
            // +f, -f and *f are all distinct values
            PhonixRun.Program("""
                feature f
                symbol a [+f]
                symbol b [-f]
                symbol c [*f]
                rule r1 [+f] => [-f]
                rule r2 [*f] => [+f]
                """, "abc\n").ExpectOutput("bba\n");
        }

        [Test]
        public void ExplicitBinaryType()
        {
            PhonixRun.Program("""
                feature f (type=binary)
                symbol a [+f]
                symbol b [-f]
                rule r [+f] => [-f]
                """, "ab\n").ExpectOutput("bb\n");
        }

        [Test]
        public void UnaryFeature()
        {
            // a unary value is written bare when present and with * when absent
            PhonixRun.Program("""
                feature u (type=unary)
                feature k
                symbol a [u +k]
                symbol b [+k]
                symbol c [u -k]
                symbol d [-k]
                rule r1 [u +k] => [*u]
                rule r2 [*u -k] => [u]
                """, "abcd\n").ExpectOutput("bbcc\n");
        }

        [Test]
        public void ScalarEqualityMatchAndNullAssignment()
        {
            PhonixRun.Program(ScalarDefs + "rule eq [sc=2] => [*sc]\n", "sc2sc1\n")
                .ExpectOutput("scXsc1\n");
        }

        [Test]
        public void ScalarNullMatch()
        {
            PhonixRun.Program(ScalarDefs + "rule nul [*sc] => sc1\n", "scXsc2\n")
                .ExpectOutput("sc1sc2\n");
        }

        [Test]
        public void ScalarNotEqualMatchesNull()
        {
            // manual: [sc<>2] matches other values "and even null values like *sc"
            PhonixRun.Program(ScalarDefs + "rule ne [sc<>2] => sc3\n", "scXsc2sc1\n")
                .ExpectOutput("sc3sc2sc3\n");
        }

        [Test]
        public void ScalarComparisonsNeverMatchNull()
        {
            // manual: numeric comparisons "will always return false when comparing against *sc"
            PhonixRun.Program(ScalarDefs + """
                rule gt [sc>0] => sc0
                rule lt [sc<3] => sc3
                """, "scX\n").ExpectOutput("scX\n");
        }

        [Test]
        public void ScalarUnboundedLargeValue()
        {
            PhonixRun.Program("""
                feature sc (type=scalar)
                symbol s9 [sc=123456789]
                symbol s10 [sc=123456790]
                rule add [] => [sc=+1]
                """, "s9\n").ExpectOutput("s10\n");
        }

        [Test]
        public void ScalarOperationOnNullWarns()
        {
            PhonixRun.Program(ScalarDefs + "rule add [] => [sc=+1]\n", "scX\n").Expect(0, "scX\n",
                "In rule 'add': invalid operation on feature 'sc': cannot add to a null scalar value\n");
        }

        // a user-declared two-level feature tree
        private const string NodeDefs = """
            feature x1
            feature x2 (type=unary)
            feature y
            feature N1 (type=node children="x1, x2")
            feature N2 (type=node children=N1,y)
            symbol P [+x1 x2 +y]
            symbol Q [+y]
            symbol R [-x1 -y]
            symbol S [-y]
            symbol E []

            """;

        [Test]
        public void NodeFeaturePresenceAndNull()
        {
            // children may be quoted with spaces; [N1] matches if any child is
            // present, and [*N1] in an action nulls every child
            PhonixRun.Program(NodeDefs + "rule n1 [N1] => [*N1]\n", "PQR\n").ExpectOutput("QQS\n");
        }

        [Test]
        public void NestedNodeFeatureNull()
        {
            PhonixRun.Program(NodeDefs + "rule n2 [N2] => [*N2]\n", "PQ\n").ExpectOutput("EE\n");
        }

        [Test]
        public void NestedNodeFeatureVariable()
        {
            // $N2 copies every feature under N2, including those under N1
            PhonixRun.Program(NodeDefs + "rule copy [] => [$N2] / _ [$N2]\n", "QP\n").ExpectOutput("PP\n");
        }

        [Test]
        public void FeatureRedeclaredWithAnotherTypeIsAnError()
        {
            // the symbol would keep a binary f that no later declaration could name
            PhonixRun.Program("""
                feature f
                symbol a [+f]
                feature f (type=unary)
                symbol b [(a) f]
                """, "a\n").ExpectParseErrors(
                    "3: Feature 'f' is already a binary feature and can't be redeclared as a unary feature",
                    "4: Feature 'f' is not a unary or node feature");
        }

        [Test]
        public void FeatureRedeclaredWithTheSameTypeKeepsTheFirst()
        {
            PhonixRun.Program("""
                feature f
                symbol a [+f]
                feature f
                symbol b [-f]
                rule r [+f] => [-f]
                """, "a\n").Expect(0, "b\n", "");
        }

        [Test]
        public void InvalidFeatureType()
        {
            PhonixRun.Program("feature f (type=weird)\n", "")
                .ExpectParseErrors("1: Invalid value for type: weird");
        }

        [Test]
        public void UnknownFeatureParameter()
        {
            PhonixRun.Program("feature f (foo=bar)\n", "")
                .ExpectParseErrors("1: Unknown parameter: 'foo'");
        }

        [Test]
        public void NodeWithoutChildren()
        {
            PhonixRun.Program("feature N (type=node)\n", "")
                .ExpectParseErrors("1: Invalid value for node: no 'children' parameter found");
        }

        [Test]
        public void ChildrenOnNonNode()
        {
            PhonixRun.Program("feature a\nfeature f (children=a)\n", "")
                .ExpectParseErrors("2: Invalid value for children: not allowed except on feature nodes");
        }

        [Test]
        public void NodeChildNotDeclared()
        {
            PhonixRun.Program("feature a\nfeature N (type=node children=a,nope)\n", "")
                .ExpectParseErrors("2: Feature 'nope' not found");
        }

        [Test]
        public void ScalarMinNotInteger()
        {
            PhonixRun.Program("feature sc (type=scalar min=a max=2)\n", "")
                .ExpectParseErrors("1: Invalid value for min: not an integer");
        }

        [Test]
        public void MinMaxOnNonScalar()
        {
            PhonixRun.Program("feature f (min=1 max=2)\n", "")
                .ExpectParseErrors("1: Invalid value for min/max: not allowed except on scalar features");
        }

        [Test]
        public void UndeclaredFeatureInRule()
        {
            PhonixRun.Program("feature f\nsymbol a [+f]\nrule r [+nope] => a\n", "")
                .ExpectParseErrors("3: Feature 'nope' not found");
        }

        [Test]
        public void BinaryFeatureUsedBare()
        {
            PhonixRun.Program("feature f\nsymbol a [+f]\nrule r [f] => a\n", "")
                .ExpectParseErrors("3: Feature 'f' is not a unary or node feature");
        }

        [Test]
        public void PlusValueOnScalarFeature()
        {
            PhonixRun.Program(ScalarDefs + "rule r [+sc] => sc0\n", "")
                .ExpectParseErrors("7: Feature 'sc' is not a BinaryFeature feature");
        }

        [Test]
        public void ScalarValueOnBinaryFeature()
        {
            PhonixRun.Program("feature f\nsymbol a [+f]\nrule r [f=1] => a\n", "")
                .ExpectParseErrors("3: Feature 'f' is not a ScalarFeature feature");
        }

        [Test]
        public void ScalarValueNotANumber()
        {
            PhonixRun.Program(ScalarDefs + "rule r [sc=foo] => sc0\n", "")
                .ExpectParseErrors("7, column 12: Expected '+', '-' or a number, but found 'foo'");
        }

        [Test]
        public void ErrorsInLaterDeclarationsAreReported()
        {
            // an error in a feature value doesn't hide those after it
            PhonixRun.Program(ScalarDefs + """
                rule e1 [+sc] => sc0
                rule e2 [sc=1 +nope] => sc0
                symbol e3 [+nope]
                """, "").ExpectParseErrors(
                    "7: Feature 'sc' is not a BinaryFeature feature",
                    "8: Feature 'nope' not found",
                    "9: Feature 'nope' not found");
        }
    }
}
