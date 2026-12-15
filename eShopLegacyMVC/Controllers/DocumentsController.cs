using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;

namespace eShopLegacyMVC.Controllers
{
    public class DocumentsController : Controller
    {
        private static readonly FileExtensionContentTypeProvider MimeTypes = new FileExtensionContentTypeProvider();

        private readonly IConfiguration configuration;

        public DocumentsController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        // GET: Files
        public IActionResult Index()
        {
            var files = FileService.Create(configuration).ListFiles();
            return View(files);
        }

        [ResponseCache(VaryByQueryKeys = new[] { "filename" }, Duration = int.MaxValue)]
        public IActionResult Download(string filename)
        {
            var fileService = FileService.Create(configuration);
            var file = fileService.DownloadFile(filename);
            if (!MimeTypes.TryGetContentType(filename, out var contentType))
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
            var fileService = FileService.Create(configuration);
            fileService.UploadFile(Request.Form.Files);
            return RedirectToAction("Index");
        }
    }
}
