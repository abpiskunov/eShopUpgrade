using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using eShopLegacyMVC.Controllers;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Services;

namespace eShopLegacyMVC.Test.Controllers
{
    [TestClass]
    public class CatalogControllerTest
    {
        private Mock<ICatalogService> _mockCatalogService;
        private Mock<INewItemQueue> _mockQueue;
        private CatalogController _controller;

        [TestInitialize]
        public void Setup()
        {
            _mockCatalogService = new Mock<ICatalogService>();
            _mockQueue = new Mock<INewItemQueue>();
            _controller = new CatalogController(_mockCatalogService.Object, _mockQueue.Object);
        }

        [TestMethod]
        public void Details_WithNullId_ReturnsBadRequest()
        {
            var result = _controller.Details(null) as StatusCodeResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(400, result.StatusCode);
        }

        [TestMethod]
        public void Details_WithInvalidId_ReturnsNotFound()
        {
            int invalidId = 999;
            _mockCatalogService.Setup(s => s.FindCatalogItem(invalidId)).Returns((CatalogItem)null);

            var result = _controller.Details(invalidId) as NotFoundResult;

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Create_Get_ReturnsViewResult_WithBrandsAndTypes()
        {
            var brands = new List<CatalogBrand> { new CatalogBrand { Id = 1, Brand = "Brand 1" } };
            var types = new List<CatalogType> { new CatalogType { Id = 1, Type = "Type 1" } };
            _mockCatalogService.Setup(s => s.GetCatalogBrands()).Returns(brands);
            _mockCatalogService.Setup(s => s.GetCatalogTypes()).Returns(types);

            var result = _controller.Create() as ViewResult;

            Assert.IsNotNull(result);
            var model = result.Model as CatalogItem;
            Assert.IsNotNull(model);
            Assert.IsNotNull(result.ViewData["CatalogBrandId"]);
            Assert.IsNotNull(result.ViewData["CatalogTypeId"]);
        }

        [TestMethod]
        public void Create_Post_WithInvalidModel_ReturnsView_WithBrandsAndTypes()
        {
            var brands = new List<CatalogBrand> { new CatalogBrand { Id = 1, Brand = "Brand 1" } };
            var types = new List<CatalogType> { new CatalogType { Id = 1, Type = "Type 1" } };
            _mockCatalogService.Setup(s => s.GetCatalogBrands()).Returns(brands);
            _mockCatalogService.Setup(s => s.GetCatalogTypes()).Returns(types);

            var catalogItem = new CatalogItem { Id = 1, Name = null };
            _controller.ModelState.AddModelError("Name", "Required");

            var result = _controller.Create(catalogItem) as ViewResult;

            Assert.IsNotNull(result);
            var model = result.Model as CatalogItem;
            Assert.IsNotNull(model);
            Assert.AreEqual(catalogItem.Id, model.Id);
            Assert.IsNotNull(result.ViewData["CatalogBrandId"]);
            Assert.IsNotNull(result.ViewData["CatalogTypeId"]);
            _mockQueue.Verify(q => q.Send(It.IsAny<CatalogItem>()), Times.Never());
        }

        [TestMethod]
        public void Create_Post_WithValidModel_CreatesItem_SendsToQueue_AndRedirectsToIndex()
        {
            var catalogItem = new CatalogItem { Id = 1, Name = "New item" };
            var calls = new List<string>();
            _mockCatalogService.Setup(s => s.CreateCatalogItem(catalogItem)).Callback(() => calls.Add("create"));
            _mockQueue.Setup(q => q.Send(catalogItem)).Callback(() => calls.Add("send"));

            var result = _controller.Create(catalogItem) as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.ActionName);
            _mockQueue.Verify(q => q.Send(catalogItem), Times.Once());
            CollectionAssert.AreEqual(new[] { "create", "send" }, calls);
        }

        [TestMethod]
        public void Create_Post_WhenQueueSendFails_ExceptionSurfaces()
        {
            var catalogItem = new CatalogItem { Id = 1, Name = "New item" };
            _mockQueue.Setup(q => q.Send(catalogItem)).Throws(new System.InvalidOperationException("queue down"));

            Assert.ThrowsException<System.InvalidOperationException>(() => _controller.Create(catalogItem));
        }

        [TestMethod]
        public void Edit_Get_WithNullId_ReturnsBadRequest()
        {
            var result = _controller.Edit((int?)null) as StatusCodeResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(400, result.StatusCode);
        }

        [TestMethod]
        public void Edit_Get_WithInvalidId_ReturnsNotFound()
        {
            int invalidId = 999;
            _mockCatalogService.Setup(s => s.FindCatalogItem(invalidId)).Returns((CatalogItem)null);

            var result = _controller.Edit(invalidId) as NotFoundResult;

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Edit_Post_WithValidModel_RedirectsToIndex()
        {
            var catalogItem = new CatalogItem { Id = 1, Name = "Updated Item" };
            _mockCatalogService.Setup(s => s.UpdateCatalogItem(catalogItem)).Verifiable();

            var result = _controller.Edit(catalogItem) as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.ActionName);
            _mockCatalogService.Verify();
        }

        [TestMethod]
        public void Delete_Get_WithNullId_ReturnsBadRequest()
        {
            var result = _controller.Delete(null) as StatusCodeResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(400, result.StatusCode);
        }

        [TestMethod]
        public void DeleteConfirmed_WithValidId_RedirectsToIndex()
        {
            int validId = 1;
            var catalogItem = new CatalogItem { Id = validId, Name = "Test Item" };
            _mockCatalogService.Setup(s => s.FindCatalogItem(validId)).Returns(catalogItem);
            _mockCatalogService.Setup(s => s.RemoveCatalogItem(catalogItem)).Verifiable();

            var result = _controller.DeleteConfirmed(validId) as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.ActionName);
            _mockCatalogService.Verify();
        }
    }
}
