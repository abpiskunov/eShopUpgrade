using Microsoft.AspNetCore.Http;

namespace eShopLegacy.Utilities
{
    public class WebHelper
    {
        // HttpContextAccessor shares one static AsyncLocal holder, so a new instance sees the context set by the host's AddHttpContextAccessor registration.
        private static readonly HttpContextAccessor Accessor = new HttpContextAccessor();

        public static string UserAgent => Accessor.HttpContext?.Request.Headers.UserAgent.ToString();
    }
}