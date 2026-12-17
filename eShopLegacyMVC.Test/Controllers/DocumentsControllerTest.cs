using System;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using eShopLegacyMVC.Controllers;
using eShopLegacyMVC.Services;

namespace eShopLegacyMVC.Test.Controllers
{
    [TestClass]
    public class DocumentsControllerTest
    {
        [TestMethod]
        public void UploadDocument_WithNonMultipartBody_UploadsNothingAndRedirects()
        {
            var basePath = Path.Combine(Path.GetTempPath(), "eShopDocs_" + Guid.NewGuid());
            Directory.CreateDirectory(basePath);
            try
            {
                var httpContext = new DefaultHttpContext();
                httpContext.Request.ContentType = "text/plain";
                var controller = new DocumentsController(new FileService(new FileServiceConfiguration { BasePath = basePath }))
                {
                    ControllerContext = new ControllerContext { HttpContext = httpContext }
                };

                var result = controller.UploadDocument() as RedirectToActionResult;

                Assert.IsNotNull(result);
                Assert.AreEqual(0, Directory.GetFiles(basePath).Length);
            }
            finally
            {
                Directory.Delete(basePath, true);
            }
        }

        [TestMethod]
        public void UploadDocument_WithFileInputFieldFromUploadView_WritesFile()
        {
            // Arrange: the Upload view posts its file under the field name "fileInput"
            var basePath = Path.Combine(Path.GetTempPath(), "eShopDocs_" + Guid.NewGuid());
            Directory.CreateDirectory(basePath);
            try
            {
                var service = new FileService(new FileServiceConfiguration { BasePath = basePath });
                var content = new byte[] { 1, 2, 3 };
                var httpContext = new DefaultHttpContext();
                httpContext.Request.ContentType = "multipart/form-data";
                httpContext.Request.Form = new FormCollection(
                    new System.Collections.Generic.Dictionary<string, Microsoft.Extensions.Primitives.StringValues>(),
                    new FormFileCollection { new FormFile(new MemoryStream(content), 0, content.Length, "fileInput", "upload.txt") });
                var controller = new DocumentsController(service)
                {
                    ControllerContext = new ControllerContext { HttpContext = httpContext }
                };

                // Act
                var result = controller.UploadDocument() as RedirectToActionResult;

                // Assert
                Assert.IsNotNull(result);
                CollectionAssert.AreEqual(content, File.ReadAllBytes(Path.Combine(basePath, "upload.txt")));
            }
            finally
            {
                Directory.Delete(basePath, true);
            }
        }
    }
}
