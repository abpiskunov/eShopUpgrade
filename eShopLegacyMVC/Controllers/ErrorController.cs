using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorController : Controller
    {
        [Route("error")]
        public ActionResult Index()
        {
            return View("Error");
        }
    }
}
