using System;
using System.Configuration;
using Azure.Identity;
using Azure.Messaging.ServiceBus;
using log4net;

namespace eShopLegacyMVC.Services
{
    // Sends to Azure Service Bus with a token credential (managed identity on App Service); no connection string or key is used.
    // When ServiceBus:FullyQualifiedNamespace is empty (local development) the send is skipped with a warning.
    public class ServiceBusQueueMessageSender : IQueueMessageSender, IDisposable
    {
        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Lazy<ServiceBusClient> client;
        private readonly Lazy<ServiceBusSender> sender;
        private readonly string fullyQualifiedNamespace;
        private readonly string queueName;

        public ServiceBusQueueMessageSender()
            : this(ConfigurationManager.AppSettings["ServiceBus:FullyQualifiedNamespace"],
                   ConfigurationManager.AppSettings["ServiceBus:QueueName"])
        {
        }

        public ServiceBusQueueMessageSender(string fullyQualifiedNamespace, string queueName)
            : this(fullyQualifiedNamespace, queueName, ns => new ServiceBusClient(ns, new DefaultAzureCredential()))
        {
        }

        // The client factory lets tests observe the queue the send path targets without a live namespace.
        public ServiceBusQueueMessageSender(string fullyQualifiedNamespace, string queueName, Func<string, ServiceBusClient> clientFactory)
        {
            if (clientFactory == null) throw new ArgumentNullException(nameof(clientFactory));
            this.fullyQualifiedNamespace = fullyQualifiedNamespace;
            this.queueName = ResolveQueueName(queueName);
            client = new Lazy<ServiceBusClient>(() => clientFactory(this.fullyQualifiedNamespace));
            sender = new Lazy<ServiceBusSender>(() => client.Value.CreateSender(this.queueName));
        }

        public string QueueName => queueName;

        public static string ResolveQueueName(string configured)
        {
            return string.IsNullOrWhiteSpace(configured) ? "newitems" : configured.Trim();
        }

        public void Send(string subject, string contentType, string body)
        {
            if (string.IsNullOrWhiteSpace(fullyQualifiedNamespace))
            {
                _log.Warn("ServiceBus:FullyQualifiedNamespace is not configured; skipping the 'New catalog item' message.");
                return;
            }

            var message = new ServiceBusMessage(body)
            {
                Subject = subject,
                ContentType = contentType
            };
            sender.Value.SendMessageAsync(message).GetAwaiter().GetResult();
        }

        public void Dispose()
        {
            if (sender.IsValueCreated) sender.Value.DisposeAsync().AsTask().GetAwaiter().GetResult();
            if (client.IsValueCreated) client.Value.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }
    }
}
