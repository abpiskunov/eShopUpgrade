using System.Collections.Generic;
using System.Linq;
using eShopLegacyMVC.Controllers.Api;
using eShopLegacyMVC.Controllers.WebApi;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace eShopLegacyMVC.Test.Controllers
{
    [TestClass]
    public class ApiControllersTest
    {
        private Mock<ICatalogService> _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new Mock<ICatalogService>();
            _service.Setup(s => s.GetCatalogBrands()).Returns(new List<CatalogBrand>
            {
                new CatalogBrand { Id = 1, Brand = "Azure" },
                new CatalogBrand { Id = 2, Brand = ".NET" }
            });
        }

        [TestMethod]
        public void ApiCatalog_Index_ReturnsHelloWorldJson()
        {
            var result = new CatalogController2().Index() as DenyGetJsonResult;

            Assert.IsNotNull(result);
            var message = result.Value.GetType().GetProperty("Message").GetValue(result.Value);
            Assert.AreEqual("Hello World!", message);
        }

        [TestMethod]
        public void Brands_Get_ReturnsAllBrands()
        {
            var brands = new BrandsController(_service.Object).Get().ToList();

            CollectionAssert.AreEqual(new[] { 1, 2 }, brands.Select(b => b.Id).ToArray());
            CollectionAssert.AreEqual(new[] { "Azure", ".NET" }, brands.Select(b => b.Brand).ToArray());
        }

        [TestMethod]
        public void Brands_GetById_WithExistingBrand_ReturnsOkWithBrand()
        {
            var result = new BrandsController(_service.Object).Get(2) as OkObjectResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(".NET", ((CatalogBrand)result.Value).Brand);
        }

        [TestMethod]
        public void Brands_GetById_WithUnknownBrand_ReturnsNotFound()
        {
            Assert.IsInstanceOfType(new BrandsController(_service.Object).Get(99), typeof(NotFoundResult));
        }

        [TestMethod]
        public void Brands_Delete_WithExistingBrand_Returns200AndDoesNotDelete()
        {
            var result = new BrandsController(_service.Object).Delete(1) as OkResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(200, result.StatusCode);
            _service.Verify(s => s.RemoveCatalogItem(It.IsAny<CatalogItem>()), Times.Never());
        }

        [TestMethod]
        public void Brands_Delete_WithUnknownBrand_Returns404()
        {
            var result = new BrandsController(_service.Object).Delete(99) as NotFoundResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(404, result.StatusCode);
        }

        [TestMethod]
        public void Files_Get_Returns200WithBrandsAsJsonArray()
        {
            var result = new FilesController(_service.Object).Get() as FileStreamResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("application/json", result.ContentType);
            string body;
            using (var reader = new System.IO.StreamReader(result.FileStream))
            {
                body = reader.ReadToEnd();
            }
            Assert.AreEqual("[{\"Id\":1,\"Brand\":\"Azure\"},{\"Id\":2,\"Brand\":\".NET\"}]", body);
        }
    }
}
