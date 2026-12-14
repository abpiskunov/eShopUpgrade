using System.Web;
using System.Web.Mvc;
using eShopLegacy.Models;
using eShopLegacyMVC.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace eShopLegacyMVC.Test.Controllers
{
    [TestClass]
    public class AspNetSessionControllerTest
    {
        private Mock<HttpSessionStateBase> _session;
        private AspNetSessionController _controller;

        [TestInitialize]
        public void Setup()
        {
            _session = new Mock<HttpSessionStateBase>();
            var context = MvcTestHelper.CreateHttpContext();
            context.SetupGet(c => c.Session).Returns(_session.Object);
            _controller = new AspNetSessionController();
            MvcTestHelper.Attach(_controller, context);
        }

        [TestMethod]
        public void Index_Get_UsesDemoItemSessionKeyAsModel()
        {
            var stored = new SessionDemoModel { IntSessionItem = 3, StringSessionItem = "x" };
            _session.SetupGet(s => s["DemoItem"]).Returns(stored);

            var result = _controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreSame(stored, result.Model);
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
            _session.VerifySet(s => s["DemoItem"] = posted, Times.Once());
        }
    }
}
