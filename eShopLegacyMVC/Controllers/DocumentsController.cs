using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.StaticFiles;

namespace eShopLegacyMVC.Controllers
{
    public class DocumentsController : Controller
    {
        private static readonly FileExtensionContentTypeProvider contentTypeProvider = new FileExtensionContentTypeProvider();

        private readonly FileService fileService;

        public DocumentsController(FileService fileService)
        {
            this.fileService = fileService;
        }

        // GET: Files
        public IActionResult Index()
        {
            var files = fileService.ListFiles();
            return View(files);
        }

        [OutputCache(VaryByQueryKeys = new[] { "filename" }, Duration = int.MaxValue)]
        public IActionResult Download(string filename)
        {
            var file = fileService.DownloadFile(filename);
            if (!contentTypeProvider.TryGetContentType(filename, out var contentType))
            {
                contentType = "application/octet-stream";
            }
            return new FileContentResult(file, contentType)
            {
                FileDownloadName = filename
            };
        }

        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public IActionResult UploadDocument()
        {
            // The view posts the field "fileInput"; accept every uploaded file whatever its field name.
            // Non-multipart bodies carry no files, as Request.Files did before.
            fileService.UploadFile(Request.HasFormContentType ? Request.Form.Files : new FormFileCollection());
            return RedirectToAction("Index");
        }
    }
}
