using System.Threading;
using System.Threading.Tasks;
using ParityMatrix.Test.Shared;
using Touchstone.Core;
using Touchstone.XunitAdapter;
using Xunit;

// Common.Input tests redirect the process-wide Console.In/Out, so the shared
// descriptors must not run concurrently within this assembly.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace ParityMatrix.Test.Xunit
{
    /// <summary>
    /// xUnit adapter over the shared Touchstone descriptors. Every Touchstone test
    /// case becomes an individual xUnit theory case; the test logic itself lives
    /// exclusively in Test.Shared.
    /// </summary>
    public sealed class ParityMatrixTests
    {
        public static TouchstoneTheoryData Cases => new TouchstoneTheoryData(TestSuites.All);

        [Theory]
        [MemberData(nameof(Cases))]
        public async Task Touchstone_case_passes(TestCaseDescriptor testCase)
        {
            global::Xunit.Assert.NotNull(testCase);
            if (testCase.Skip) return;
            await testCase.ExecuteAsync(CancellationToken.None);
        }
    }
}
