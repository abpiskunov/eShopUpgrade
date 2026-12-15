using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using eShopLegacyMVC.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Routing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace eShopLegacyMVC.Test
{
    internal static class MvcTestHelper
    {
        public static DefaultHttpContext CreateHttpContext()
        {
            var context = new DefaultHttpContext();
            context.Request.Scheme = "http";
            context.Request.Host = new HostString("localhost");
            return context;
        }

        // Stands in for endpoint routing: only the named pic route that CatalogController uses to build PictureUri.
        public static void Attach(Controller controller, HttpContext httpContext)
        {
            controller.ControllerContext = new ControllerContext(new ActionContext(httpContext, new RouteData(), new ControllerActionDescriptor()));

            var url = new Mock<IUrlHelper>();
            url.Setup(u => u.RouteUrl(It.IsAny<UrlRouteContext>())).Returns<UrlRouteContext>(ctx =>
            {
                Assert.AreEqual(PicController.GetPicRouteName, ctx.RouteName);
                var values = new RouteValueDictionary(ctx.Values);
                return $"{ctx.Protocol}://localhost/items/{values["catalogItemId"]}/pic";
            });
            controller.Url = url.Object;
        }
    }

    // Minimal in-memory ISession for controller tests.
    internal class TestSession : ISession
    {
        private readonly Dictionary<string, byte[]> store = new Dictionary<string, byte[]>();

        public bool IsAvailable => true;
        public string Id { get; } = Guid.NewGuid().ToString();
        public IEnumerable<string> Keys => store.Keys;
        public void Clear() => store.Clear();
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public void Remove(string key) => store.Remove(key);
        public void Set(string key, byte[] value) => store[key] = value;
        public bool TryGetValue(string key, out byte[] value) => store.TryGetValue(key, out value);
    }
}
