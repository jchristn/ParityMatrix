using System;
using System.IO;
using Touchstone.Core;
using static ParityMatrix.Test.Shared.TestSuites;

namespace ParityMatrix.Test.Shared
{
    /// <summary>Tests for <see cref="FileProcessor"/>.</summary>
    internal static class FileProcessorSuite
    {
        private const string Id = "FileProcessor";

        internal static TestSuiteDescriptor Build()
        {
            return new TestSuiteDescriptor(
                suiteId: Id,
                displayName: "FileProcessor",
                cases: new[]
                {
                    // ---- byte[] constructor -------------------------------------------
                    Case(Id, "NullBytes", "ctor throws on null byte array", () =>
                        Assert.Throws<ArgumentNullException>(() => new FileProcessor((byte[])null))),

                    Case(Id, "EmptyBytes", "ctor throws on empty byte array", () =>
                        Assert.Throws<ArgumentException>(() => new FileProcessor(new byte[0]))),

                    Case(Id, "ValidBytes", "ctor succeeds on non-empty byte array", () =>
                        Assert.DoesNotThrow(() => new FileProcessor(new byte[] { 0x01, 0x02, 0x03 }))),

                    // ---- string (filename) constructor --------------------------------
                    Case(Id, "NullFilename", "ctor throws on null filename", () =>
                        Assert.Throws<ArgumentNullException>(() => new FileProcessor((string)null))),

                    Case(Id, "EmptyFilename", "ctor throws on empty filename", () =>
                        Assert.Throws<ArgumentNullException>(() => new FileProcessor(string.Empty))),

                    Case(Id, "MissingFile", "ctor throws when the file does not exist", () =>
                        Assert.Throws<ArgumentException>(() => new FileProcessor(UniqueTempPath(".bin")))),

                    Case(Id, "ValidFile", "ctor succeeds on a readable, non-empty file", () =>
                    {
                        string path = UniqueTempPath(".bin");
                        try
                        {
                            File.WriteAllBytes(path, new byte[] { 0xde, 0xad, 0xbe, 0xef });
                            Assert.DoesNotThrow(() => new FileProcessor(path));
                        }
                        finally
                        {
                            if (File.Exists(path)) File.Delete(path);
                        }
                    })
                });
        }
    }
}
