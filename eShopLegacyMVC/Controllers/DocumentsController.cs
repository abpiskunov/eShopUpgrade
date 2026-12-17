using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;

namespace eShopLegacyMVC.Controllers
{
    public class DocumentsController : Controller
    {
        private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new FileExtensionContentTypeProvider();

        private readonly IConfiguration configuration;

        public DocumentsController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        // GET: Files
        public ActionResult Index()
        {
            var files = FileService.Create(configuration).ListFiles();
            return View(files);
        }

        [OutputCache(VaryByQueryKeys = new[] { "filename" }, Duration = int.MaxValue)]
        public FileResult Download(string filename)
        {
            var fileService = FileService.Create(configuration);
            var file = fileService.DownloadFile(filename);
            if (!ContentTypeProvider.TryGetContentType(filename, out var contentType))
            {
                contentType = "application/octet-stream";
            }
            FileContentResult fc = new FileContentResult(file, contentType);
            fc.FileDownloadName = filename;
            return fc;
        }

        public ActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UploadDocument()
        {
            var fileService = FileService.Create(configuration);
            fileService.UploadFile(Request.Form.Files);
            return RedirectToAction("Index");
        }
    }
}