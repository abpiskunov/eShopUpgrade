using System.Reflection;
using eShopLegacyMVC.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace eShopLegacyMVC.Test.Services
{
    // app.config in this project mirrors the files:* appSettings of eShopLegacyMVC/Web.config
    // (with a test BasePath and a non-empty ServiceAccountId to expose the key mismatch).
    [TestClass]
    public class FileServiceCreateTest
    {
        private static FileServiceConfiguration CreatedConfiguration()
        {
            var service = FileService.Create();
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

        // Preserved behavior: Create() reads "Files:ServiceAccountUsername" but Web.config defines
        // "files:ServiceAccountId", so the username is never populated. The port must not fix this silently.
        [TestMethod]
        public void Create_DoesNotReadServiceAccountIdKey_UsernameStaysNull()
        {
            Assert.IsNull(CreatedConfiguration().ServiceAccountUsername);
        }
    }
}
