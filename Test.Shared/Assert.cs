using System;
using System.Collections.Generic;
using System.Linq;

namespace ParityMatrix.Test.Shared
{
    /// <summary>
    /// Minimal, framework-agnostic assertion helpers used by the Touchstone test
    /// descriptors. On failure each method throws <see cref="TestAssertException"/>,
    /// which Touchstone (and every adapter) treats as a failed test case.
    /// </summary>
    public static class Assert
    {
        public static void True(bool condition, string message = null)
        {
            if (!condition) throw new TestAssertException(message ?? "Expected condition to be true, but it was false.");
        }

        public static void False(bool condition, string message = null)
        {
            if (condition) throw new TestAssertException(message ?? "Expected condition to be false, but it was true.");
        }

        public static void Equal<T>(T expected, T actual, string message = null)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new TestAssertException(message ?? $"Expected [{Format(expected)}] but got [{Format(actual)}].");
        }

        public static void NotEqual<T>(T notExpected, T actual, string message = null)
        {
            if (EqualityComparer<T>.Default.Equals(notExpected, actual))
                throw new TestAssertException(message ?? $"Expected a value different from [{Format(notExpected)}].");
        }

        public static void Null(object value, string message = null)
        {
            if (value != null) throw new TestAssertException(message ?? $"Expected null but got [{Format(value)}].");
        }

        public static void NotNull(object value, string message = null)
        {
            if (value == null) throw new TestAssertException(message ?? "Expected a non-null value but got null.");
        }

        public static void BytesEqual(byte[] expected, byte[] actual, string message = null)
        {
            if (expected == null && actual == null) return;
            if (expected == null || actual == null || expected.Length != actual.Length || !expected.SequenceEqual(actual))
                throw new TestAssertException(message ?? $"Byte arrays differ. Expected [{Hex(expected)}] but got [{Hex(actual)}].");
        }

        /// <summary>Asserts that <paramref name="action"/> throws an exception assignable to TException.</summary>
        public static TException Throws<TException>(Action action, string message = null) where TException : Exception
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            try
            {
                action();
            }
            catch (TException ex)
            {
                return ex;
            }
            catch (Exception ex)
            {
                throw new TestAssertException(message ?? $"Expected exception of type {typeof(TException).Name} but got {ex.GetType().Name}: {ex.Message}");
            }

            throw new TestAssertException(message ?? $"Expected exception of type {typeof(TException).Name} but no exception was thrown.");
        }

        /// <summary>Asserts that <paramref name="action"/> throws any exception.</summary>
        public static Exception ThrowsAny(Action action, string message = null)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            try
            {
                action();
            }
            catch (Exception ex)
            {
                return ex;
            }

            throw new TestAssertException(message ?? "Expected an exception but none was thrown.");
        }

        /// <summary>Asserts that <paramref name="action"/> does NOT throw.</summary>
        public static void DoesNotThrow(Action action, string message = null)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            try
            {
                action();
            }
            catch (Exception ex)
            {
                throw new TestAssertException(message ?? $"Expected no exception but got {ex.GetType().Name}: {ex.Message}");
            }
        }

        public static void Fail(string message)
        {
            throw new TestAssertException(message ?? "Test failed.");
        }

        private static string Format(object value)
        {
            if (value == null) return "null";
            return value.ToString();
        }

        private static string Hex(byte[] data)
        {
            if (data == null) return "null";
            return BitConverter.ToString(data).Replace("-", string.Empty);
        }
    }

    /// <summary>Exception raised by <see cref="Assert"/> when an assertion fails.</summary>
    public sealed class TestAssertException : Exception
    {
        public TestAssertException(string message) : base(message) { }
    }
}
