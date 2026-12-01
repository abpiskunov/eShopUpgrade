using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Azure;
using Azure.Core;
using Azure.Identity;
using Azure.Storage.Blobs;

namespace eShopLegacyMVC.Services
{
    public class AzureBlobStore : IBlobStore
    {
        private readonly BlobContainerClient container;

        // Uses DefaultAzureCredential (managed identity on App Service) unless a credential is supplied.
        public AzureBlobStore(Uri accountEndpoint, string containerName, TokenCredential credential = null)
        {
            if (accountEndpoint == null) throw new ArgumentNullException(nameof(accountEndpoint));
            if (string.IsNullOrEmpty(containerName)) throw new ArgumentNullException(nameof(containerName));

            var service = new BlobServiceClient(accountEndpoint, credential ?? new DefaultAzureCredential());
            container = service.GetBlobContainerClient(containerName);
        }

        public IEnumerable<string> ListNames() =>
            container.GetBlobs().Select(b => b.Name).ToList();

        public byte[] Download(string name)
        {
            try
            {
                return container.GetBlobClient(name).DownloadContent().Value.Content.ToArray();
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                throw new FileNotFoundException($"Document '{name}' was not found.", name, ex);
            }
        }

        public void Upload(string name, Stream content)
        {
            container.CreateIfNotExists();
            container.GetBlobClient(name).Upload(content, overwrite: true);
        }
    }
}
