using Microsoft.AspNetCore.Http;

namespace eShopLegacy.Utilities
{
    public class WebHelper
    {
        private static IHttpContextAccessor _accessor;

        // Call once at startup with the host's IHttpContextAccessor.
        public static void Configure(IHttpContextAccessor accessor) => _accessor = accessor;

        public static string UserAgent => _accessor?.HttpContext?.Request.Headers["User-Agent"].ToString();
    }
}
