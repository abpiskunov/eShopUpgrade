using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web;

namespace eShopLegacyMVC.Services
{
    public class FileService
    {
        private readonly IBlobStore store;

        public FileService(IBlobStore store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
        }

        public static FileService Create() =>
            Create(new FileServiceConfiguration
            {
                AccountEndpoint = ConfigurationManager.AppSettings["Files:AccountEndpoint"],
                ContainerName = ConfigurationManager.AppSettings["Files:ContainerName"]
            });

        public static FileService Create(FileServiceConfiguration configuration)
        {
            if (configuration == null) throw new ArgumentNullException(nameof(configuration));
            if (string.IsNullOrEmpty(configuration.AccountEndpoint))
                throw new ConfigurationErrorsException("The 'files:AccountEndpoint' app setting is required.");

            return new FileService(new AzureBlobStore(new Uri(configuration.AccountEndpoint), configuration.ContainerName));
        }

        public IEnumerable<string> ListFiles() => store.ListNames();

        public byte[] DownloadFile(string filename) => store.Download(filename);

        public void UploadFile(HttpFileCollectionBase files)
        {
            for (var i = 0; i < files.Count; i++)
            {
                var file = files[i];
                var filename = Path.GetFileName(file.FileName);
                store.Upload(filename, file.InputStream);
            }
        }
    }
}
