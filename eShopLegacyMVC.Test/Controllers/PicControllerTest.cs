using System;
using System.IO;
using System.Net;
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
        private PicController _controller;
        private Mock<IWebHostEnvironment> _mockEnv;
        private string _contentRoot;

        [TestInitialize]
        public void Setup()
        {
            _mockCatalogService = new Mock<ICatalogService>();
            _contentRoot = Path.Combine(Path.GetTempPath(), "testpics-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(_contentRoot, "Pics"));
            _mockEnv = new Mock<IWebHostEnvironment>();
            _mockEnv.Setup(e => e.ContentRootPath).Returns(_contentRoot);
            _controller = new PicController(_mockCatalogService.Object, _mockEnv.Object);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_contentRoot))
                Directory.Delete(_contentRoot, true);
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
        public void Index_WithPictureOutsidePics_ReturnsNotFound()
        {
            File.WriteAllBytes(Path.Combine(_contentRoot, "secret.png"), new byte[] { 1, 2, 3 });
            var item = new CatalogItem { Id = 1, Name = "Evil", PictureFileName = Path.Combine("..", "secret.png") };
            _mockCatalogService.Setup(s => s.FindCatalogItem(1)).Returns(item);

            var result = _controller.Index(1);

            Assert.IsInstanceOfType<NotFoundResult>(result);
        }

        [TestMethod]
        public void Index_WithValidItem_ReturnsFileResult()
        {
            // This test requires special handling because it accesses the file system
            // It writes a real image under the temp <ContentRootPath>/Pics that the mocked IWebHostEnvironment points to

            // Arrange
            int validId = 1;
            string testFileName = "testimage.png";
            string webRoot = Path.Combine(_contentRoot, "Pics");
            string testFilePath = Path.Combine(webRoot, testFileName);
            
            // Ensure test directory exists
            Directory.CreateDirectory(webRoot);
            
            // Create a test file
            byte[] testFileContent = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }; // PNG header
            try
            {
                File.WriteAllBytes(testFilePath, testFileContent);

                var catalogItem = new CatalogItem { Id = validId, Name = "Test Item", PictureFileName = testFileName };
                _mockCatalogService.Setup(s => s.FindCatalogItem(validId)).Returns(catalogItem);

                // Act
                var result = _controller.Index(validId) as FileContentResult;

                // Assert
                Assert.IsNotNull(result);
                Assert.AreEqual("image/png", result.ContentType);
                CollectionAssert.AreEqual(testFileContent, result.FileContents);
            }
            finally
            {
                // Cleanup
                if (File.Exists(testFilePath))
                    File.Delete(testFilePath);
            }
        }
    }
}