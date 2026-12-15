using System.Linq;
using eShopLegacyMVC.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace eShopLegacyMVC.Test.Models
{
    [TestClass]
    public class CatalogDBContextTest
    {
        private static CatalogDBContext CreateContext() =>
            new CatalogDBContext(new DbContextOptionsBuilder<CatalogDBContext>().UseInMemoryDatabase("catalog-" + System.Guid.NewGuid()).Options);

        [TestMethod]
        public void CatalogDBContext_HasDbSets()
        {
            using var context = CreateContext();

            Assert.IsNotNull(context.CatalogItems);
            Assert.IsNotNull(context.CatalogBrands);
            Assert.IsNotNull(context.CatalogTypes);
        }

        [TestMethod]
        public void CatalogDBContext_MapsExistingTableNames()
        {
            using var context = CreateContext();

            Assert.AreEqual("Catalog", context.Model.FindEntityType(typeof(CatalogItem)).GetTableName());
            Assert.AreEqual("CatalogBrand", context.Model.FindEntityType(typeof(CatalogBrand)).GetTableName());
            Assert.AreEqual("CatalogType", context.Model.FindEntityType(typeof(CatalogType)).GetTableName());
        }

        [TestMethod]
        public void CatalogDBContext_ConfiguresRelationshipsAndRequiredFields()
        {
            using var context = CreateContext();
            var item = context.Model.FindEntityType(typeof(CatalogItem));

            var foreignKeys = item.GetForeignKeys().Select(f => f.PrincipalEntityType.ClrType).ToList();
            CollectionAssert.Contains(foreignKeys, typeof(CatalogBrand));
            CollectionAssert.Contains(foreignKeys, typeof(CatalogType));
            Assert.IsFalse(item.FindProperty(nameof(CatalogItem.Name)).IsNullable);
            Assert.AreEqual(50, item.FindProperty(nameof(CatalogItem.Name)).GetMaxLength());
        }

        [TestMethod]
        public void CatalogDBContext_RoundTripsItemWithBrandAndType()
        {
            var options = new DbContextOptionsBuilder<CatalogDBContext>().UseInMemoryDatabase("rt-" + System.Guid.NewGuid()).Options;
            using (var context = new CatalogDBContext(options))
            {
                context.CatalogBrands.Add(new CatalogBrand { Id = 1, Brand = "Test Brand" });
                context.CatalogTypes.Add(new CatalogType { Id = 1, Type = "Test Type" });
                context.CatalogItems.Add(new CatalogItem { Id = 1, Name = "Test Item", CatalogBrandId = 1, CatalogTypeId = 1 });
                context.SaveChanges();
            }

            using (var context = new CatalogDBContext(options))
            {
                var item = context.CatalogItems.Include(i => i.CatalogBrand).Include(i => i.CatalogType).Single();
                Assert.AreEqual("Test Brand", item.CatalogBrand.Brand);
                Assert.AreEqual("Test Type", item.CatalogType.Type);
            }
        }
    }
}
