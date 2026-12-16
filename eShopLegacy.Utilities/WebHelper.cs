#if NETFRAMEWORK
using System.Web;
#else
using Microsoft.AspNetCore.Http;
#endif

namespace eShopLegacy.Utilities
{
    public class WebHelper
    {
#if NETFRAMEWORK
        public static string UserAgent => HttpContext.Current.Request.UserAgent;
#else
        private static IHttpContextAccessor _accessor;

        // Call once at startup with the host's IHttpContextAccessor.
        public static void Configure(IHttpContextAccessor accessor) => _accessor = accessor;

        public static string UserAgent => _accessor?.HttpContext?.Request.Headers["User-Agent"].ToString();
#endif
    }
}
