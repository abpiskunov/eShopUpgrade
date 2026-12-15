using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using eShopLegacyMVC.Controllers;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Services;

namespace eShopLegacyMVC.Test.Controllers
{
    [TestClass]
    public class PicControllerTest
    {
        private Mock<ICatalogService> _mockCatalogService;
        private Mock<IWebHostEnvironment> _mockEnvironment;
        private PicController _controller;
        private string _contentRoot;

        [TestInitialize]
        public void Setup()
        {
            _mockCatalogService = new Mock<ICatalogService>();
            _contentRoot = Path.Combine(Path.GetTempPath(), "piccontroller-" + Path.GetRandomFileName());
            Directory.CreateDirectory(Path.Combine(_contentRoot, "Pics"));
            _mockEnvironment = new Mock<IWebHostEnvironment>();
            _mockEnvironment.SetupGet(e => e.ContentRootPath).Returns(_contentRoot);
            _controller = new PicController(_mockCatalogService.Object, _mockEnvironment.Object);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_contentRoot))
            {
                Directory.Delete(_contentRoot, true);
            }
        }

        [TestMethod]
        public void Index_WithInvalidId_ReturnsBadRequest()
        {
            var result = _controller.Index(0) as StatusCodeResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(400, result.StatusCode);
        }

        [TestMethod]
        public void Index_WithNonExistingItem_ReturnsNotFound()
        {
            int nonExistingId = 999;
            _mockCatalogService.Setup(s => s.FindCatalogItem(nonExistingId)).Returns((CatalogItem)null);

            var result = _controller.Index(nonExistingId) as NotFoundResult;

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Index_WithValidItem_ReturnsFileResult()
        {
            int validId = 1;
            string testFileName = "testimage.png";
            byte[] testFileContent = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }; // PNG header
            File.WriteAllBytes(Path.Combine(_contentRoot, "Pics", testFileName), testFileContent);
            var catalogItem = new CatalogItem { Id = validId, Name = "Test Item", PictureFileName = testFileName };
            _mockCatalogService.Setup(s => s.FindCatalogItem(validId)).Returns(catalogItem);

            var result = _controller.Index(validId) as FileContentResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("image/png", result.ContentType);
            CollectionAssert.AreEqual(testFileContent, result.FileContents);
        }
    }
}
