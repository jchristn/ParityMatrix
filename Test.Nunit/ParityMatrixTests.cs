using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using ParityMatrix.Test.Shared;
using Touchstone.Core;
using Touchstone.NunitAdapter;

namespace ParityMatrix.Test.Nunit
{
    /// <summary>
    /// NUnit adapter over the shared Touchstone descriptors. Every Touchstone test
    /// case becomes an individual NUnit test case; the test logic itself lives
    /// exclusively in Test.Shared. Cases run sequentially (no [Parallelizable]) so
    /// the Common.Input tests can safely redirect the process-wide Console.
    /// </summary>
    [TestFixture]
    public sealed class ParityMatrixTests
    {
        private static IEnumerable Cases => new TouchstoneTestCaseSource(TestSuites.All);

        [TestCaseSource(nameof(Cases))]
        public async Task Touchstone_case_passes(TestCaseDescriptor testCase)
        {
            NUnit.Framework.Assert.That(testCase, Is.Not.Null);
            if (testCase.Skip)
            {
                NUnit.Framework.Assert.Ignore(testCase.SkipReason ?? "Skipped");
                return;
            }

            await testCase.ExecuteAsync(CancellationToken.None);
        }
    }
}
