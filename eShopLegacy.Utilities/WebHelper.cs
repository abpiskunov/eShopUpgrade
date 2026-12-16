#if NET472
﻿using System.Web;
#else
using Microsoft.AspNetCore.Http;
#endif

namespace eShopLegacy.Utilities
{
    public class WebHelper
    {
#if NET472
        public static string UserAgent => HttpContext.Current.Request.UserAgent;
#else
        private static IHttpContextAccessor _httpContextAccessor;

        // Call once at startup: WebHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());
        public static void Configure(IHttpContextAccessor httpContextAccessor) => _httpContextAccessor = httpContextAccessor;

        public static string UserAgent => _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].ToString();
#endif
    }
}