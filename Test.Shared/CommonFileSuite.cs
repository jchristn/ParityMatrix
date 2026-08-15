using System.IO;
using Touchstone.Core;
using static ParityMatrix.Test.Shared.TestSuites;

namespace ParityMatrix.Test.Shared
{
    /// <summary>Tests for the File region of <see cref="Common"/>. Each case manages its own temp directory.</summary>
    internal static class CommonFileSuite
    {
        private const string Id = "Common.File";

        private static void InTempRoot(System.Action<string> body)
        {
            string root = UniqueTempPath();
            Directory.CreateDirectory(root);
            try
            {
                body(root);
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }

        internal static TestSuiteDescriptor Build()
        {
            return new TestSuiteDescriptor(
                suiteId: Id,
                displayName: "Common - File",
                cases: new[]
                {
                    Case(Id, "WriteReadText", "WriteFile / ReadTextFile round-trips text", () =>
                        InTempRoot(root =>
                        {
                            string path = Path.Combine(root, "a.txt");
                            Assert.True(Common.WriteFile(path, "content", false));
                            Assert.True(Common.FileExists(path));
                            Assert.Equal("content", Common.ReadTextFile(path).Trim());
                        })),

                    Case(Id, "Append", "WriteFile with append adds a second line", () =>
                        InTempRoot(root =>
                        {
                            string path = Path.Combine(root, "a.txt");
                            Common.WriteFile(path, "one", false);
                            Common.WriteFile(path, "two", true);
                            string text = Common.ReadTextFile(path);
                            Assert.True(text.Contains("one") && text.Contains("two"), "Expected both appended lines.");
                        })),

                    Case(Id, "WriteReadBinary", "WriteFile / ReadBinaryFile round-trips bytes", () =>
                        InTempRoot(root =>
                        {
                            string path = Path.Combine(root, "a.bin");
                            byte[] data = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                            Assert.True(Common.WriteFile(path, data));
                            Assert.BytesEqual(data, Common.ReadBinaryFile(path));
                        })),

                    Case(Id, "ReadBinary_Range", "ReadBinaryFile reads a sub-range", () =>
                        InTempRoot(root =>
                        {
                            string path = Path.Combine(root, "a.bin");
                            Common.WriteFile(path, new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 });
                            Assert.BytesEqual(new byte[] { 2, 3, 4 }, Common.ReadBinaryFile(path, 2, 3));
                        })),

                    Case(Id, "ReadBinary_InvalidArgs", "ReadBinaryFile returns null for invalid offset / length", () =>
                        InTempRoot(root =>
                        {
                            string path = Path.Combine(root, "a.bin");
                            Common.WriteFile(path, new byte[] { 0, 1, 2, 3 });
                            Assert.Null(Common.ReadBinaryFile(path, -1, 2));
                            Assert.Null(Common.ReadBinaryFile(path, 0, 0));
                        })),

                    Case(Id, "WriteAtPosition", "WriteFile at an offset overwrites in place", () =>
                        InTempRoot(root =>
                        {
                            string path = Path.Combine(root, "a.bin");
                            Common.WriteFile(path, new byte[] { 0, 0, 0, 0 });
                            Assert.True(Common.WriteFile(path, new byte[] { 9, 9 }, 1));
                            Assert.BytesEqual(new byte[] { 0, 9, 9, 0 }, Common.ReadBinaryFile(path));
                        })),

                    Case(Id, "ReadText_MissingNull", "ReadTextFile returns null for a missing file", () =>
                        Assert.Null(Common.ReadTextFile(UniqueTempPath(".txt")))),

                    Case(Id, "ReadBinary_MissingNull", "ReadBinaryFile returns null for a missing file", () =>
                        Assert.Null(Common.ReadBinaryFile(UniqueTempPath(".bin")))),

                    Case(Id, "GetFileExtension_Simple", "GetFileExtension returns the extension", () =>
                        Assert.Equal(".txt", Common.GetFileExtension("a.txt"))),

                    Case(Id, "GetFileExtension_Compound", "GetFileExtension returns the final extension", () =>
                        Assert.Equal(".gz", Common.GetFileExtension("archive.tar.gz"))),

                    Case(Id, "GetFileExtension_None", "GetFileExtension returns empty for no extension", () =>
                        Assert.Equal("", Common.GetFileExtension("noext"))),

                    Case(Id, "GetFileExtension_Null", "GetFileExtension(null) returns null", () =>
                        Assert.Null(Common.GetFileExtension(null))),

                    Case(Id, "Rename", "RenameFile moves a file", () =>
                        InTempRoot(root =>
                        {
                            string from = Path.Combine(root, "from.txt");
                            string to = Path.Combine(root, "to.txt");
                            Common.WriteFile(from, "x", false);
                            Assert.True(Common.RenameFile(from, to));
                            Assert.False(Common.FileExists(from));
                            Assert.True(Common.FileExists(to));
                        })),

                    Case(Id, "Move", "MoveFile relocates a file", () =>
                        InTempRoot(root =>
                        {
                            string from = Path.Combine(root, "from.txt");
                            string to = Path.Combine(root, "sub", "to.txt");
                            Directory.CreateDirectory(Path.Combine(root, "sub"));
                            Common.WriteFile(from, "x", false);
                            Assert.True(Common.MoveFile(from, to));
                            Assert.True(Common.FileExists(to));
                        })),

                    Case(Id, "Delete", "DeleteFile removes an existing file", () =>
                        InTempRoot(root =>
                        {
                            string path = Path.Combine(root, "a.txt");
                            Common.WriteFile(path, "x", false);
                            Assert.True(Common.DeleteFile(path));
                            Assert.False(Common.FileExists(path));
                        })),

                    Case(Id, "Delete_Missing", "DeleteFile on a missing file returns true", () =>
                        InTempRoot(root =>
                            Assert.True(Common.DeleteFile(Path.Combine(root, "missing.txt"))))),

                    Case(Id, "VerifyReadAccess_Existing", "VerifyFileReadAccess is true for a readable file", () =>
                        InTempRoot(root =>
                        {
                            string path = Path.Combine(root, "a.txt");
                            Common.WriteFile(path, "x", false);
                            Assert.True(Common.VerifyFileReadAccess(path));
                        })),

                    Case(Id, "VerifyReadAccess_Missing", "VerifyFileReadAccess is false for a missing file", () =>
                        Assert.False(Common.VerifyFileReadAccess(UniqueTempPath(".txt"))))
                });
        }
    }
}
