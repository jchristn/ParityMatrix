using Touchstone.Core;
using static ParityMatrix.Test.Shared.TestSuites;

namespace ParityMatrix.Test.Shared
{
    /// <summary>Tests for the IsTrue overloads of <see cref="Common"/>.</summary>
    internal static class CommonIsTrueSuite
    {
        private const string Id = "Common.IsTrue";

        internal static TestSuiteDescriptor Build()
        {
            return new TestSuiteDescriptor(
                suiteId: Id,
                displayName: "Common - IsTrue",
                cases: new[]
                {
                    // ---- int? ---------------------------------------------------------
                    Case(Id, "NullableInt_Null", "IsTrue((int?)null) is false", () =>
                        Assert.False(Common.IsTrue((int?)null))),

                    Case(Id, "NullableInt_One", "IsTrue((int?)1) is true", () =>
                        Assert.True(Common.IsTrue((int?)1))),

                    Case(Id, "NullableInt_Zero", "IsTrue((int?)0) is false", () =>
                        Assert.False(Common.IsTrue((int?)0))),

                    Case(Id, "NullableInt_Two", "IsTrue((int?)2) is false", () =>
                        Assert.False(Common.IsTrue((int?)2))),

                    // ---- int ----------------------------------------------------------
                    Case(Id, "Int_One", "IsTrue(1) is true", () =>
                        Assert.True(Common.IsTrue(1))),

                    Case(Id, "Int_Zero", "IsTrue(0) is false", () =>
                        Assert.False(Common.IsTrue(0))),

                    Case(Id, "Int_Two", "IsTrue(2) is false", () =>
                        Assert.False(Common.IsTrue(2))),

                    // ---- bool ---------------------------------------------------------
                    Case(Id, "Bool_True", "IsTrue(true) is true", () =>
                        Assert.True(Common.IsTrue(true))),

                    Case(Id, "Bool_False", "IsTrue(false) is false", () =>
                        Assert.False(Common.IsTrue(false))),

                    // ---- bool? --------------------------------------------------------
                    Case(Id, "NullableBool_Null", "IsTrue((bool?)null) is false", () =>
                        Assert.False(Common.IsTrue((bool?)null))),

                    Case(Id, "NullableBool_True", "IsTrue((bool?)true) is true", () =>
                        Assert.True(Common.IsTrue((bool?)true))),

                    Case(Id, "NullableBool_False", "IsTrue((bool?)false) is false", () =>
                        Assert.False(Common.IsTrue((bool?)false))),

                    // ---- string -------------------------------------------------------
                    Case(Id, "String_Null", "IsTrue((string)null) is false", () =>
                        Assert.False(Common.IsTrue((string)null))),

                    Case(Id, "String_Empty", "IsTrue(\"\") is false", () =>
                        Assert.False(Common.IsTrue(""))),

                    Case(Id, "String_One", "IsTrue(\"1\") is true", () =>
                        Assert.True(Common.IsTrue("1"))),

                    Case(Id, "String_TrueWord", "IsTrue(\"true\") is true", () =>
                        Assert.True(Common.IsTrue("true"))),

                    Case(Id, "String_TrueUpperTrimmed", "IsTrue(\" TRUE \") is true", () =>
                        Assert.True(Common.IsTrue(" TRUE "))),

                    Case(Id, "String_Zero", "IsTrue(\"0\") is false", () =>
                        Assert.False(Common.IsTrue("0"))),

                    Case(Id, "String_Yes", "IsTrue(\"yes\") is false", () =>
                        Assert.False(Common.IsTrue("yes"))),

                    Case(Id, "String_FalseWord", "IsTrue(\"false\") is false", () =>
                        Assert.False(Common.IsTrue("false")))
                });
        }
    }
}
