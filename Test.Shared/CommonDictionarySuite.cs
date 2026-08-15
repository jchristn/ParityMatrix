using System;
using System.Collections.Generic;
using Touchstone.Core;
using static ParityMatrix.Test.Shared.TestSuites;

namespace ParityMatrix.Test.Shared
{
    /// <summary>Tests for the Dictionary region of <see cref="Common"/>.</summary>
    internal static class CommonDictionarySuite
    {
        private const string Id = "Common.Dictionary";

        internal static TestSuiteDescriptor Build()
        {
            return new TestSuiteDescriptor(
                suiteId: Id,
                displayName: "Common - Dictionary",
                cases: new[]
                {
                    // ---- StringValFromDict --------------------------------------------
                    Case(Id, "StringVal_NullDict", "StringValFromDict(null dict) returns null", () =>
                        Assert.Null(Common.StringValFromDict(null, "k"))),

                    Case(Id, "StringVal_EmptyDict", "StringValFromDict(empty dict) returns null", () =>
                        Assert.Null(Common.StringValFromDict(new Dictionary<string, string>(), "k"))),

                    Case(Id, "StringVal_NullKey", "StringValFromDict(null key) returns null", () =>
                        Assert.Null(Common.StringValFromDict(new Dictionary<string, string> { { "k", "v" } }, null))),

                    Case(Id, "StringVal_Missing", "StringValFromDict(missing key) returns null", () =>
                        Assert.Null(Common.StringValFromDict(new Dictionary<string, string> { { "k", "v" } }, "z"))),

                    Case(Id, "StringVal_Present", "StringValFromDict returns the value for a present key", () =>
                        Assert.Equal("v", Common.StringValFromDict(new Dictionary<string, string> { { "k", "v" } }, "k"))),

                    // ---- ObjectValFromDict --------------------------------------------
                    Case(Id, "ObjectVal_NullDict", "ObjectValFromDict(null dict) returns null", () =>
                        Assert.Null(Common.ObjectValFromDict(null, "k"))),

                    Case(Id, "ObjectVal_Missing", "ObjectValFromDict(missing key) returns null", () =>
                        Assert.Null(Common.ObjectValFromDict(new Dictionary<string, object> { { "k", 1 } }, "z"))),

                    Case(Id, "ObjectVal_Present", "ObjectValFromDict returns the value for a present key", () =>
                        Assert.Equal((object)42, Common.ObjectValFromDict(new Dictionary<string, object> { { "k", 42 } }, "k"))),

                    // ---- AddToDictionary ----------------------------------------------
                    Case(Id, "AddToDictionary_NullExisting", "AddToDictionary creates a new dictionary when existing is null", () =>
                    {
                        Dictionary<string, string> result = Common.AddToDictionary("k", "v", null);
                        Assert.NotNull(result);
                        Assert.Equal(1, result.Count);
                        Assert.Equal("v", result["k"]);
                    }),

                    Case(Id, "AddToDictionary_Existing", "AddToDictionary adds to an existing dictionary", () =>
                    {
                        Dictionary<string, string> existing = new Dictionary<string, string> { { "a", "1" } };
                        Dictionary<string, string> result = Common.AddToDictionary("b", "2", existing);
                        Assert.NotNull(result);
                        Assert.Equal(2, result.Count);
                        Assert.Equal("1", result["a"]);
                        Assert.Equal("2", result["b"]);
                    }),

                    // ---- IsDictionary -------------------------------------------------
                    Case(Id, "IsDictionary_Null", "IsDictionary(null) is false", () =>
                        Assert.False(Common.IsDictionary(null))),

                    Case(Id, "IsDictionary_NonDict", "IsDictionary(non-dictionary) is false", () =>
                        Assert.False(Common.IsDictionary("not a dictionary"))),

                    Case(Id, "IsDictionary_Dict", "IsDictionary(Dictionary) is true", () =>
                        Assert.True(Common.IsDictionary(new Dictionary<string, object>()))),

                    // ---- DictionaryToString -------------------------------------------
                    Case(Id, "DictionaryToString_Null", "DictionaryToString(null) returns null", () =>
                        Assert.Null(Common.DictionaryToString(null))),

                    Case(Id, "DictionaryToString_Formats", "DictionaryToString includes keys and values", () =>
                    {
                        string s = Common.DictionaryToString(new Dictionary<string, object> { { "k", "v" } });
                        Assert.NotNull(s);
                        Assert.True(s.Contains("k"), "Expected the key in the output.");
                        Assert.True(s.Contains("v"), "Expected the value in the output.");
                    }),

                    Case(Id, "DictionaryToString_NullValue", "DictionaryToString renders null values", () =>
                    {
                        string s = Common.DictionaryToString(new Dictionary<string, object> { { "k", null } });
                        Assert.NotNull(s);
                        Assert.True(s.Contains("(null)"), "Expected null values to be rendered as (null).");
                    })
                });
        }
    }
}
