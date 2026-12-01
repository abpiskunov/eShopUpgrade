using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using eShopLegacyMVC.Services;

namespace eShopLegacyMVC.Test.Services
{
    [TestClass]
    public class FileServiceTest
    {
        private class InMemoryBlobStore : IBlobStore
        {
            public readonly Dictionary<string, byte[]> Blobs = new Dictionary<string, byte[]>();

            public IEnumerable<string> ListNames() => Blobs.Keys.ToList();

            public byte[] Download(string name)
            {
                if (!Blobs.TryGetValue(name, out var content))
                {
                    throw new FileNotFoundException("Not found", name);
                }

                return content;
            }

            public void Upload(string name, Stream content)
            {
                using (var ms = new MemoryStream())
                {
                    content.CopyTo(ms);
                    Blobs[name] = ms.ToArray();
                }
            }
        }

        private InMemoryBlobStore _store;
        private FileService _service;

        [TestInitialize]
        public void Setup()
        {
            _store = new InMemoryBlobStore();
            _store.Blobs["test1.txt"] = Encoding.UTF8.GetBytes("Test content");
            _store.Blobs["test2.txt"] = Encoding.UTF8.GetBytes("Test content");
            _service = new FileService(_store);
        }

        private static HttpFileCollectionBase CreateFiles(string fileName, byte[] content)
        {
            var file = new Mock<HttpPostedFileBase>();
            file.Setup(f => f.FileName).Returns(fileName);
            file.Setup(f => f.InputStream).Returns(new MemoryStream(content));
            var files = new Mock<HttpFileCollectionBase>();
            files.Setup(f => f.Count).Returns(1);
            files.Setup(f => f[It.IsAny<int>()]).Returns(file.Object);
            return files.Object;
        }

        [TestMethod]
        public void Constructor_NullStore_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new FileService((IBlobStore)null));
        }

        [TestMethod]
        public void Create_MissingAccountEndpoint_Throws()
        {
            Assert.ThrowsException<System.Configuration.ConfigurationErrorsException>(
                () => FileService.Create(new FileServiceConfiguration { ContainerName = "documents" }));
        }

        [TestMethod]
        public void ListFiles_ReturnsAllBlobNames()
        {
            var files = _service.ListFiles().ToList();

            CollectionAssert.AreEquivalent(new[] { "test1.txt", "test2.txt" }, files);
        }

        [TestMethod]
        public void DownloadFile_WithExistingFile_ReturnsFileContent()
        {
            _store.Blobs["download_test.txt"] = Encoding.UTF8.GetBytes("This is test content");

            var result = _service.DownloadFile("download_test.txt");

            Assert.AreEqual("This is test content", Encoding.UTF8.GetString(result));
        }

        [TestMethod]
        public void DownloadFile_WithNonExistingFile_ThrowsFileNotFoundException()
        {
            Assert.ThrowsException<FileNotFoundException>(() => _service.DownloadFile("non_existing_file.txt"));
        }

        [TestMethod]
        public void UploadFile_StoresContentUnderFileNameOnly()
        {
            var content = new byte[] { 0x01, 0x02, 0x03 };

            _service.UploadFile(CreateFiles(@"C:\temp\upload.bin", content));

            CollectionAssert.AreEqual(content, _store.Blobs["upload.bin"]);
        }
    }
}
