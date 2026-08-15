using System.IO;
using Touchstone.Core;
using static ParityMatrix.Test.Shared.TestSuites;

namespace ParityMatrix.Test.Shared
{
    /// <summary>Tests for the Directory region of <see cref="Common"/>. Each case manages its own temp tree.</summary>
    internal static class CommonDirectorySuite
    {
        private const string Id = "Common.Directory";

        private static void InTempRoot(System.Action<string> body)
        {
            string root = UniqueTempPath();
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
                displayName: "Common - Directory",
                cases: new[]
                {
                    Case(Id, "CreateAndExists", "CreateDirectory then DirectoryExists is true", () =>
                        InTempRoot(root =>
                        {
                            Assert.True(Common.CreateDirectory(root));
                            Assert.True(Common.DirectoryExists(root));
                        })),

                    Case(Id, "Exists_Missing", "DirectoryExists is false for a missing directory", () =>
                        Assert.False(Common.DirectoryExists(UniqueTempPath()))),

                    Case(Id, "GetSubdirectoryList_NonRecursive", "GetSubdirectoryList (non-recursive) lists immediate children", () =>
                        InTempRoot(root =>
                        {
                            Directory.CreateDirectory(Path.Combine(root, "a"));
                            Directory.CreateDirectory(Path.Combine(root, "b"));
                            Directory.CreateDirectory(Path.Combine(root, "a", "c"));

                            var list = Common.GetSubdirectoryList(root, false);
                            Assert.NotNull(list);
                            Assert.Equal(2, list.Count);
                        })),

                    Case(Id, "GetSubdirectoryList_Recursive", "GetSubdirectoryList (recursive) lists all descendants", () =>
                        InTempRoot(root =>
                        {
                            Directory.CreateDirectory(Path.Combine(root, "a"));
                            Directory.CreateDirectory(Path.Combine(root, "b"));
                            Directory.CreateDirectory(Path.Combine(root, "a", "c"));

                            var list = Common.GetSubdirectoryList(root, true);
                            Assert.NotNull(list);
                            Assert.Equal(3, list.Count);
                        })),

                    Case(Id, "Rename", "RenameDirectory moves a directory", () =>
                        InTempRoot(root =>
                        {
                            string from = Path.Combine(root, "from");
                            string to = Path.Combine(root, "to");
                            Directory.CreateDirectory(from);
                            Assert.True(Common.RenameDirectory(from, to));
                            Assert.False(Directory.Exists(from));
                            Assert.True(Directory.Exists(to));
                        })),

                    Case(Id, "Rename_SamePathNoop", "RenameDirectory with identical paths is a no-op success", () =>
                        InTempRoot(root =>
                        {
                            Directory.CreateDirectory(root);
                            Assert.True(Common.RenameDirectory(root, root));
                        })),

                    Case(Id, "Move", "MoveDirectory relocates a directory", () =>
                        InTempRoot(root =>
                        {
                            string from = Path.Combine(root, "from");
                            string to = Path.Combine(root, "nested", "to");
                            Directory.CreateDirectory(from);
                            Directory.CreateDirectory(Path.Combine(root, "nested"));
                            Assert.True(Common.MoveDirectory(from, to));
                            Assert.True(Directory.Exists(to));
                        })),

                    Case(Id, "Statistics_Recursive", "DirectoryStatistics (recursive) totals bytes, files and subdirs", () =>
                        InTempRoot(root =>
                        {
                            Directory.CreateDirectory(root);
                            File.WriteAllBytes(Path.Combine(root, "f1.bin"), new byte[5]);
                            File.WriteAllBytes(Path.Combine(root, "f2.bin"), new byte[5]);
                            string sub = Path.Combine(root, "sub");
                            Directory.CreateDirectory(sub);
                            File.WriteAllBytes(Path.Combine(sub, "f3.bin"), new byte[3]);

                            long bytes;
                            int files;
                            int subdirs;
                            bool ok = Common.DirectoryStatistics(new DirectoryInfo(root), true, out bytes, out files, out subdirs);
                            Assert.True(ok);
                            Assert.Equal(13L, bytes);
                            Assert.Equal(3, files);
                            Assert.Equal(1, subdirs);
                        })),

                    Case(Id, "Statistics_NonRecursive", "DirectoryStatistics (non-recursive) totals only the top level", () =>
                        InTempRoot(root =>
                        {
                            Directory.CreateDirectory(root);
                            File.WriteAllBytes(Path.Combine(root, "f1.bin"), new byte[5]);
                            File.WriteAllBytes(Path.Combine(root, "f2.bin"), new byte[5]);
                            string sub = Path.Combine(root, "sub");
                            Directory.CreateDirectory(sub);
                            File.WriteAllBytes(Path.Combine(sub, "f3.bin"), new byte[3]);

                            long bytes;
                            int files;
                            int subdirs;
                            bool ok = Common.DirectoryStatistics(new DirectoryInfo(root), false, out bytes, out files, out subdirs);
                            Assert.True(ok);
                            Assert.Equal(10L, bytes);
                            Assert.Equal(2, files);
                            Assert.Equal(1, subdirs);
                        })),

                    Case(Id, "Delete_Recursive", "DeleteDirectory (recursive) removes a populated tree", () =>
                        InTempRoot(root =>
                        {
                            Directory.CreateDirectory(Path.Combine(root, "sub"));
                            File.WriteAllText(Path.Combine(root, "sub", "f.txt"), "x");
                            Assert.True(Common.DeleteDirectory(root, true));
                            Assert.False(Directory.Exists(root));
                        })),

                    Case(Id, "Delete_MissingIsSuccess", "DeleteDirectory on a missing directory returns true", () =>
                        Assert.True(Common.DeleteDirectory(UniqueTempPath(), false)))
                });
        }
    }
}
