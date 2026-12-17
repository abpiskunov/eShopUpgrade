using Microsoft.AspNetCore.Http;

namespace eShopLegacy.Utilities
{
    public class WebHelper
    {
        // Assigned by the host at startup.
        public static IHttpContextAccessor HttpContextAccessor { get; set; }

        public static string UserAgent
        {
            get
            {
                var headers = HttpContextAccessor?.HttpContext?.Request?.Headers;
                return headers != null && headers.TryGetValue("User-Agent", out var value) && value.Count > 0
                    ? value.ToString()
                    : null;
            }
        }
    }
}
