using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using Touchstone.Core;
using static ParityMatrix.Test.Shared.TestSuites;

namespace ParityMatrix.Test.Shared
{
    /// <summary>Tests for the reflection / DataTable conversion helpers in <see cref="Common"/>.</summary>
    internal static class CommonDataTableSuite
    {
        private const string Id = "Common.DataTable";

        private static DataTable Sample(int rows = 2)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Age", typeof(int));
            dt.Columns.Add("Id", typeof(long));
            dt.Columns.Add("Balance", typeof(decimal));
            dt.Columns.Add("Created", typeof(DateTime));

            dt.Rows.Add("Alice", 30, 1000L, 12.50m, new DateTime(2020, 1, 1));
            if (rows > 1) dt.Rows.Add("Bob", 25, 2000L, 7.25m, new DateTime(2021, 2, 2));
            return dt;
        }

        internal static TestSuiteDescriptor Build()
        {
            string personType = typeof(Person).AssemblyQualifiedName;

            return new TestSuiteDescriptor(
                suiteId: Id,
                displayName: "Common - DataTable / reflection",
                cases: new[]
                {
                    // ---- DataTableToListObject (reflection by type name) --------------
                    Case(Id, "ToListObject", "DataTableToListObject materializes rows via reflection", () =>
                    {
                        List<object> list = Common.DataTableToListObject(Sample(), personType);
                        Assert.NotNull(list);
                        Assert.Equal(2, list.Count);
                        Person first = (Person)list[0];
                        Assert.Equal("Alice", first.Name);
                        Assert.Equal(30, first.Age);
                        Assert.Equal(1000L, first.Id);
                        Assert.Equal(12.50m, first.Balance);
                    }),

                    Case(Id, "ToListObject_NullTable", "DataTableToListObject(null) returns null", () =>
                        Assert.Null(Common.DataTableToListObject(null, personType))),

                    Case(Id, "ToListObject_EmptyType", "DataTableToListObject returns null when the type name is empty", () =>
                        Assert.Null(Common.DataTableToListObject(Sample(), string.Empty))),

                    // ---- DataTableToObject (reflection, single row) ------------------
                    Case(Id, "ToObject_SingleRow", "DataTableToObject returns one object for a single row", () =>
                    {
                        object obj = Common.DataTableToObject(Sample(1), personType);
                        Assert.NotNull(obj);
                        Assert.Equal("Alice", ((Person)obj).Name);
                    }),

                    Case(Id, "ToObject_MultipleRowsNull", "DataTableToObject returns null when row count != 1", () =>
                        Assert.Null(Common.DataTableToObject(Sample(2), personType))),

                    // ---- Generic DataTableToObject<T> / DataRowToObject<T> -----------
                    Case(Id, "ToObjectGeneric", "DataTableToObject<T> returns the first row", () =>
                    {
                        Person p = Common.DataTableToObject<Person>(Sample());
                        Assert.NotNull(p);
                        Assert.Equal("Alice", p.Name);
                        Assert.Equal(30, p.Age);
                    }),

                    Case(Id, "ToObjectGeneric_EmptyReturnsDefault", "DataTableToObject<T> returns default when there are no rows", () =>
                        Assert.Null(Common.DataTableToObject<Person>(new DataTable()))),

                    Case(Id, "RowToObjectGeneric", "DataRowToObject<T> maps a single row", () =>
                    {
                        DataTable dt = Sample();
                        Person p = Common.DataRowToObject<Person>(dt.Rows[1]);
                        Assert.NotNull(p);
                        Assert.Equal("Bob", p.Name);
                        Assert.Equal(25, p.Age);
                    }),

                    // ---- DataTableToList<T> extension --------------------------------
                    Case(Id, "ToListGeneric", "DataTableToList<T> maps every row", () =>
                    {
                        IList<Person> people = Common.DataTableToList<Person>(Sample());
                        Assert.NotNull(people);
                        Assert.Equal(2, people.Count);
                        Assert.Equal("Alice", people[0].Name);
                        Assert.Equal("Bob", people[1].Name);
                    }),

                    Case(Id, "ToListGeneric_Mappings", "DataTableToList<T> honors an explicit column mapping", () =>
                    {
                        Dictionary<string, string> mappings = new Dictionary<string, string> { { "Name", "Name" } };
                        IList<Person> people = Common.DataTableToList<Person>(Sample(), mappings);
                        Assert.NotNull(people);
                        Assert.Equal(2, people.Count);
                        Assert.Equal("Alice", people[0].Name);
                        Assert.Equal(0, people[0].Age); // Age not mapped -> default
                    }),

                    // ---- Dynamic conversions -----------------------------------------
                    Case(Id, "ToListDynamic", "DataTableToListDynamic exposes columns as members", () =>
                    {
                        List<dynamic> list = Common.DataTableToListDynamic(Sample());
                        Assert.NotNull(list);
                        Assert.Equal(2, list.Count);
                        IDictionary<string, object> row0 = (IDictionary<string, object>)list[0];
                        Assert.Equal("Alice", (string)row0["Name"]);
                    }),

                    Case(Id, "ToListDynamic_NullReturnsEmpty", "DataTableToListDynamic(null) returns an empty list", () =>
                    {
                        List<dynamic> list = Common.DataTableToListDynamic(null);
                        Assert.NotNull(list);
                        Assert.Equal(0, list.Count);
                    }),

                    Case(Id, "ToDynamic", "DataTableToDynamic exposes the first row", () =>
                    {
                        object dyn = Common.DataTableToDynamic(Sample());
                        IDictionary<string, object> map = (IDictionary<string, object>)dyn;
                        Assert.Equal("Alice", (string)map["Name"]);
                    }),

                    // ---- Dictionary conversions --------------------------------------
                    Case(Id, "ToListDictionary", "DataTableToListDictionary maps rows to dictionaries", () =>
                    {
                        List<Dictionary<string, object>> list = Common.DataTableToListDictionary(Sample());
                        Assert.NotNull(list);
                        Assert.Equal(2, list.Count);
                        Assert.Equal((object)30, list[0]["Age"]);
                    }),

                    Case(Id, "ToListDictionary_NullReturnsEmpty", "DataTableToListDictionary(null) returns an empty list", () =>
                    {
                        List<Dictionary<string, object>> list = Common.DataTableToListDictionary(null);
                        Assert.NotNull(list);
                        Assert.Equal(0, list.Count);
                    }),

                    Case(Id, "ToDictionary", "DataTableToDictionary maps the first row", () =>
                    {
                        Dictionary<string, object> map = Common.DataTableToDictionary(Sample());
                        Assert.NotNull(map);
                        Assert.Equal("Alice", (string)map["Name"]);
                    }),

                    // ---- ObjectToDictionary ------------------------------------------
                    Case(Id, "ObjectToDictionary", "ObjectToDictionary stringifies public properties", () =>
                    {
                        Person p = new Person { Name = "Alice", Age = 30, Id = 1000L, Balance = 12.50m, Created = new DateTime(2020, 1, 1) };
                        Dictionary<string, object> map = Common.ObjectToDictionary(p);
                        Assert.NotNull(map);
                        Assert.Equal("Alice", (string)map["Name"]);
                        Assert.Equal("30", (string)map["Age"]);
                    }),

                    Case(Id, "ObjectToDictionary_SkipsNullValues", "ObjectToDictionary omits properties whose value is null", () =>
                    {
                        // Name is null and must be skipped; the non-null value types remain.
                        Person p = new Person { Name = null, Age = 30, Id = 1000L, Balance = 12.50m, Created = new DateTime(2020, 1, 1) };
                        Dictionary<string, object> map = Common.ObjectToDictionary(p);
                        Assert.NotNull(map);
                        Assert.False(map.ContainsKey("Name"), "Null-valued Name should have been skipped.");
                        Assert.Equal("30", (string)map["Age"]);
                    })
                });
        }
    }
}
