using Microsoft.AspNetCore.Http;

namespace eShopLegacy.Utilities
{
    public class WebHelper
    {
        private static IHttpContextAccessor _httpContextAccessor;

        // Call once at startup: WebHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());
        public static void Configure(IHttpContextAccessor httpContextAccessor) => _httpContextAccessor = httpContextAccessor;

        public static string UserAgent => _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].ToString();
    }
}