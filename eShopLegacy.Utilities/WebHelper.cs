using Microsoft.AspNetCore.Http;

namespace eShopLegacy.Utilities
{
    public class WebHelper
    {
        // Assigned by the host at startup.
        public static IHttpContextAccessor HttpContextAccessor { get; set; }

        public static string UserAgent => HttpContextAccessor?.HttpContext?.Request?.Headers["User-Agent"].ToString();
    }
}
