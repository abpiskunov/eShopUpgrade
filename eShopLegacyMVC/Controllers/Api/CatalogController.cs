using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers.Api
{
    [Route("api")]
    public class CatalogController2 : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return new DenyGetJsonResult(new { Message = "Hello World!" });
        }
    }
}
