using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace eShopLegacyMVC.Logging
{
    public class ActivityIdHelper
    {
        public override string ToString()
        {
            if (Trace.CorrelationManager.ActivityId == Guid.Empty)
            {
                Trace.CorrelationManager.ActivityId = Guid.NewGuid();
            }

            return Trace.CorrelationManager.ActivityId.ToString();
        }
    }

    public class WebRequestInfo
    {
        private readonly string rawUrl;
        private readonly string userAgent;

        public WebRequestInfo(HttpRequest request)
        {
            rawUrl = request.Path + request.QueryString.Value;
            userAgent = request.Headers["User-Agent"].ToString();
        }

        public override string ToString() => rawUrl + ", " + userAgent;
    }
}
