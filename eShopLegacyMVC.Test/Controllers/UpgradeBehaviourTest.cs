using System.Collections.Generic;
using eShopLegacy.Utilities;
using eShopLegacyMVC.Controllers;
using eShopLegacyMVC.Controllers.WebApi;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace eShopLegacyMVC.Test.Controllers
{
    [TestClass]
    public class UpgradeBehaviourTest
    {
        [TestMethod]
        public void FilesGet_ReturnsApplicationJson()
        {
            var service = new Mock<ICatalogService>();
            service.Setup(s => s.GetCatalogBrands()).Returns(new List<CatalogBrand> { new CatalogBrand { Id = 1, Brand = "Azure" } });

            var result = new FilesController(service.Object)            .Get() as FileResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("application/json", result.ContentType);
        }

        [TestMethod]
        public void IdentityV2Hash_VerifiesInV2CompatibilityMode()
        {
            // Identity 2 hash of "Passw0rd!": 0x00 marker, 16-byte salt (0..15), PBKDF2-HMACSHA1, 1000 iterations, 32-byte subkey
            const string v2Hash = "AAABAgMEBQYHCAkKCwwNDg8mGGxJ6RXbpV3Eeve8lImVPiBvo46mNFMTIr+N+UuQ6w==";
            var hasher = new PasswordHasher<ApplicationUser>(Options.Create(new PasswordHasherOptions
            {
                CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV2
            }));
            var user = new ApplicationUser();

            Assert.AreEqual(PasswordVerificationResult.Success, hasher.VerifyHashedPassword(user, v2Hash, "Passw0rd!"));
            Assert.AreEqual(PasswordVerificationResult.Failed, hasher.VerifyHashedPassword(user, v2Hash, "wrong"));
        }

        [TestMethod]
        public void CreatePost_PublishesThroughINewItemPublisher()
        {
            var publisher = new Mock<INewItemPublisher>();
            var controller = new CatalogController(new Mock<ICatalogService>().Object, publisher.Object);
            var item = new CatalogItem { Name = "New item" };

            var result = controller.Create(item);

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
            publisher.Verify(p => p.Publish(item), Times.Once);
        }
    }
}
