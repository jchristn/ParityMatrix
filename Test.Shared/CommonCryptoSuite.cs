using System.Text;
using Touchstone.Core;
using static ParityMatrix.Test.Shared.TestSuites;

namespace ParityMatrix.Test.Shared
{
    /// <summary>Tests for the Crypto region of <see cref="Common"/> using known vectors for "abc".</summary>
    internal static class CommonCryptoSuite
    {
        private const string Id = "Common.Crypto";
        private static readonly byte[] Abc = Encoding.ASCII.GetBytes("abc");

        internal static TestSuiteDescriptor Build()
        {
            return new TestSuiteDescriptor(
                suiteId: Id,
                displayName: "Common - Crypto",
                cases: new[]
                {
                    // ---- MD5 ----------------------------------------------------------
                    Case(Id, "Md5String_Null", "Md5(null string) returns null", () =>
                        Assert.Null(Common.Md5((string)null))),

                    Case(Id, "Md5String_Empty", "Md5(empty string) returns null", () =>
                        Assert.Null(Common.Md5(string.Empty))),

                    Case(Id, "Md5String_Value", "Md5(\"abc\") matches known vector", () =>
                        Assert.Equal("900150983CD24FB0D6963F7D28E17F72", Common.Md5("abc"))),

                    Case(Id, "Md5Bytes_Null", "Md5(null bytes) returns null", () =>
                        Assert.Null(Common.Md5((byte[])null))),

                    Case(Id, "Md5Bytes_Value", "Md5(bytes of \"abc\") matches known vector", () =>
                        Assert.Equal("900150983CD24FB0D6963F7D28E17F72", Common.Md5(Abc))),

                    // ---- SHA1 ---------------------------------------------------------
                    Case(Id, "Sha1_Null", "Sha1(null) returns null", () =>
                        Assert.Null(Common.Sha1(null))),

                    Case(Id, "Sha1_Empty", "Sha1(empty) returns null", () =>
                        Assert.Null(Common.Sha1(new byte[0]))),

                    Case(Id, "Sha1_Value", "Sha1(\"abc\") matches known vector", () =>
                    {
                        byte[] hash = Common.Sha1(Abc);
                        Assert.NotNull(hash);
                        Assert.Equal(20, hash.Length);
                        Assert.Equal("A9993E364706816ABA3E25717850C26C9CD0D89D", Common.BytesToHexString(hash));
                    }),

                    // ---- SHA256 -------------------------------------------------------
                    Case(Id, "Sha256_Null", "Sha256(null) returns null", () =>
                        Assert.Null(Common.Sha256(null))),

                    Case(Id, "Sha256_Empty", "Sha256(empty) returns null", () =>
                        Assert.Null(Common.Sha256(new byte[0]))),

                    Case(Id, "Sha256_Value", "Sha256(\"abc\") matches known vector", () =>
                    {
                        byte[] hash = Common.Sha256(Abc);
                        Assert.NotNull(hash);
                        Assert.Equal(32, hash.Length);
                        Assert.Equal("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD",
                            Common.BytesToHexString(hash));
                    })
                });
        }
    }
}
