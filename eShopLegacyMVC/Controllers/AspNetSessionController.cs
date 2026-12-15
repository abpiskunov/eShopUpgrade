using eShopLegacy.Models;
using eShopLegacyMVC.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers
{
    public class AspNetSessionController : Controller
    {
        public const string DemoItemKey = "DemoItem";

        // GET: AspNetCoreSession
        public IActionResult Index()
        {
            var model = HttpContext.Session.GetObject<SessionDemoModel>(DemoItemKey);
            return View(model);
        }

        // POST: AspNetCoreSession
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(SessionDemoModel demoModel)
        {
            HttpContext.Session.SetObject(DemoItemKey, demoModel);
            return View(demoModel);
        }
    }
}
