using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace eShopLegacyMVC.Infrastructure
{
    /// <summary>
    /// Replaces Application_BeginRequest: sets the log4net context properties for the request.
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private static readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly RequestDelegate next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public Task InvokeAsync(HttpContext context)
        {
            LogicalThreadContext.Properties["activityid"] = new ActivityIdHelper();

            LogicalThreadContext.Properties["requestinfo"] = new WebRequestInfo(context);

            _log.Debug("WebApplication_BeginRequest");

            return next(context);
        }
    }

    /// <summary>
    /// Replaces Session_Start: tracks the machine name and the start time inside a new session.
    /// </summary>
    public class SessionStartMiddleware
    {
        private readonly RequestDelegate next;

        public SessionStartMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await context.Session.LoadAsync();

            if (context.Session.GetString("MachineName") == null)
            {
                context.Session.SetString("MachineName", Environment.MachineName);
                context.Session.SetString("SessionStartTime", DateTime.Now.ToString());
            }

            await next(context);
        }
    }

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

        public WebRequestInfo(HttpContext context)
        {
            rawUrl = context.Features.Get<IHttpRequestFeature>()?.RawTarget ?? (context.Request.Path + context.Request.QueryString.ToString());
            userAgent = context.Request.Headers.UserAgent.ToString();
        }

        public override string ToString()
        {
            return rawUrl + ", " + userAgent;
        }
    }
}
