using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers.Api
{
    // MVC 5's Json() defaults to JsonRequestBehavior.DenyGet: a GET throws, which surfaces as HTTP 500. Preserved from the original.
    public class DenyGetJsonResult : JsonResult
    {
        public DenyGetJsonResult(object value) : base(value)
        {
        }

        public override Task ExecuteResultAsync(ActionContext context)
        {
            if (string.Equals(context.HttpContext.Request.Method, "GET", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("This request has been blocked because sensitive information could be disclosed to third party web sites when this is used in a GET request. To allow GET requests, set JsonRequestBehavior to AllowGet.");
            }

            return base.ExecuteResultAsync(context);
        }
    }
}
