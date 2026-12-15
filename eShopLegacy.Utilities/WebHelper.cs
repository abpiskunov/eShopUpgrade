using Microsoft.AspNetCore.Http;

namespace eShopLegacy.Utilities
{
    public class WebHelper
    {
        private static IHttpContextAccessor _accessor;

        public static void Configure(IHttpContextAccessor accessor) => _accessor = accessor;

        public static string UserAgent => _accessor?.HttpContext?.Request?.Headers["User-Agent"].ToString() ?? string.Empty;
    }
}
