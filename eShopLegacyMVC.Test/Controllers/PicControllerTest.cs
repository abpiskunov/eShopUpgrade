using System;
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
        private PicController _controller;
        private Mock<IWebHostEnvironment> _mockEnvironment;

        [TestInitialize]
        public void Setup()
        {
            _mockCatalogService = new Mock<ICatalogService>();
            _mockEnvironment = new Mock<IWebHostEnvironment>();
            _controller = new PicController(_mockCatalogService.Object, _mockEnvironment.Object);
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
            Assert.AreEqual(400, result.StatusCode);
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
            // This test requires special handling because it accesses the file system
            // The mocked content root points at a temp directory containing Pics/testimage.png

            // Arrange
            int validId = 1;
            string testFileName = "testimage.png";
            string contentRoot = Path.Combine(Path.GetTempPath(), "testpics_" + Guid.NewGuid());
            string webRoot = Path.Combine(contentRoot, "Pics");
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
                
                // Point the content root at our test directory
                _mockEnvironment.Setup(e => e.ContentRootPath).Returns(contentRoot);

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
                
                if (Directory.Exists(contentRoot))
                    Directory.Delete(contentRoot, true);
            }
        }
    }
}
