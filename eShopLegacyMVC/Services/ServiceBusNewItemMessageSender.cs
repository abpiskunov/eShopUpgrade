using System;
using System.Configuration;
using System.Text;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.Messaging.ServiceBus;

namespace eShopLegacyMVC.Services
{
    public class ServiceBusNewItemMessageSender : INewItemMessageSender, IDisposable
    {
        private readonly string fullyQualifiedNamespace;
        private readonly string queueName;
        private readonly object sync = new object();
        private ServiceBusClient client;
        private ServiceBusSender sender;

        public ServiceBusNewItemMessageSender()
            : this(
                ConfigurationManager.AppSettings["ServiceBus:FullyQualifiedNamespace"],
                ConfigurationManager.AppSettings["ServiceBus:NewItemQueueName"])
        {
        }

        public ServiceBusNewItemMessageSender(string fullyQualifiedNamespace, string queueName)
        {
            this.fullyQualifiedNamespace = fullyQualifiedNamespace;
            this.queueName = queueName;
        }

        public void Send(NewItemMessage message)
        {
            var serviceBusMessage = new ServiceBusMessage(Encoding.UTF8.GetBytes(message.Body))
            {
                Subject = message.Label,
                ContentType = NewItemMessage.ContentType
            };

            var current = GetSender();

            // The MVC request path is synchronous; Task.Run avoids deadlocking on the ASP.NET sync context.
            Task.Run(() => current.SendMessageAsync(serviceBusMessage)).GetAwaiter().GetResult();
        }

        // Created on first use so the app starts (and mock-data mode works) without Service Bus settings.
        private ServiceBusSender GetSender()
        {
            lock (sync)
            {
                if (sender == null)
                {
                    if (string.IsNullOrWhiteSpace(fullyQualifiedNamespace))
                    {
                        throw new ConfigurationErrorsException("App setting 'ServiceBus:FullyQualifiedNamespace' is not configured.");
                    }
                    if (string.IsNullOrWhiteSpace(queueName))
                    {
                        throw new ConfigurationErrorsException("App setting 'ServiceBus:NewItemQueueName' is not configured.");
                    }

                    client = new ServiceBusClient(fullyQualifiedNamespace, new DefaultAzureCredential());
                    sender = client.CreateSender(queueName);
                }

                return sender;
            }
        }

        public void Dispose()
        {
            if (client != null)
            {
                sender.DisposeAsync().AsTask().GetAwaiter().GetResult();
                client.DisposeAsync().AsTask().GetAwaiter().GetResult();
            }
        }
    }
}