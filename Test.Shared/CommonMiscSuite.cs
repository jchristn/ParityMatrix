using System;
using Touchstone.Core;
using static ParityMatrix.Test.Shared.TestSuites;

namespace ParityMatrix.Test.Shared
{
    /// <summary>Tests for the Misc region of <see cref="Common"/>.</summary>
    internal static class CommonMiscSuite
    {
        private const string Id = "Common.Misc";

        internal static TestSuiteDescriptor Build()
        {
            return new TestSuiteDescriptor(
                suiteId: Id,
                displayName: "Common - Misc",
                cases: new[]
                {
                    // ---- Redact -------------------------------------------------------
                    Case(Id, "Redact_Null", "Redact(null) returns null", () =>
                        Assert.Null(Common.Redact(null))),

                    Case(Id, "Redact_Empty", "Redact(empty) returns null", () =>
                        Assert.Null(Common.Redact(string.Empty))),

                    Case(Id, "Redact_ShortShownInFull", "Redact keeps strings of length <= 4 intact", () =>
                        Assert.Equal("abcd", Common.Redact("abcd"))),

                    Case(Id, "Redact_MasksAllButLastFour", "Redact masks all but the last four characters", () =>
                        Assert.Equal("****word", Common.Redact("password"))),

                    // ---- NewGuid ------------------------------------------------------
                    Case(Id, "NewGuid_Parseable", "NewGuid returns a parseable GUID string", () =>
                    {
                        string g = Common.NewGuid();
                        Assert.NotNull(g);
                        Assert.Equal(36, g.Length);
                        Assert.True(Guid.TryParse(g, out _), "NewGuid did not return a valid GUID.");
                    }),

                    Case(Id, "NewGuid_Unique", "NewGuid returns distinct values", () =>
                        Assert.NotEqual(Common.NewGuid(), Common.NewGuid())),

                    // ---- StringRemove -------------------------------------------------
                    Case(Id, "StringRemove_NullOriginal", "StringRemove(null, x) returns null", () =>
                        Assert.Null(Common.StringRemove(null, "x"))),

                    Case(Id, "StringRemove_NullRemove", "StringRemove(x, null) returns original", () =>
                        Assert.Equal("hello", Common.StringRemove("hello", null))),

                    Case(Id, "StringRemove_EmptyRemove", "StringRemove(x, empty) returns original", () =>
                        Assert.Equal("hello", Common.StringRemove("hello", string.Empty))),

                    Case(Id, "StringRemove_FirstOccurrence", "StringRemove removes the first occurrence", () =>
                        Assert.Equal("helo", Common.StringRemove("hello", "l"))),

                    Case(Id, "StringRemove_NotFound", "StringRemove returns original when not found", () =>
                        Assert.Equal("hello", Common.StringRemove("hello", "xyz"))),

                    Case(Id, "StringRemove_WholeString", "StringRemove can remove the entire string", () =>
                        Assert.Equal("", Common.StringRemove("hello", "hello"))),

                    // ---- Line ---------------------------------------------------------
                    Case(Id, "Line_ZeroCount", "Line(0) returns empty string", () =>
                        Assert.Equal("", Common.Line(0, "-"))),

                    Case(Id, "Line_NegativeCount", "Line(negative) returns empty string", () =>
                        Assert.Equal("", Common.Line(-3, "-"))),

                    Case(Id, "Line_Repeats", "Line repeats the fill string", () =>
                        Assert.Equal("---", Common.Line(3, "-"))),

                    Case(Id, "Line_MultiCharFill", "Line repeats multi-character fill", () =>
                        Assert.Equal("abab", Common.Line(2, "ab"))),

                    // ---- RandomString -------------------------------------------------
                    Case(Id, "RandomString_ZeroReturnsNull", "RandomString(0) returns null", () =>
                        Assert.Null(Common.RandomString(0))),

                    Case(Id, "RandomString_LengthAndCharset", "RandomString has requested length and is alphanumeric", () =>
                    {
                        string s = Common.RandomString(32);
                        Assert.NotNull(s);
                        Assert.Equal(32, s.Length);
                        foreach (char c in s)
                        {
                            bool ok = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
                            Assert.True(ok, "RandomString produced a non-alphanumeric character: " + c);
                        }
                    }),

                    // ---- TotalMsFrom --------------------------------------------------
                    Case(Id, "TotalMsFrom_Positive", "TotalMsFrom of a past time is positive", () =>
                        Assert.True(Common.TotalMsFrom(DateTime.Now.AddSeconds(-1)) > 0)),

                    // ---- IsLaterThanNow -----------------------------------------------
                    Case(Id, "IsLaterThanNow_Future", "IsLaterThanNow(future) is true", () =>
                        Assert.True(Common.IsLaterThanNow(DateTime.Now.AddMinutes(1)))),

                    Case(Id, "IsLaterThanNow_Past", "IsLaterThanNow(past) is false", () =>
                        Assert.False(Common.IsLaterThanNow(DateTime.Now.AddMinutes(-1)))),

                    Case(Id, "IsLaterThanNow_NullableNull", "IsLaterThanNow((DateTime?)null) is false", () =>
                        Assert.False(Common.IsLaterThanNow((DateTime?)null))),

                    Case(Id, "IsLaterThanNow_NullableFuture", "IsLaterThanNow((DateTime?)future) is true", () =>
                        Assert.True(Common.IsLaterThanNow((DateTime?)DateTime.Now.AddMinutes(1)))),

                    // ---- DecimalToString ----------------------------------------------
                    Case(Id, "DecimalToString_Null", "DecimalToString(null) returns null", () =>
                        Assert.Null(Common.DecimalToString(null))),

                    Case(Id, "DecimalToString_TwoDecimals", "DecimalToString formats to two decimals", () =>
                        Assert.Equal("1234.50", Common.DecimalToString(1234.5))),

                    Case(Id, "DecimalToString_StripsThousands", "DecimalToString strips thousands separators", () =>
                        Assert.Equal("1000000.00", Common.DecimalToString(1000000))),

                    // ---- DecimalRoundUp -----------------------------------------------
                    Case(Id, "DecimalRoundUp_RoundsUp", "DecimalRoundUp rounds up to two decimals", () =>
                        Assert.Equal(1.24m, Common.DecimalRoundUp(1.234m))),

                    Case(Id, "DecimalRoundUp_ExactStays", "DecimalRoundUp leaves exact hundredths unchanged", () =>
                        Assert.Equal(2.00m, Common.DecimalRoundUp(2.00m))),

                    // ---- DbTimestamp --------------------------------------------------
                    Case(Id, "DbTimestamp_MySql", "DbTimestamp mysql format", () =>
                        Assert.Equal("2020-01-02 03:04:05.000000",
                            Common.DbTimestamp("mysql", new DateTime(2020, 1, 2, 3, 4, 5)))),

                    Case(Id, "DbTimestamp_MsSqlNotNull", "DbTimestamp mssql format is populated", () =>
                    {
                        string ts = Common.DbTimestamp("mssql", new DateTime(2020, 1, 2, 3, 4, 5));
                        Assert.NotNull(ts);
                        Assert.True(ts.Contains("2020"), "Expected the year in the mssql timestamp.");
                    }),

                    Case(Id, "DbTimestamp_DefaultNotNull", "DbTimestamp default (null dbType) is populated", () =>
                    {
                        string ts = Common.DbTimestamp(null, new DateTime(2020, 1, 2, 3, 4, 5));
                        Assert.NotNull(ts);
                        Assert.True(ts.Contains("2020"), "Expected the year in the default timestamp.");
                    })
                });
        }
    }
}
