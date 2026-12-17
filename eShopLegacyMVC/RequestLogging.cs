using eShopLegacy.Utilities;
using log4net;
using Microsoft.AspNetCore.Http;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;

namespace eShopLegacyMVC
{
    // Ports Application_BeginRequest and Session_Start from the old Global.asax.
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
            LogicalThreadContext.Properties["requestinfo"] = new WebRequestInfo();

            _log.Debug("WebApplication_BeginRequest");

            return next(context);
        }
    }

    // Records the machine name and start time once per session, as Session_Start did.
    public class SessionStartMiddleware
    {
        private readonly RequestDelegate next;

        public SessionStartMiddleware(RequestDelegate next)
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
        public override string ToString()
        {
            var request = WebHelper.HttpContextAccessor?.HttpContext?.Request;
            return request?.Path.Add(request.QueryString).ToString() + ", " + WebHelper.UserAgent;
        }
    }
}
