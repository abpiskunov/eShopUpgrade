using eShopLegacyMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers
{
    // STUB:package Microsoft.AspNet.Identity | types: UserManager, SignInManager, IAuthenticationManager | task: tsk_01M9W7CBX69W6E3Z3N7ESGX7XB
    // Login/Register/LogOff POSTs return 501 until ASP.NET Core Identity replaces this stub.
    [Authorize]
    public class AccountController : Controller
    {
        //
        // GET: /Account/Login
        [AllowAnonymous]
        public IActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        //
        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model, string returnUrl)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        //
        // GET: /Account/Register
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        //
        // POST: /Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        //
        // POST: /Account/LogOff
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult LogOff()
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }
    }
}
