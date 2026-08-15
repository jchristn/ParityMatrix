using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Touchstone.Core;

namespace ParityMatrix.Test.Shared
{
    /// <summary>
    /// Central source of truth for every ParityMatrix test. Each region of the
    /// library is described as a Touchstone <see cref="TestSuiteDescriptor"/>. The
    /// same descriptors are executed by the console runner (Test.Automated), the
    /// xUnit adapter (Test.Xunit) and the NUnit adapter (Test.Nunit); there is no
    /// per-runner duplication of test logic.
    /// </summary>
    public static class TestSuites
    {
        /// <summary>All suites, in a stable order.</summary>
        public static IReadOnlyList<TestSuiteDescriptor> All
        {
            get
            {
                return new List<TestSuiteDescriptor>
                {
                    ParityMatrixSuite.Build(),
                    FileProcessorSuite.Build(),
                    CommonConversionSuite.Build(),
                    CommonCryptoSuite.Build(),
                    CommonMiscSuite.Build(),
                    CommonDictionarySuite.Build(),
                    CommonIsTrueSuite.Build(),
                    CommonInputSuite.Build(),
                    CommonDataTableSuite.Build(),
                    CommonDirectorySuite.Build(),
                    CommonFileSuite.Build()
                };
            }
        }

        // ---- Shared helpers used by the suite builders -------------------------------

        /// <summary>Wraps a synchronous test body in a Touchstone test case descriptor.</summary>
        internal static TestCaseDescriptor Case(string suiteId, string caseId, string displayName, Action body)
        {
            return new TestCaseDescriptor(
                suiteId: suiteId,
                caseId: caseId,
                displayName: displayName,
                executeAsync: ct =>
                {
                    body();
                    return Task.CompletedTask;
                });
        }

        /// <summary>
        /// Runs <paramref name="body"/> with <see cref="Console.In"/> fed from
        /// <paramref name="input"/> and <see cref="Console.Out"/> discarded, restoring
        /// both afterwards. Used to exercise the interactive Common.Input helpers.
        /// </summary>
        internal static void WithConsole(string input, Action body)
        {
            TextReader originalIn = Console.In;
            TextWriter originalOut = Console.Out;
            try
            {
                Console.SetIn(new StringReader(input ?? string.Empty));
                Console.SetOut(TextWriter.Null);
                body();
            }
            finally
            {
                Console.SetIn(originalIn);
                Console.SetOut(originalOut);
            }
        }

        /// <summary>Runs <paramref name="body"/> with Console output discarded.</summary>
        internal static void SuppressConsole(Action body)
        {
            TextWriter originalOut = Console.Out;
            try
            {
                Console.SetOut(TextWriter.Null);
                body();
            }
            finally
            {
                Console.SetOut(originalOut);
            }
        }

        /// <summary>Returns a unique, non-existent path under the system temp directory.</summary>
        internal static string UniqueTempPath(string suffix = "")
        {
            return Path.Combine(Path.GetTempPath(), "paritymatrix_test_" + Guid.NewGuid().ToString("N") + suffix);
        }
    }
}
