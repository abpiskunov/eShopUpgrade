using System;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using eShopLegacyMVC.Services;

namespace eShopLegacyMVC.Test.Services
{
    [TestClass]
    public class FileServiceTest
    {
        private FileServiceConfiguration _configuration;
        private FileService _service;
        private string _testBasePath;
        private readonly string[] _testFiles = { "test1.txt", "test2.txt", "test3.txt" };

        [TestInitialize]
        public void Setup()
        {
            _testBasePath = Path.Combine(Path.GetTempPath(), "eShopTest_" + Guid.NewGuid().ToString());
            Directory.CreateDirectory(_testBasePath);

            foreach (var file in _testFiles)
            {
                File.WriteAllText(Path.Combine(_testBasePath, file), "Test content");
            }

            // Empty credentials: current user context, no impersonation
            _configuration = new FileServiceConfiguration
            {
                BasePath = _testBasePath,
                ServiceAccountUsername = string.Empty,
                ServiceAccountDomain = string.Empty,
                ServiceAccountPassword = string.Empty
            };

            _service = new FileService(_configuration);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_testBasePath))
            {
                Directory.Delete(_testBasePath, true);
            }
        }

        [TestMethod]
        public void Constructor_NullConfiguration_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new FileService(null));
        }

        [TestMethod]
        public void ListFiles_ReturnsAllFilesInBasePath()
        {
            var files = _service.ListFiles();

            Assert.IsNotNull(files);
            Assert.AreEqual(_testFiles.Length, files.Count());
            foreach (var expectedFile in _testFiles)
            {
                Assert.IsTrue(files.Contains(expectedFile), $"Expected file {expectedFile} was not found");
            }
        }

        [TestMethod]
        public void DownloadFile_WithExistingFile_ReturnsFileContent()
        {
            string testContent = "This is test content";
            string testFile = "download_test.txt";
            File.WriteAllText(Path.Combine(_testBasePath, testFile), testContent);

            byte[] result = _service.DownloadFile(testFile);

            Assert.AreEqual(testContent, Encoding.UTF8.GetString(result));
        }

        [TestMethod]
        public void DownloadFile_WithNonExistingFile_ThrowsFileNotFoundException()
        {
            Assert.ThrowsException<FileNotFoundException>(() => _service.DownloadFile("non_existing_file.txt"));
        }

        [TestMethod]
        public void UploadFile_WithFormFileCollection_WritesFileToBasePath()
        {
            var content = new byte[] { 0x01, 0x02, 0x03 };
            var formFile = new FormFile(new MemoryStream(content), 0, content.Length, "file", "test.txt");
            var files = new FormFileCollection { formFile };

            _service.UploadFile(files);

            CollectionAssert.AreEqual(content, File.ReadAllBytes(Path.Combine(_testBasePath, "test.txt")));
        }
    }
}
