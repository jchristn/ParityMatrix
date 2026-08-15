using Touchstone.Core;
using static ParityMatrix.Test.Shared.TestSuites;

namespace ParityMatrix.Test.Shared
{
    /// <summary>
    /// Tests for the interactive Input region of <see cref="Common"/>. Each case
    /// redirects <see cref="System.Console.In"/> from a canned string so the
    /// otherwise-interactive prompts can be exercised deterministically.
    /// </summary>
    internal static class CommonInputSuite
    {
        private const string Id = "Common.Input";

        internal static TestSuiteDescriptor Build()
        {
            return new TestSuiteDescriptor(
                suiteId: Id,
                displayName: "Common - Input",
                cases: new[]
                {
                    // ---- InputBoolean, default = yes ----------------------------------
                    Case(Id, "Boolean_YesDefault_Empty", "InputBoolean returns yes-default on empty input", () =>
                        WithConsole("", () => Assert.True(Common.InputBoolean("q", true)))),

                    Case(Id, "Boolean_YesDefault_No", "InputBoolean('n') is false", () =>
                        WithConsole("n", () => Assert.False(Common.InputBoolean("q", true)))),

                    Case(Id, "Boolean_YesDefault_NoWord", "InputBoolean('no') is false", () =>
                        WithConsole("no", () => Assert.False(Common.InputBoolean("q", true)))),

                    // ---- InputBoolean, default = no -----------------------------------
                    Case(Id, "Boolean_NoDefault_Empty", "InputBoolean returns no-default on empty input", () =>
                        WithConsole("", () => Assert.False(Common.InputBoolean("q", false)))),

                    Case(Id, "Boolean_NoDefault_Yes", "InputBoolean('y') is true", () =>
                        WithConsole("y", () => Assert.True(Common.InputBoolean("q", false)))),

                    Case(Id, "Boolean_NoDefault_YesWord", "InputBoolean('yes') is true", () =>
                        WithConsole("yes", () => Assert.True(Common.InputBoolean("q", false)))),

                    // ---- InputString --------------------------------------------------
                    Case(Id, "String_DefaultOnEmpty", "InputString returns the default on empty input", () =>
                        WithConsole("", () => Assert.Equal("def", Common.InputString("q", "def", false)))),

                    Case(Id, "String_NullOnEmptyWhenAllowed", "InputString returns null on empty input when allowed", () =>
                        WithConsole("", () => Assert.Null(Common.InputString("q", null, true)))),

                    Case(Id, "String_ReturnsInput", "InputString returns the typed value", () =>
                        WithConsole("hello", () => Assert.Equal("hello", Common.InputString("q", null, false)))),

                    // ---- InputInteger -------------------------------------------------
                    Case(Id, "Integer_DefaultOnEmpty", "InputInteger returns the default on empty input", () =>
                        WithConsole("", () => Assert.Equal(9, Common.InputInteger("q", 9, true, false)))),

                    Case(Id, "Integer_ReturnsValue", "InputInteger parses a typed integer", () =>
                        WithConsole("42", () => Assert.Equal(42, Common.InputInteger("q", 0, true, false)))),

                    Case(Id, "Integer_RetriesOnInvalid", "InputInteger retries after invalid input", () =>
                        WithConsole("abc\n7", () => Assert.Equal(7, Common.InputInteger("q", 0, true, false)))),

                    Case(Id, "Integer_RetriesOnNegativeWhenPositiveOnly", "InputInteger retries a negative when positive-only", () =>
                        WithConsole("-5\n5", () => Assert.Equal(5, Common.InputInteger("q", 0, true, false)))),

                    Case(Id, "Integer_ZeroAllowed", "InputInteger accepts zero when allowed", () =>
                        WithConsole("0", () => Assert.Equal(0, Common.InputInteger("q", 9, true, true)))),

                    Case(Id, "Integer_NegativeAllowed", "InputInteger accepts a negative when not positive-only", () =>
                        WithConsole("-5", () => Assert.Equal(-5, Common.InputInteger("q", 0, false, false))))
                });
        }
    }
}
