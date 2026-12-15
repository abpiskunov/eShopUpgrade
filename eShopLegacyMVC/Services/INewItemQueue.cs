using eShopLegacyMVC.Models;
using log4net;
using Microsoft.Extensions.Configuration;

namespace eShopLegacyMVC.Services
{
    public interface INewItemQueue
    {
        void SendItemCreated(CatalogItem catalogItem);
    }

    // MSMQ is not available on modern .NET; this keeps the integration point and only logs.
    public class LoggingNewItemQueue : INewItemQueue
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(LoggingNewItemQueue));

        private readonly string queuePath;

        public LoggingNewItemQueue(IConfiguration configuration)
        {
            queuePath = configuration["NewItemQueuePath"];
        }

        public void SendItemCreated(CatalogItem catalogItem)
        {
            _log.Info($"New catalog item '{catalogItem.Name}' (Id={catalogItem.Id}) would be queued to '{queuePath}'");
        }
    }
}
