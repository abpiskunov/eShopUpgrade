# New catalog item message contract (Azure Service Bus)

Replaces the MSMQ private queue `newitems`. The external consumer must read from Service Bus instead.

| Aspect | Value |
|---|---|
| Transport | Azure Service Bus **queue** (default name `newitems`) |
| Sent when | A catalog item is created (`POST /Catalog/Create`, valid model), once per creation, after the item is saved |
| Label | `Subject` = `New catalog item` (was the MSMQ `Label`) |
| Content type | `application/xml` |
| Body | UTF-8 bytes of the `XmlSerializer` output for `eShopLegacyMVC.Models.CatalogItem` (root element `<CatalogItem>`, no BOM), the same shape the MSMQ `XmlMessageFormatter` produced |

## Configuration (app settings, overridable by App Service settings)

- `ServiceBus:FullyQualifiedNamespace` e.g. `contoso.servicebus.windows.net` (empty in committed config)
- `ServiceBus:NewItemQueueName` default `newitems`

## Authentication

`DefaultAzureCredential` (managed identity on App Service). No connection string or key is committed.
The app identity needs **Azure Service Bus Data Sender** on the queue; the consumer needs **Data Receiver**.
Provisioning (namespace, queue, role assignments) belongs to the IaC slice.

## Notes

- The sender client is created lazily on first send, so the app starts without these settings.
- A send failure surfaces as an exception from `Create`, as an MSMQ failure did before.
- Package changes: Azure.Messaging.ServiceBus 7.18.2 and Azure.Identity 1.13.1 (with transitive packages); System.Memory, Unsafe, DiagnosticSource, Bcl.AsyncInterfaces and Tasks.Extensions were raised and binding redirects updated in both Web.config and the test app.config. Slices 0 and 1 that add Azure.Identity should reuse these versions.
