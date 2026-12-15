using eShopLegacyMVC.Models;
using System;
using Experimental.System.Messaging;

namespace eShopLegacyMVC.Services
{
    public class MsmqNewItemPublisher : INewItemPublisher
    {
        private readonly string queuePath;

        public MsmqNewItemPublisher(string queuePath)
        {
            this.queuePath = queuePath;
        }

        public void Publish(CatalogItem catalogItem)
        {
            if (string.IsNullOrEmpty(queuePath))
            {
                throw new InvalidOperationException("The NewItemQueuePath setting is not configured.");
            }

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
