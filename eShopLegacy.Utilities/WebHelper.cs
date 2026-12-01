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
        // Set once at startup from the host's IHttpContextAccessor.
        public static IHttpContextAccessor HttpContextAccessor { get; set; }

        public static string UserAgent => HttpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].ToString();
#endif
    }
}
