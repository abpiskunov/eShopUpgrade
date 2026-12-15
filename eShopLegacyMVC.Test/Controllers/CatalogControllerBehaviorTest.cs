using System.Collections.Generic;
using System.Linq;
using eShopLegacyMVC.Controllers;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Services;
using eShopLegacyMVC.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace eShopLegacyMVC.Test.Controllers
{
    // Behavior-locking tests for the MVC CatalogController against a mocked ICatalogService.
    [TestClass]
    public class CatalogControllerBehaviorTest
    {
        private Mock<ICatalogService> _service;
        private CatalogController _controller;

        [TestInitialize]
        public void Setup()
        {
            _service = new Mock<ICatalogService>();
            _service.Setup(s => s.GetCatalogBrands()).Returns(new List<CatalogBrand> { new CatalogBrand { Id = 1, Brand = "Azure" }, new CatalogBrand { Id = 2, Brand = ".NET" } });
            _service.Setup(s => s.GetCatalogTypes()).Returns(new List<CatalogType> { new CatalogType { Id = 1, Type = "Mug" }, new CatalogType { Id = 2, Type = "T-Shirt" } });
            _controller = new CatalogController(_service.Object, new Mock<INewItemQueue>().Object);
            MvcTestHelper.Attach(_controller, MvcTestHelper.CreateHttpContext());
        }

        [TestMethod]
        public void Index_DefaultsToPageSize10PageIndex0_AndReturnsPaginatedViewModel()
        {
            var items = new List<CatalogItem> { new CatalogItem { Id = 1, Name = "a" }, new CatalogItem { Id = 2, Name = "b" } };
            _service.Setup(s => s.GetCatalogItemsPaginated(10, 0)).Returns(new PaginatedItemsViewModel<CatalogItem>(0, 10, 2, items));

            var result = _controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsNull(result.ViewName);
            var model = result.Model as PaginatedItemsViewModel<CatalogItem>;
            Assert.IsNotNull(model);
            Assert.AreEqual(2, model.TotalItems);
            _service.Verify(s => s.GetCatalogItemsPaginated(10, 0), Times.Once());
        }

        [TestMethod]
        public void Index_PassesPagingArguments_AndFillsPictureUriWithAbsolutePicRoute()
        {
            var items = new List<CatalogItem> { new CatalogItem { Id = 7, Name = "a" } };
            _service.Setup(s => s.GetCatalogItemsPaginated(3, 10)).Returns(new PaginatedItemsViewModel<CatalogItem>(10, 3, 31, items));

            var result = (ViewResult)_controller.Index(3, 10);

            var model = (PaginatedItemsViewModel<CatalogItem>)result.Model;
            Assert.AreEqual(11, model.TotalPages);
            Assert.AreEqual("http://localhost/items/7/pic", model.Data.Single().PictureUri);
        }

        [TestMethod]
        public void Details_WithExistingItem_ReturnsViewWithItemAndPictureUri()
        {
            _service.Setup(s => s.FindCatalogItem(5)).Returns(new CatalogItem { Id = 5, Name = "Roslyn" });

            var result = _controller.Details(5) as ViewResult;

            Assert.IsNotNull(result);
            var model = result.Model as CatalogItem;
            Assert.IsNotNull(model);
            Assert.AreEqual("Roslyn", model.Name);
            Assert.AreEqual("http://localhost/items/5/pic", model.PictureUri);
        }

        [TestMethod]
        public void Edit_Get_WithExistingItem_ReturnsViewWithSelectListsPreselected()
        {
            _service.Setup(s => s.FindCatalogItem(2)).Returns(new CatalogItem { Id = 2, Name = "n", CatalogBrandId = 2, CatalogTypeId = 1 });

            var result = _controller.Edit(2) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(CatalogItem));
            var brands = result.ViewData["CatalogBrandId"] as SelectList;
            var types = result.ViewData["CatalogTypeId"] as SelectList;
            Assert.IsNotNull(brands);
            Assert.IsNotNull(types);
            Assert.AreEqual(2, brands.SelectedValue);
            Assert.AreEqual(1, types.SelectedValue);
            Assert.AreEqual("Brand", brands.DataTextField);
            Assert.AreEqual("Type", types.DataTextField);
            Assert.AreEqual(2, brands.Count());
        }

        [TestMethod]
        public void Edit_Post_WithInvalidModel_ReturnsViewWithModelAndDoesNotUpdate()
        {
            var item = new CatalogItem { Id = 2, CatalogBrandId = 1, CatalogTypeId = 2 };
            _controller.ModelState.AddModelError("Name", "Required");

            var result = _controller.Edit(item) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreSame(item, result.Model);
            _service.Verify(s => s.UpdateCatalogItem(It.IsAny<CatalogItem>()), Times.Never());
        }

        [TestMethod]
        public void Delete_Get_WithExistingItem_ReturnsViewWithItem()
        {
            _service.Setup(s => s.FindCatalogItem(4)).Returns(new CatalogItem { Id = 4, Name = "x" });

            var result = _controller.Delete(4) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(4, ((CatalogItem)result.Model).Id);
        }

        [TestMethod]
        public void Delete_Get_WithMissingItem_ReturnsNotFound()
        {
            _service.Setup(s => s.FindCatalogItem(404)).Returns((CatalogItem)null);

            Assert.IsInstanceOfType(_controller.Delete(404), typeof(NotFoundResult));
        }

        [TestMethod]
        public void Details_WithExistingItem_DoesNotTouchBrandsOrTypes()
        {
            _service.Setup(s => s.FindCatalogItem(5)).Returns(new CatalogItem { Id = 5 });

            _controller.Details(5);

            _service.Verify(s => s.GetCatalogBrands(), Times.Never());
            _service.Verify(s => s.GetCatalogTypes(), Times.Never());
        }
    }
}
