using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using eShopLegacyMVC.Controllers;
using Moq;

namespace eShopLegacyMVC.Test
{
    internal static class MvcTestHelper
    {
        public static Mock<HttpContextBase> CreateHttpContext()
        {
            var request = new Mock<HttpRequestBase>();
            request.SetupGet(r => r.Url).Returns(new Uri("http://localhost/"));
            request.SetupGet(r => r.ApplicationPath).Returns("/");

            var response = new Mock<HttpResponseBase>();
            response.Setup(r => r.ApplyAppPathModifier(It.IsAny<string>())).Returns<string>(s => s);

            var context = new Mock<HttpContextBase>();
            context.SetupGet(c => c.Request).Returns(request.Object);
            context.SetupGet(c => c.Response).Returns(response.Object);
            return context;
        }

        // Registers only the named pic route that CatalogController uses to build PictureUri.
        public static void Attach(Controller controller, Mock<HttpContextBase> httpContext)
        {
            var routes = new RouteCollection();
            routes.Add(PicController.GetPicRouteName, new Route("items/{catalogItemId}/pic", new MvcRouteHandler()));

            var requestContext = new RequestContext(httpContext.Object, new RouteData());
            controller.ControllerContext = new ControllerContext(requestContext, controller);
            controller.Url = new UrlHelper(requestContext, routes);
        }
    }
}
