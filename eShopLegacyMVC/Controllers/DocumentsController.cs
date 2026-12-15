using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.StaticFiles;

namespace eShopLegacyMVC.Controllers
{
    public class DocumentsController : Controller
    {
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

        [OutputCache(Duration = int.MaxValue, VaryByQueryKeys = new[] { "filename" })]
        public IActionResult Download(string filename)
        {
            var file = fileService.DownloadFile(filename);
            if (!new FileExtensionContentTypeProvider().TryGetContentType(filename, out var contentType))
            {
                contentType = "application/octet-stream";
            }

            return File(file, contentType, filename);
        }

        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public IActionResult UploadDocument()
        {
            fileService.UploadFile(Request.Form.Files);
            return RedirectToAction("Index");
        }
    }
}
