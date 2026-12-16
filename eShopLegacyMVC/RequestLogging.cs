using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace eShopLegacyMVC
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
        private readonly HttpRequest request;

        public WebRequestInfo(HttpRequest request)
        {
            this.request = request;
        }

        public override string ToString()
        {
            return request.Path + request.QueryString.ToString() + ", " + request.Headers["User-Agent"];
        }
    }
}
