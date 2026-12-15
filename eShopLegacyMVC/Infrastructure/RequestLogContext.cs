using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using System;
using System.Diagnostics;

namespace eShopLegacyMVC.Infrastructure
{
    // log4net property values: ToString() is evaluated when a log event is rendered.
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
            return request.Path + request.QueryString.ToString() + ", " + request.Headers.UserAgent;
        }
    }
}
