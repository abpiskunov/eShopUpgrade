using System.Text.Json;
using eShopLegacy.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers
{
    public class AspNetSessionController : Controller
    {
        private const string SessionKey = "DemoItem";

        // GET: AspNetCoreSession
        public IActionResult Index()
        {
            var json = HttpContext.Session.GetString(SessionKey);
            var model = json is null ? null : JsonSerializer.Deserialize<SessionDemoModel>(json);
            return View(model);
        }

        // POST: AspNetCoreSession
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(SessionDemoModel demoModel)
        {
            HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(demoModel));
            return View(demoModel);
        }
    }
}
