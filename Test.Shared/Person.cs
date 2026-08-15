using System;

namespace ParityMatrix.Test.Shared
{
    /// <summary>
    /// Simple POCO exercised by the reflection / DataTable conversion helpers in
    /// <c>ParityMatrix.Common</c>. Property types deliberately cover every branch
    /// of the type switch used by those helpers (string, int, long, decimal, DateTime).
    /// </summary>
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public long Id { get; set; }
        public decimal Balance { get; set; }
        public DateTime Created { get; set; }
    }
}
