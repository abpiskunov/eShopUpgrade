using System;
using System.Configuration;
using Azure.Identity;
using Azure.Messaging.ServiceBus;
using eShopLegacyMVC.Models;
using Newtonsoft.Json;

namespace eShopLegacyMVC.Services
{
    // Publishes new-catalog-item messages to an Azure Service Bus queue.
    // Authenticates with DefaultAzureCredential against the namespace in appSettings; no secrets are stored.
    public class ServiceBusCatalogItemMessageSender : ICatalogItemMessageSender, IDisposable
    {
        public const string NamespaceSettingName = "ServiceBus:FullyQualifiedNamespace";
        public const string QueueSettingName = "ServiceBus:NewItemQueueName";
        public const string MessageSubject = "New catalog item";

        private readonly Lazy<ServiceBusClient> client;
        private readonly Lazy<ServiceBusSender> sender;

        public ServiceBusCatalogItemMessageSender()
            : this(ConfigurationManager.AppSettings[NamespaceSettingName], ConfigurationManager.AppSettings[QueueSettingName])
        {
        }

        public ServiceBusCatalogItemMessageSender(string fullyQualifiedNamespace, string queueName)
        {
            client = new Lazy<ServiceBusClient>(() =>
            {
                if (string.IsNullOrWhiteSpace(fullyQualifiedNamespace))
                {
                    throw new InvalidOperationException($"App setting '{NamespaceSettingName}' is not configured.");
                }
                return new ServiceBusClient(fullyQualifiedNamespace, new DefaultAzureCredential());
            });
            sender = new Lazy<ServiceBusSender>(() =>
            {
                if (string.IsNullOrWhiteSpace(queueName))
                {
                    throw new InvalidOperationException($"App setting '{QueueSettingName}' is not configured.");
                }
                return client.Value.CreateSender(queueName);
            });
        }

        public void SendItemCreated(CatalogItem catalogItem)
        {
            if (catalogItem == null)
            {
                throw new ArgumentNullException(nameof(catalogItem));
            }

            var body = JsonConvert.SerializeObject(catalogItem, new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });
            var message = new ServiceBusMessage(body)
            {
                Subject = MessageSubject,
                ContentType = "application/json"
            };

            sender.Value.SendMessageAsync(message).GetAwaiter().GetResult();
        }

        public void Dispose()
        {
            if (sender.IsValueCreated)
            {
                sender.Value.DisposeAsync().AsTask().GetAwaiter().GetResult();
            }
            if (client.IsValueCreated)
            {
                client.Value.DisposeAsync().AsTask().GetAwaiter().GetResult();
            }
        }
    }
}
