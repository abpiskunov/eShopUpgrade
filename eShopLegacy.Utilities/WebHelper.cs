using Microsoft.AspNetCore.Http;

namespace eShopLegacy.Utilities
{
    public class WebHelper
    {
        // Wave 2 must assign this at startup, e.g. WebHelper.HttpContextAccessor = app.Services.GetRequiredService<IHttpContextAccessor>();
        public static IHttpContextAccessor HttpContextAccessor { get; set; }

        public static string UserAgent => HttpContextAccessor?.HttpContext?.Request.Headers.UserAgent.ToString();
    }
}