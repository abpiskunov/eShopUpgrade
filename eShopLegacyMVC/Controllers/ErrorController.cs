using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers
{
    [AllowAnonymous]
    public class ErrorController : Controller
    {
        // Replaces the global HandleErrorAttribute: unhandled exceptions are rendered with Views/Shared/Error.cshtml
        [Route("Error")]
        public IActionResult Index()
        {
            return View("~/Views/Shared/Error.cshtml");
        }
    }
}