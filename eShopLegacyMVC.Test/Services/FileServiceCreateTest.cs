using System.Collections.Generic;
using System.Reflection;
using eShopLegacyMVC.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace eShopLegacyMVC.Test.Services
{
    [TestClass]
    public class FileServiceCreateTest
    {
        private static FileServiceConfiguration CreatedConfiguration()
        {
            // Keys mirror the files:* defaults, with a non-empty ServiceAccountId to expose the key mismatch.
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string>
            {
                ["files:BasePath"] = @"C:\eShopTestFiles",
                ["files:ServiceAccountId"] = "someuser",
                ["files:ServiceAccountDomain"] = "",
                ["files:ServiceAccountPassword"] = ""
            }).Build();
            var service = FileService.Create(config);
            var field = typeof(FileService).GetField("configuration", BindingFlags.Instance | BindingFlags.NonPublic);
            return (FileServiceConfiguration)field.GetValue(service);
        }

        [TestMethod]
        public void Create_ReadsBasePathDomainAndPasswordFromFilesKeys()
        {
            var configuration = CreatedConfiguration();

            Assert.AreEqual(@"C:\eShopTestFiles", configuration.BasePath);
            Assert.AreEqual(string.Empty, configuration.ServiceAccountDomain);
            Assert.AreEqual(string.Empty, configuration.ServiceAccountPassword);
        }

        // Preserved behavior: Create() reads "Files:ServiceAccountUsername" but the config defines
        // "files:ServiceAccountId", so the username is never populated. The port must not fix this silently.
        [TestMethod]
        public void Create_DoesNotReadServiceAccountIdKey_UsernameStaysNull()
        {
            Assert.IsNull(CreatedConfiguration().ServiceAccountUsername);
        }
    }
}
