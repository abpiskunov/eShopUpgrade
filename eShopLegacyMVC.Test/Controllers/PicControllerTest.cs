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
        private Mock<IWebHostEnvironment> _mockEnvironment;
        private PicController _controller;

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
            var result = _controller.Index(invalidId) as StatusCodeResult;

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
            // This test requires special handling because it accesses the file system
            // We'll need to create a mock file system or setup Server.MapPath to return a path that works

            // Arrange
            int validId = 1;
            string testFileName = "testimage.png";
            string webRoot = Path.Combine(Path.GetTempPath(), "testpics_" + Guid.NewGuid().ToString("N"), "Pics");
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
                
                // Setup Server.MapPath to return our test directory
                _mockEnvironment.Setup(e => e.WebRootPath).Returns(Path.GetDirectoryName(webRoot));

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
                
                if (Directory.Exists(webRoot))
                    Directory.Delete(webRoot);
                
                if (Directory.Exists(Path.GetDirectoryName(webRoot)))
                    Directory.Delete(Path.GetDirectoryName(webRoot));
            }
        }
    }
}
