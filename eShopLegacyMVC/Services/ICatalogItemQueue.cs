using System.Collections.Concurrent;
using System.Reflection;
using eShopLegacyMVC.Models;
using log4net;
using Microsoft.Extensions.Configuration;

namespace eShopLegacyMVC.Services
{
    /// <summary>
    /// Publishes a message when a catalog item is created. Replaces the MSMQ call;
    /// swap the implementation (Azure Service Bus, RabbitMQ) in DI to send it to a real broker.
    /// </summary>
    public interface ICatalogItemQueue
    {
        void SendItemCreated(CatalogItem catalogItem);
    }

    public class InMemoryCatalogItemQueue : ICatalogItemQueue
    {
        private static readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly ConcurrentQueue<CatalogItem> messages = new ConcurrentQueue<CatalogItem>();
        private readonly string queuePath;

        public InMemoryCatalogItemQueue(IConfiguration configuration)
        {
            queuePath = configuration["NewItemQueuePath"];
        }

        public void SendItemCreated(CatalogItem catalogItem)
        {
            messages.Enqueue(catalogItem);
            _log.Info($"Queued new catalog item {catalogItem.Id} ({queuePath})");
        }
    }
}
