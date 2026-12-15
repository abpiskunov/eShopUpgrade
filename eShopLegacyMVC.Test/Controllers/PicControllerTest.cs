using System;
using System.IO;
using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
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
        private string _webRoot;

        [TestInitialize]
        public void Setup()
        {
            _mockCatalogService = new Mock<ICatalogService>();

            _webRoot = Path.Combine(Path.GetTempPath(), "testpics_" + Guid.NewGuid());
            Directory.CreateDirectory(Path.Combine(_webRoot, "Pics"));
            _mockEnvironment = new Mock<IWebHostEnvironment>();
            _mockEnvironment.Setup(e => e.WebRootPath).Returns(_webRoot);

            _controller = new PicController(_mockCatalogService.Object, _mockEnvironment.Object);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_webRoot))
                Directory.Delete(_webRoot, true);
        }

        [TestMethod]
        public void Index_WithInvalidId_ReturnsBadRequest()
        {
            // Arrange
            int invalidId = 0;

            // Act
            var result = _controller.Index(invalidId) as BadRequestResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, result.StatusCode);
        }

        [TestMethod]
        public void Index_WithNonExistingItem_ReturnsNotFound()
        {
            // Arrange
            int nonExistingId = 999;
            _mockCatalogService.Setup(s => s.FindCatalogItem(nonExistingId)).Returns((CatalogItem)null);

            // Act
            var result = _controller.Index(nonExistingId) as NotFoundResult;

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Index_WithValidItem_ReturnsFileResult()
        {
            // Arrange
            int validId = 1;
            string testFileName = "testimage.png";
            byte[] testFileContent = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }; // PNG header
            File.WriteAllBytes(Path.Combine(_webRoot, "Pics", testFileName), testFileContent);

            var catalogItem = new CatalogItem { Id = validId, Name = "Test Item", PictureFileName = testFileName };
            _mockCatalogService.Setup(s => s.FindCatalogItem(validId)).Returns(catalogItem);

            // Act
            var result = _controller.Index(validId) as FileContentResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("image/png", result.ContentType);
            CollectionAssert.AreEqual(testFileContent, result.FileContents);
        }
    }
}
