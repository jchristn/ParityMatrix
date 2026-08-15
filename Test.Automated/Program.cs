using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ParityMatrix.Test.Shared;
using Touchstone.Cli;

namespace ParityMatrix.Test.Automated
{
    /// <summary>
    /// Touchstone CLI runner for the ParityMatrix test suites. Executes every
    /// descriptor defined in <see cref="TestSuites"/> and returns a process exit
    /// code of 0 when all tests pass, non-zero otherwise. Pass an optional path as
    /// the first argument to also export JSON results.
    /// </summary>
    public static class Program
    {
        public static async Task<int> Main(string[] args)
        {
            string resultsPath = args != null && args.Length > 0 ? args[0] : null;

            if (!string.IsNullOrEmpty(resultsPath))
            {
                string dir = Path.GetDirectoryName(Path.GetFullPath(resultsPath));
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            }

            int exitCode = await ConsoleRunner.RunAsync(
                TestSuites.All,
                sink: null,
                resultsPath: resultsPath,
                cancellationToken: CancellationToken.None);

            return exitCode;
        }
    }
}
