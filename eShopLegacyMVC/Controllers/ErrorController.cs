using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers
{
    // Replaces the global HandleErrorAttribute: unhandled exceptions render Views/Shared/Error.cshtml
    public class ErrorController : Controller
    {
        [Route("Error")]
        public IActionResult Index()
        {
            Response.StatusCode = StatusCodes.Status500InternalServerError;
            return View("Error");
        }
    }
}
