using eShopLegacy.Models;
using eShopLegacyMVC.Controllers;
using eShopLegacyMVC.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace eShopLegacyMVC.Test.Controllers
{
    [TestClass]
    public class AspNetSessionControllerTest
    {
        private TestSession _session;
        private AspNetSessionController _controller;

        [TestInitialize]
        public void Setup()
        {
            _session = new TestSession();
            var context = MvcTestHelper.CreateHttpContext();
            context.Session = _session;
            _controller = new AspNetSessionController();
            MvcTestHelper.Attach(_controller, context);
        }

        [TestMethod]
        public void Index_Get_UsesDemoItemSessionKeyAsModel()
        {
            _session.SetObject("DemoItem", new SessionDemoModel { IntSessionItem = 3, StringSessionItem = "x" });

            var result = _controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            var model = (SessionDemoModel)result.Model;
            Assert.AreEqual(3, model.IntSessionItem);
            Assert.AreEqual("x", model.StringSessionItem);
        }

        [TestMethod]
        public void Index_Get_WithEmptySession_ReturnsViewWithNullModel()
        {
            var result = _controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsNull(result.Model);
        }

        [TestMethod]
        public void Index_Post_StoresModelUnderDemoItemAndReturnsIt()
        {
            var posted = new SessionDemoModel { IntSessionItem = 9, StringSessionItem = "y" };

            var result = _controller.Index(posted) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreSame(posted, result.Model);
            var stored = _session.GetObject<SessionDemoModel>("DemoItem");
            Assert.AreEqual(9, stored.IntSessionItem);
            Assert.AreEqual("y", stored.StringSessionItem);
            Assert.IsTrue(_session.GetString("DemoItem").Contains("\"IntSessionItem\":9"));
        }
    }
}
