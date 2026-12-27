using System;
using System.Linq;
using DNTFrameworkCore.Querying;
using NUnit.Framework;
using Shouldly;

namespace DNTFrameworkCore.Tests.Querying
{
    [TestFixture]
    public class QueryableExtensionsTests
    {
        [Test]
        public void Sort_Should_Order_By_Id_Descending_When_No_Sort_Is_Supplied()
        {
            var rows = new[] {new {Id = 2}, new {Id = 1}, new {Id = 3}}.AsQueryable();

            var result = rows.Sort(Array.Empty<SortExpression>());

            result.Select(row => row.Id).ToArray().ShouldBe(new[] {3, 2, 1});
        }

        [Test]
        public void Sort_Should_Apply_Multiple_Fields_In_Sequence()
        {
            var rows = new[]
            {
                new {Id = 1, Name = "B"},
                new {Id = 2, Name = "A"},
                new {Id = 3, Name = "A"}
            }.AsQueryable();

            var result = rows.Sort(new[]
            {
                new SortExpression("Name", false),
                new SortExpression("Id", true)
            });

            result.Select(row => row.Id).ToArray().ShouldBe(new[] {3, 2, 1});
        }
    }
}
