using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace eShopLegacyMVC.Models.Infrastructure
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
        private readonly string requestInfo;

        public WebRequestInfo(HttpRequest request)
        {
            requestInfo = request?.Path + request?.QueryString + ", " + request?.Headers.UserAgent;
        }

        public override string ToString() => requestInfo;
    }
}
