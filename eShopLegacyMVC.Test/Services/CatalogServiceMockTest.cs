using System.Linq;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace eShopLegacyMVC.Test.Services
{
    [TestClass]
    public class CatalogServiceMockTest
    {
        [TestMethod]
        public void PreconfiguredData_Has12ItemsAnd5BrandsAnd4Types()
        {
            var service = new CatalogServiceMock();

            var page = service.GetCatalogItemsPaginated(100, 0);

            Assert.AreEqual(12, page.TotalItems);
            CollectionAssert.AreEqual(Enumerable.Range(1, 12).ToArray(), page.Data.Select(i => i.Id).ToArray());
            CollectionAssert.AreEqual(new[] { "Azure", ".NET", "Visual Studio", "SQL Server", "Other" }, service.GetCatalogBrands().Select(b => b.Brand).ToArray());
            CollectionAssert.AreEqual(new[] { "Mug", "T-Shirt", "Sheet", "USB Memory Stick" }, service.GetCatalogTypes().Select(t => t.Type).ToArray());
        }

        [TestMethod]
        public void GetCatalogItemsPaginated_SecondPageOf5_ReturnsItems6To10()
        {
            var page = new CatalogServiceMock().GetCatalogItemsPaginated(5, 1);

            Assert.AreEqual(1, page.ActualPage);
            Assert.AreEqual(5, page.ItemsPerPage);
            Assert.AreEqual(12, page.TotalItems);
            Assert.AreEqual(3, page.TotalPages);
            CollectionAssert.AreEqual(new[] { 6, 7, 8, 9, 10 }, page.Data.Select(i => i.Id).ToArray());
        }

        [TestMethod]
        public void GetCatalogItemsPaginated_ComposesBrandAndType()
        {
            var first = new CatalogServiceMock().GetCatalogItemsPaginated(10, 0).Data.First();

            Assert.AreEqual(".NET Bot Black Hoodie", first.Name);
            Assert.AreEqual(".NET", first.CatalogBrand.Brand);
            Assert.AreEqual("T-Shirt", first.CatalogType.Type);
            Assert.AreEqual(19.5M, first.Price);
            Assert.AreEqual("1.png", first.PictureFileName);
        }

        [TestMethod]
        public void FindCatalogItem_ReturnsItemOrNull()
        {
            var service = new CatalogServiceMock();

            Assert.AreEqual("Kudu Purple Hoodie", service.FindCatalogItem(8).Name);
            Assert.IsNull(service.FindCatalogItem(999));
        }

        [TestMethod]
        public void Create_AssignsNextId()
        {
            var service = new CatalogServiceMock();
            var item = new CatalogItem { Name = "new", CatalogBrandId = 1, CatalogTypeId = 1 };

            service.CreateCatalogItem(item);

            Assert.AreEqual(13, item.Id);
            Assert.AreSame(item, service.FindCatalogItem(13));
        }

        [TestMethod]
        public void Update_ReplacesItem_AndRemoveDeletesIt()
        {
            var service = new CatalogServiceMock();
            var modified = new CatalogItem { Id = 2, Name = "changed", CatalogBrandId = 1, CatalogTypeId = 1 };

            service.UpdateCatalogItem(modified);
            Assert.AreEqual("changed", service.FindCatalogItem(2).Name);

            service.RemoveCatalogItem(service.FindCatalogItem(2));
            Assert.IsNull(service.FindCatalogItem(2));
            Assert.AreEqual(11, service.GetCatalogItemsPaginated(100, 0).TotalItems);
        }
    }
}
