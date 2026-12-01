# MSMQ to Azure Service Bus (CatalogController)

- `CatalogController` now takes `IQueueMessageSender`; `Create(POST)` serializes the `CatalogItem` with `XmlSerializer` and sends it with Subject `New catalog item`, ContentType `application/xml`.
- Production sender: `ServiceBusQueueMessageSender` (singleton, `DefaultAzureCredential`, so managed identity on App Service). No connection string or SAS key.
- Settings (Web.config defaults; override with App Service app settings): `ServiceBus:FullyQualifiedNamespace` (empty by default), `ServiceBus:QueueName` (`newitems`). `NewItemQueuePath` is removed.
- Local decision: when the namespace is empty the send is skipped with a log4net warning; Create does not throw.
- Packages: Azure.Messaging.ServiceBus 7.17.5, Azure.Identity 1.13.2 (and transitive Azure.Core 1.44.1, System.ClientModel 1.1.0, Microsoft.Identity.Client 4.67.2, Microsoft.Azure.Amqp 2.6.5, etc.). Existing System.Memory, System.Runtime.CompilerServices.Unsafe, System.Threading.Tasks.Extensions, Microsoft.Bcl.AsyncInterfaces and System.Diagnostics.DiagnosticSource were raised to the versions these require, with binding redirects in Web.config and the test App.config.
- Needed from step 2: Service Bus namespace, queue `newitems`, and "Azure Service Bus Data Sender" for the web app identity. Step 3 owns the consumer cutover.
- Not verified: a live send (no namespace available here).
