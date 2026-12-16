using System.Reflection;
using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace eShopLegacyMVC.Infrastructure
{
    /// <summary>
    /// Replaces HandleErrorAttribute: renders the shared Error view with a 500 status.
    /// </summary>
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private static readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IModelMetadataProvider metadataProvider;

        public GlobalExceptionFilter(IModelMetadataProvider metadataProvider)
        {
            this.metadataProvider = metadataProvider;
        }

        public void OnException(ExceptionContext context)
        {
            if (context.ExceptionHandled)
            {
                return;
            }

            _log.Error("Unhandled exception", context.Exception);

            context.Result = new ViewResult
            {
                ViewName = "Error",
                StatusCode = StatusCodes.Status500InternalServerError,
                ViewData = new ViewDataDictionary(metadataProvider, context.ModelState)
            };
            context.ExceptionHandled = true;
        }
    }
}
