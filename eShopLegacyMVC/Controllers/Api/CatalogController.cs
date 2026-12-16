using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers.Api
{
    public class CatalogController2 : Controller
    {
        [HttpGet("api")]
        public IActionResult Index()
        {
            return Json(new { Message = "Hello World!" });
        }
    }
}