namespace eShopLegacyMVC.Services
{
    public class FileServiceConfiguration
    {
        // Blob service endpoint, e.g. https://<account>.blob.core.windows.net
        public string AccountEndpoint { get; set; }
        public string ContainerName { get; set; }
    }
}
