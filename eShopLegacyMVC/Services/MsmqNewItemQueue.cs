using eShopLegacyMVC.Models;
using Microsoft.Extensions.Configuration;
using MSMQ.Messaging;

namespace eShopLegacyMVC.Services
{
    public class MsmqNewItemQueue : INewItemQueue
    {
        private readonly string queuePath;

        public MsmqNewItemQueue(IConfiguration configuration)
        {
            queuePath = configuration["NewItemQueuePath"];
        }

        public void SendItemCreated(CatalogItem catalogItem)
        {
            using (var queue = new MessageQueue(queuePath))
            {
                var message = new Message
                {
                    Formatter = new XmlMessageFormatter(new[] { typeof(CatalogItem) }),
                    Body = catalogItem,
                    Label = "New catalog item"
                };

                queue.Send(message);
            }
        }
    }
}
