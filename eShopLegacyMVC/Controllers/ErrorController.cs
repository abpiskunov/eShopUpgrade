using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers
{
    // Target of UseExceptionHandler; replaces HandleErrorAttribute.
    public class ErrorController : Controller
    {
        [Route("Error")]
        public IActionResult Index()
        {
            return View("~/Views/Shared/Error.cshtml");
        }
    }
}
