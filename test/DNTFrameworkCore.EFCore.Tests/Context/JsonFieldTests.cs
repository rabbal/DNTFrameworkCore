using System.ComponentModel.DataAnnotations.Schema;
using DNTFrameworkCore.EFCore.Context.Converters.Json;
using DNTFrameworkCore.Serialization;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using Shouldly;

namespace DNTFrameworkCore.EFCore.Tests.Context
{
    [TestFixture]
    public class JsonFieldTests
    {
        private class Record
        {
            [JsonField] public string[] Values { get; set; }
            [JsonField] public string[] Ignored { get; set; }
            [JsonField, NotMapped] public string[] Unmapped { get; set; }
        }

        [Test]
        public void AddJsonFields_Should_Respect_Ignored_Properties_And_Round_Trip_Values()
        {
            var builder = new ModelBuilder();
            builder.Entity<Record>().Ignore(x => x.Ignored);

            builder.AddJsonFields();

            var entity = builder.Model.FindEntityType(typeof(Record));
            entity.FindProperty(nameof(Record.Ignored)).ShouldBeNull();
            entity.FindProperty(nameof(Record.Unmapped)).ShouldBeNull();
            var property = entity.FindProperty(nameof(Record.Values));
            var converter = property.GetValueConverter();
            var values = new[] {"first", "second"};
            var json = converter.ConvertToProvider(values);
            ((string[]) converter.ConvertFromProvider(json)).ShouldBe(values);
            property.GetValueComparer().Snapshot(values).ShouldNotBeSameAs(values);
        }
    }
}
