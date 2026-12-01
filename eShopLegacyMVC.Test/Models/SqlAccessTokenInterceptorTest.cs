using System;
using System.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using eShopLegacyMVC.Models.Infrastructure;

namespace eShopLegacyMVC.Test.Models
{
    [TestClass]
    public class SqlAccessTokenInterceptorTest
    {
        private class FakeTokenProvider : IAccessTokenProvider
        {
            public int Calls;
            public string Token = "fake-token";
            public string GetAccessToken() { Calls++; return Token; }
        }

        private const string AzureConnectionString =
            "Server=tcp:example.database.windows.net,1433;Initial Catalog=db;Encrypt=True;";

        [TestMethod]
        public void Opening_PasswordlessConnection_SetsAccessToken()
        {
            var provider = new FakeTokenProvider();
            using (var connection = new SqlConnection(AzureConnectionString))
            {
                new SqlAccessTokenInterceptor(provider).Opening(connection, null);

                Assert.AreEqual("fake-token", connection.AccessToken);
                Assert.AreEqual(1, provider.Calls);
            }
        }

        [TestMethod]
        public void Opening_ReopenedConnection_RefreshesInterceptorOwnedToken()
        {
            var provider = new FakeTokenProvider();
            var interceptor = new SqlAccessTokenInterceptor(provider);
            using (var connection = new SqlConnection(AzureConnectionString))
            {
                interceptor.Opening(connection, null);
                provider.Token = "second-token";
                interceptor.Opening(connection, null);

                Assert.AreEqual("second-token", connection.AccessToken);
                Assert.AreEqual(2, provider.Calls);
            }
        }

        [TestMethod]
        public void Opening_ForeignAccessToken_IsLeftAlone()
        {
            var provider = new FakeTokenProvider();
            using (var connection = new SqlConnection(AzureConnectionString) { AccessToken = "caller-token" })
            {
                new SqlAccessTokenInterceptor(provider).Opening(connection, null);

                Assert.AreEqual("caller-token", connection.AccessToken);
                Assert.AreEqual(0, provider.Calls);
            }
        }

        [TestMethod]
        public void Opening_ConnectionWithOwnCredentials_DoesNotRequestToken()
        {
            var provider = new FakeTokenProvider();
            var strings = new[]
            {
                "Data Source=(local);Initial Catalog=db;Integrated Security=True",
                "Server=tcp:example.database.windows.net;Initial Catalog=db;User ID=u;Password=p",
                "Server=tcp:example.database.windows.net;Initial Catalog=db;Authentication=Active Directory Integrated",
            };

            foreach (var connectionString in strings)
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    new SqlAccessTokenInterceptor(provider).Opening(connection, null);
                    Assert.IsTrue(string.IsNullOrEmpty(connection.AccessToken), connectionString);
                }
            }
            Assert.AreEqual(0, provider.Calls);
        }

        [TestMethod]
        public void ParseExpiry_AcceptsEpochAndDateString()
        {
            Assert.AreEqual(DateTimeOffset.FromUnixTimeSeconds(1800000000),
                ManagedIdentityTokenProvider.ParseExpiry("1800000000"));
            Assert.AreEqual(new DateTimeOffset(2026, 12, 1, 14, 0, 0, TimeSpan.Zero),
                ManagedIdentityTokenProvider.ParseExpiry("12/01/2026 14:00:00 +00:00"));
        }
    }
}
