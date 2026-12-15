using eShopLegacyMVC.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MSMQ.Messaging;

namespace eShopLegacyMVC.Services
{
    public interface INewItemQueue
    {
        void Send(CatalogItem item);
    }

    public class MsmqNewItemQueue : INewItemQueue
    {
        private readonly string queuePath;

        public MsmqNewItemQueue(IConfiguration configuration)
        {
            queuePath = configuration["NewItemQueuePath"];
        }

        public void Send(CatalogItem item)
        {
            using (var queue = new MessageQueue(queuePath))
            {
                queue.Formatter = new XmlMessageFormatter(new[] { typeof(CatalogItem) });
                queue.Send(item, "New catalog item");
            }
        }
    }

    // Under UseMockData there is no queue: the send is only logged (a recorded behavior change).
    public class NoOpNewItemQueue : INewItemQueue
    {
        private readonly ILogger<NoOpNewItemQueue> logger;

        public NoOpNewItemQueue(ILogger<NoOpNewItemQueue> logger)
        {
            this.logger = logger;
        }

        public void Send(CatalogItem item)
        {
            logger.LogInformation("UseMockData: skipping MSMQ send for catalog item {Name}", item?.Name);
        }
    }
}
