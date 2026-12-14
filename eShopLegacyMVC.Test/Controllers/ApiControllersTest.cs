using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;
using System.Web.Http.Results;
using System.Web.Mvc;
using eShopLegacyMVC.Controllers.Api;
using eShopLegacyMVC.Controllers.WebApi;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Services;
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
            var result = new CatalogController2().Index() as JsonResult;

            Assert.IsNotNull(result);
            var message = result.Data.GetType().GetProperty("Message").GetValue(result.Data);
            Assert.AreEqual("Hello World!", message);
            // Default MVC 5 behavior: a GET to this action throws when the result executes.
            Assert.AreEqual(JsonRequestBehavior.DenyGet, result.JsonRequestBehavior);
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
            var result = new BrandsController(_service.Object).Get(2) as OkNegotiatedContentResult<CatalogBrand>;

            Assert.IsNotNull(result);
            Assert.AreEqual(".NET", result.Content.Brand);
        }

        [TestMethod]
        public void Brands_GetById_WithUnknownBrand_ReturnsNotFound()
        {
            Assert.IsInstanceOfType(new BrandsController(_service.Object).Get(99), typeof(NotFoundResult));
        }

        [TestMethod]
        public void Brands_Delete_WithExistingBrand_Returns200AndDoesNotDelete()
        {
            var result = new BrandsController(_service.Object).Delete(1) as ResponseMessageResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(HttpStatusCode.OK, result.Response.StatusCode);
            _service.Verify(s => s.RemoveCatalogItem(It.IsAny<CatalogItem>()), Times.Never());
        }

        [TestMethod]
        public void Brands_Delete_WithUnknownBrand_Returns404()
        {
            var result = new BrandsController(_service.Object).Delete(99) as ResponseMessageResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(HttpStatusCode.NotFound, result.Response.StatusCode);
        }

        [TestMethod]
        public void Files_Get_Returns200WithBrandsAsJsonArray()
        {
            var response = new FilesController(_service.Object).Get();

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var body = response.Content.ReadAsStringAsync().Result;
            Assert.AreEqual("[{\"Id\":1,\"Brand\":\"Azure\"},{\"Id\":2,\"Brand\":\".NET\"}]", body);
        }
    }
}
