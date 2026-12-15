using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers
{
    public class ErrorController : Controller
    {
        [Route("Error")]
        public IActionResult Index()
        {
            return View("Error");
        }
    }
}
