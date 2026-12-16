using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Mvc;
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

        [ResponseCache(VaryByQueryKeys = new[] { "filename" }, Duration = int.MaxValue)]
        public FileResult Download(string filename)
        {
            var file = fileService.DownloadFile(filename);
            if (!contentTypeProvider.TryGetContentType(filename, out var contentType))
            {
                contentType = "application/octet-stream";
            }

            FileContentResult fc = new FileContentResult(file, contentType);
            fc.FileDownloadName = filename;
            return fc;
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