using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Xml.Serialization;
using Azure.Messaging.ServiceBus;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using eShopLegacyMVC.Controllers;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Services;
using eShopLegacyMVC.ViewModel;

namespace eShopLegacyMVC.Test.Controllers
{
    [TestClass]
    public class CatalogControllerTest
    {
        private Mock<ICatalogService> _mockCatalogService;
        private Mock<IQueueMessageSender> _mockSender;
        private CatalogController _controller;

        [TestInitialize]
        public void Setup()
        {
            _mockCatalogService = new Mock<ICatalogService>();
            _mockSender = new Mock<IQueueMessageSender>();
            _controller = new CatalogController(_mockCatalogService.Object, _mockSender.Object);
        }

        [TestMethod]
        public void Details_WithNullId_ReturnsBadRequest()
        {
            // Act
            var result = _controller.Details(null) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, result.StatusCode);
        }

        [TestMethod]
        public void Details_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidId = 999;
            _mockCatalogService.Setup(s => s.FindCatalogItem(invalidId)).Returns((CatalogItem)null);

            // Act
            var result = _controller.Details(invalidId) as HttpNotFoundResult;

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Create_Get_ReturnsViewResult_WithBrandsAndTypes()
        {
            // Arrange
            var brands = new List<CatalogBrand> { new CatalogBrand { Id = 1, Brand = "Brand 1" } };
            var types = new List<CatalogType> { new CatalogType { Id = 1, Type = "Type 1" } };
            _mockCatalogService.Setup(s => s.GetCatalogBrands()).Returns(brands);
            _mockCatalogService.Setup(s => s.GetCatalogTypes()).Returns(types);

            // Act
            var result = _controller.Create() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            var model = result.Model as CatalogItem;
            Assert.IsNotNull(model);
            Assert.IsNotNull(result.ViewBag.CatalogBrandId);
            Assert.IsNotNull(result.ViewBag.CatalogTypeId);
        }

        [TestMethod]
        public void Create_Post_WithInvalidModel_ReturnsView_WithBrandsAndTypes()
        {
            // Arrange
            var brands = new List<CatalogBrand> { new CatalogBrand { Id = 1, Brand = "Brand 1" } };
            var types = new List<CatalogType> { new CatalogType { Id = 1, Type = "Type 1" } };
            _mockCatalogService.Setup(s => s.GetCatalogBrands()).Returns(brands);
            _mockCatalogService.Setup(s => s.GetCatalogTypes()).Returns(types);

            var catalogItem = new CatalogItem { Id = 1, Name = null };
            _controller.ModelState.AddModelError("Name", "Required");

            // Act
            var result = _controller.Create(catalogItem) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            var model = result.Model as CatalogItem;
            Assert.IsNotNull(model);
            Assert.AreEqual(catalogItem.Id, model.Id);
            Assert.IsNotNull(result.ViewBag.CatalogBrandId);
            Assert.IsNotNull(result.ViewBag.CatalogTypeId);
        }

        [TestMethod]
        public void Create_Post_WithValidModel_CreatesItem_SendsOneXmlMessage_AndRedirectsToIndex()
        {
            // Arrange
            var catalogItem = new CatalogItem { Name = "Widget", Price = 12.5m, CatalogTypeId = 2, CatalogBrandId = 3 };
            string subject = null, contentType = null, body = null;
            int sendCount = 0;
            _mockSender.Setup(s => s.Send(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string, string>((sub, ct, b) => { sendCount++; subject = sub; contentType = ct; body = b; });

            // Act
            var result = _controller.Create(catalogItem) as RedirectToRouteResult;

            // Assert
            _mockCatalogService.Verify(s => s.CreateCatalogItem(catalogItem), Times.Once());
            Assert.AreEqual(1, sendCount);
            Assert.AreEqual("New catalog item", subject);
            Assert.AreEqual("application/xml", contentType);
            CatalogItem sent;
            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(body)))
            {
                sent = (CatalogItem)new XmlSerializer(typeof(CatalogItem)).Deserialize(stream);
            }
            Assert.AreEqual("Widget", sent.Name);
            Assert.AreEqual(12.5m, sent.Price);
            Assert.AreEqual(2, sent.CatalogTypeId);
            Assert.AreEqual(3, sent.CatalogBrandId);
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);
        }

        [TestMethod]
        public void Create_Post_WithInvalidModel_DoesNotSendMessage()
        {
            // Arrange
            _mockCatalogService.Setup(s => s.GetCatalogBrands()).Returns(new List<CatalogBrand>());
            _mockCatalogService.Setup(s => s.GetCatalogTypes()).Returns(new List<CatalogType>());
            _controller.ModelState.AddModelError("Name", "Required");

            // Act
            _controller.Create(new CatalogItem());

            // Assert
            _mockSender.Verify(s => s.Send(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never());
            _mockCatalogService.Verify(s => s.CreateCatalogItem(It.IsAny<CatalogItem>()), Times.Never());
        }

        [TestMethod]
        public void ServiceBusSender_QueueName_DefaultsToNewItems_AndHonorsConfiguration()
        {
            Assert.AreEqual("newitems", new ServiceBusQueueMessageSender("", null).QueueName);
            Assert.AreEqual("newitems", new ServiceBusQueueMessageSender("", "  ").QueueName);
            Assert.AreEqual("custom", new ServiceBusQueueMessageSender("", "custom").QueueName);
        }

        [DataTestMethod]
        [DataRow(null, "newitems")]
        [DataRow("custom-items", "custom-items")]
        public void Create_Post_WithServiceBusSender_SendsToConfiguredQueue(string configuredQueue, string expectedEntityPath)
        {
            // Arrange
            var sentMessages = new List<ServiceBusMessage>();
            var mockSbSender = new Mock<ServiceBusSender>();
            mockSbSender.Setup(s => s.SendMessageAsync(It.IsAny<ServiceBusMessage>(), It.IsAny<CancellationToken>()))
                .Callback<ServiceBusMessage, CancellationToken>((m, _) => sentMessages.Add(m))
                .Returns(Task.CompletedTask);
            var createdEntityPaths = new List<string>();
            var mockClient = new Mock<ServiceBusClient>();
            mockClient.Setup(c => c.CreateSender(It.IsAny<string>()))
                .Callback<string>(createdEntityPaths.Add)
                .Returns(mockSbSender.Object);
            string clientNamespace = null;
            var sender = new ServiceBusQueueMessageSender("example.servicebus.windows.net", configuredQueue,
                ns => { clientNamespace = ns; return mockClient.Object; });
            var controller = new CatalogController(_mockCatalogService.Object, sender);
            var catalogItem = new CatalogItem { Name = "Widget", Price = 12.5m, CatalogTypeId = 2, CatalogBrandId = 3 };

            // Act
            var result = controller.Create(catalogItem) as RedirectToRouteResult;

            // Assert
            Assert.AreEqual("example.servicebus.windows.net", clientNamespace);
            CollectionAssert.AreEqual(new[] { expectedEntityPath }, createdEntityPaths);
            Assert.AreEqual(1, sentMessages.Count);
            Assert.AreEqual("New catalog item", sentMessages[0].Subject);
            Assert.AreEqual("application/xml", sentMessages[0].ContentType);
            CatalogItem sent;
            using (var stream = sentMessages[0].Body.ToStream())
            {
                sent = (CatalogItem)new XmlSerializer(typeof(CatalogItem)).Deserialize(stream);
            }
            Assert.AreEqual("Widget", sent.Name);
            Assert.AreEqual(12.5m, sent.Price);
            Assert.AreEqual(2, sent.CatalogTypeId);
            Assert.AreEqual(3, sent.CatalogBrandId);
            Assert.AreEqual("Index", result.RouteValues["action"]);
        }

        [TestMethod]
        public void ServiceBusSender_WithEmptyNamespace_SkipsSendWithoutThrowing()
        {
            new ServiceBusQueueMessageSender("", "newitems").Send("New catalog item", "application/xml", "<a/>");
        }
        [TestMethod]
        public void Edit_Get_WithNullId_ReturnsBadRequest()
        {
            // Act
            var result = _controller.Edit((int?)null) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, result.StatusCode);
        }

        [TestMethod]
        public void Edit_Get_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidId = 999;
            _mockCatalogService.Setup(s => s.FindCatalogItem(invalidId)).Returns((CatalogItem)null);

            // Act
            var result = _controller.Edit(invalidId) as HttpNotFoundResult;

            // Assert            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Edit_Post_WithValidModel_RedirectsToIndex()
        {
            // Arrange
            var catalogItem = new CatalogItem { Id = 1, Name = "Updated Item" };
            _mockCatalogService.Setup(s => s.UpdateCatalogItem(catalogItem)).Verifiable();

            // Act
            var result = _controller.Edit(catalogItem) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);
            _mockCatalogService.Verify();
        }

        [TestMethod]
        public void Delete_Get_WithNullId_ReturnsBadRequest()
        {
            // Act
            var result = _controller.Delete(null) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, result.StatusCode);
        }

        [TestMethod]
        public void DeleteConfirmed_WithValidId_RedirectsToIndex()
        {
            // Arrange
            int validId = 1;
            var catalogItem = new CatalogItem { Id = validId, Name = "Test Item" };
            _mockCatalogService.Setup(s => s.FindCatalogItem(validId)).Returns(catalogItem);
            _mockCatalogService.Setup(s => s.RemoveCatalogItem(catalogItem)).Verifiable();

            // Act
            var result = _controller.DeleteConfirmed(validId) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);
            _mockCatalogService.Verify();
        }
    }
}
