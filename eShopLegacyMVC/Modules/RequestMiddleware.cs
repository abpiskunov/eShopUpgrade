using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace eShopLegacyMVC
{
    /// <summary>
    /// Track the machine name and the start time for the session inside the current session
    /// </summary>
    public class SessionInfoMiddleware
    {
        private readonly RequestDelegate next;

        public SessionInfoMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public Task InvokeAsync(HttpContext context)
        {
            var session = context.Session;
            if (session.GetString("MachineName") == null)
            {
                session.SetString("MachineName", Environment.MachineName);
                session.SetString("SessionStartTime", DateTime.Now.ToString());
            }

            return next(context);
        }
    }

    /// <summary>
    /// Sets the log4net per-request properties the begin-request handler used to set
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(RequestLoggingMiddleware));

        private readonly RequestDelegate next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public Task InvokeAsync(HttpContext context)
        {
            LogicalThreadContext.Properties["activityid"] = new ActivityIdHelper();

            LogicalThreadContext.Properties["requestinfo"] = new WebRequestInfo(context.Request);

            _log.Debug("WebApplication_BeginRequest");

            return next(context);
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
        private readonly string requestInfo;

        public WebRequestInfo(HttpRequest request)
        {
            requestInfo = request.GetEncodedPathAndQuery() + ", " + request.Headers.UserAgent;
        }

        public override string ToString() => requestInfo;
    }
}
