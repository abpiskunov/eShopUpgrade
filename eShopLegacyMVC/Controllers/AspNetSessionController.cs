using eShopLegacy.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace eShopLegacyMVC.Controllers
{
    public class AspNetSessionController : Controller
    {
        private const string SessionKey = "DemoItem";

        // GET: AspNetCoreSession
        public IActionResult Index()
        {
            var json = HttpContext.Session.GetString(SessionKey);
            var model = json == null ? null : JsonSerializer.Deserialize<SessionDemoModel>(json);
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
