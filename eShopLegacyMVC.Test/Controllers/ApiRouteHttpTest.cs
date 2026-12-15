using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace eShopLegacyMVC.Test.Controllers
{
    [TestClass]
    public class ApiRouteHttpTest
    {
        [TestMethod]
        public async Task GetApi_Returns500_AsDenyGetDid()
        {
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseSetting("UseMockData", "true"));
            using var client = factory.CreateClient();

            var response = await client.GetAsync("/api");

            Assert.AreEqual(HttpStatusCode.InternalServerError, response.StatusCode);
        }
    }
}
