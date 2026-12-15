using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using System;
using System.Diagnostics;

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
        private readonly HttpContext context;

        public WebRequestInfo(HttpContext context)
        {
            this.context = context;
        }

        public override string ToString()
        {
            return context.Request.GetEncodedPathAndQuery() + ", " + context.Request.Headers.UserAgent;
        }
    }
}
