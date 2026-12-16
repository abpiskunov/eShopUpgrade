using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.StaticFiles;
using System.Threading.Tasks;

namespace eShopLegacyMVC.Controllers
{
    public class DocumentsController : Controller
    {
        private static readonly FileExtensionContentTypeProvider ContentTypes = new FileExtensionContentTypeProvider();

        private readonly FileService fileService;

        public DocumentsController(FileService fileService)
        {
            this.fileService = fileService;
        }

        // GET: Files
        public ActionResult Index()
        {
            var files = fileService.ListFiles();
            return View(files);
        }

        [OutputCache(PolicyName = "DocumentDownload")]
        public IActionResult Download(string filename)
        {
            var file = fileService.DownloadFile(filename);
            if (!ContentTypes.TryGetContentType(filename, out var contentType))
            {
                contentType = "application/octet-stream";
            }

            return File(file, contentType, filename);
        }

        public ActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> UploadDocument()
        {
            await fileService.UploadFileAsync(Request.Form.Files);
            return RedirectToAction("Index");
        }
    }
}