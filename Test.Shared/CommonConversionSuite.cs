using System;
using System.Collections.Generic;
using System.Data;
using Touchstone.Core;
using static ParityMatrix.Test.Shared.TestSuites;

namespace ParityMatrix.Test.Shared
{
    /// <summary>Tests for the Conversion region of <see cref="Common"/>.</summary>
    internal static class CommonConversionSuite
    {
        private const string Id = "Common.Conversion";

        internal static TestSuiteDescriptor Build()
        {
            return new TestSuiteDescriptor(
                suiteId: Id,
                displayName: "Common - Conversion",
                cases: new[]
                {
                    // ---- StringListToCsv ----------------------------------------------
                    Case(Id, "StringListToCsv_Null", "StringListToCsv(null) returns null", () =>
                        Assert.Null(Common.StringListToCsv(null))),

                    Case(Id, "StringListToCsv_Empty", "StringListToCsv(empty) returns null", () =>
                        Assert.Null(Common.StringListToCsv(new List<string>()))),

                    Case(Id, "StringListToCsv_Single", "StringListToCsv single element", () =>
                        Assert.Equal("a", Common.StringListToCsv(new List<string> { "a" }))),

                    Case(Id, "StringListToCsv_Many", "StringListToCsv multiple elements", () =>
                        Assert.Equal("a,b,c", Common.StringListToCsv(new List<string> { "a", "b", "c" }))),

                    // ---- CsvToIntList -------------------------------------------------
                    Case(Id, "CsvToIntList_Null", "CsvToIntList(null) returns null", () =>
                        Assert.Null(Common.CsvToIntList(null))),

                    Case(Id, "CsvToIntList_Empty", "CsvToIntList(empty) returns null", () =>
                        Assert.Null(Common.CsvToIntList(string.Empty))),

                    Case(Id, "CsvToIntList_Valid", "CsvToIntList parses integers", () =>
                    {
                        List<int> result = Common.CsvToIntList("1,2,3");
                        Assert.NotNull(result);
                        Assert.Equal(3, result.Count);
                        Assert.Equal(1, result[0]);
                        Assert.Equal(2, result[1]);
                        Assert.Equal(3, result[2]);
                    }),

                    Case(Id, "CsvToIntList_SkipsEmptySegments", "CsvToIntList skips empty segments", () =>
                    {
                        List<int> result = Common.CsvToIntList("1,,3");
                        Assert.NotNull(result);
                        Assert.Equal(2, result.Count);
                        Assert.Equal(1, result[0]);
                        Assert.Equal(3, result[1]);
                    }),

                    Case(Id, "CsvToIntList_InvalidReturnsNull", "CsvToIntList returns null on non-integer", () =>
                        Assert.Null(Common.CsvToIntList("1,a,3"))),

                    // ---- CsvToStringList ----------------------------------------------
                    Case(Id, "CsvToStringList_Null", "CsvToStringList(null) returns null", () =>
                        Assert.Null(Common.CsvToStringList(null))),

                    Case(Id, "CsvToStringList_Empty", "CsvToStringList(empty) returns null", () =>
                        Assert.Null(Common.CsvToStringList(string.Empty))),

                    Case(Id, "CsvToStringList_TrimsAndParses", "CsvToStringList trims each element", () =>
                    {
                        List<string> result = Common.CsvToStringList("a, b ,c");
                        Assert.NotNull(result);
                        Assert.Equal(3, result.Count);
                        Assert.Equal("a", result[0]);
                        Assert.Equal("b", result[1]);
                        Assert.Equal("c", result[2]);
                    }),

                    Case(Id, "CsvToStringList_SkipsEmptySegments", "CsvToStringList skips empty segments", () =>
                    {
                        List<string> result = Common.CsvToStringList("a,,c");
                        Assert.NotNull(result);
                        Assert.Equal(2, result.Count);
                        Assert.Equal("a", result[0]);
                        Assert.Equal("c", result[1]);
                    }),

                    // ---- GenericToSpecificList ----------------------------------------
                    Case(Id, "GenericToSpecificList_Null", "GenericToSpecificList(null) returns null", () =>
                        Assert.Null(Common.GenericToSpecificList<string>(null))),

                    Case(Id, "GenericToSpecificList_Empty", "GenericToSpecificList(empty) returns an empty list", () =>
                    {
                        List<string> result = Common.GenericToSpecificList<string>(new List<object>());
                        Assert.NotNull(result);
                        Assert.Equal(0, result.Count);
                    }),

                    Case(Id, "GenericToSpecificList_Casts", "GenericToSpecificList casts elements", () =>
                    {
                        List<string> result = Common.GenericToSpecificList<string>(new List<object> { "x", "y" });
                        Assert.NotNull(result);
                        Assert.Equal(2, result.Count);
                        Assert.Equal("x", result[0]);
                        Assert.Equal("y", result[1]);
                    }),

                    // ---- DataTableIsNullOrEmpty ---------------------------------------
                    Case(Id, "DataTableIsNullOrEmpty_Null", "DataTableIsNullOrEmpty(null) is true", () =>
                        Assert.True(Common.DataTableIsNullOrEmpty(null))),

                    Case(Id, "DataTableIsNullOrEmpty_Empty", "DataTableIsNullOrEmpty(no rows) is true", () =>
                        Assert.True(Common.DataTableIsNullOrEmpty(new DataTable()))),

                    Case(Id, "DataTableIsNullOrEmpty_WithRows", "DataTableIsNullOrEmpty(with rows) is false", () =>
                    {
                        DataTable dt = new DataTable();
                        dt.Columns.Add("c", typeof(int));
                        dt.Rows.Add(1);
                        Assert.False(Common.DataTableIsNullOrEmpty(dt));
                    }),

                    // ---- BytesToHexString ---------------------------------------------
                    Case(Id, "BytesToHexString_Null", "BytesToHexString(null) throws", () =>
                        Assert.Throws<ArgumentNullException>(() => Common.BytesToHexString(null))),

                    Case(Id, "BytesToHexString_Empty", "BytesToHexString(empty) throws", () =>
                        Assert.Throws<ArgumentNullException>(() => Common.BytesToHexString(new byte[0]))),

                    Case(Id, "BytesToHexString_Value", "BytesToHexString formats upper-case hex", () =>
                        Assert.Equal("00FF", Common.BytesToHexString(new byte[] { 0x00, 0xff }))),

                    Case(Id, "BytesToHexString_Single", "BytesToHexString single byte", () =>
                        Assert.Equal("0A", Common.BytesToHexString(new byte[] { 0x0a })))
                });
        }
    }
}
