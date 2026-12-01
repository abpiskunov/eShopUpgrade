using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace eShopLegacyMVC.Test
{
    [TestClass]
    public class LogConfigurationTest
    {
        [TestMethod]
        public void ResolveLogFile_WithoutOverride_KeepsConfiguredFile()
        {
            Assert.AreEqual(@"logFiles\myapp.log", LogConfiguration.ResolveLogFile(null, @"logFiles\myapp.log"));
            Assert.AreEqual(@"logFiles\myapp.log", LogConfiguration.ResolveLogFile("  ", @"logFiles\myapp.log"));
        }

        [TestMethod]
        public void ResolveLogFile_WithOverride_UsesDirectory()
        {
            Assert.AreEqual(Path.Combine(@"D:\home\LogFiles", "myapp.log"), LogConfiguration.ResolveLogFile(@"D:\home\LogFiles", @"logFiles\myapp.log"));
        }

        [TestMethod]
        public void ResolveLogFile_ExpandsEnvironmentVariables()
        {
            System.Environment.SetEnvironmentVariable("ESHOP_TEST_HOME", @"D:\home");
            Assert.AreEqual(@"D:\home\LogFiles\myapp.log", LogConfiguration.ResolveLogFile(@"%ESHOP_TEST_HOME%\LogFiles", @"logFiles\myapp.log"));
        }
    }
}
