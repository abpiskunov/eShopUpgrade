using Microsoft.AspNetCore.Http;

namespace eShopLegacy.Utilities
{
    public class WebHelper
    {
        private static IHttpContextAccessor accessor;

        public static void Configure(IHttpContextAccessor httpContextAccessor)
        {
            accessor = httpContextAccessor;
        }

        public static string UserAgent => accessor?.HttpContext?.Request.Headers.UserAgent.ToString();
    }
}