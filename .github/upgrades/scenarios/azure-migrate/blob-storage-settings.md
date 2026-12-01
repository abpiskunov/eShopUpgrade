# Document storage: Azure Blob Storage settings

`FileService` (document list, download, upload) uses Azure Blob Storage through `IBlobStore` / `AzureBlobStore`.
Authentication is `DefaultAzureCredential` (system-assigned managed identity on App Service). No key, SAS or password is stored.

| App setting | Meaning |
|---|---|
| `files:AccountEndpoint` | Blob service endpoint, e.g. `https://<account>.blob.core.windows.net`. Required; empty by default. |
| `files:ContainerName` | Container holding documents. Default `documents`. Created on first upload if missing. |

Removed: `files:BasePath`, `files:ServiceAccountId`, `files:ServiceAccountDomain`, `files:ServiceAccountPassword`.

For slice 4 (IaC): provision the storage account and container, and grant the app's managed identity
`Storage Blob Data Contributor`. Creating the container on first upload needs account-level data-plane rights; otherwise pre-create it.
Local development: sign in with `az login` / Visual Studio so `DefaultAzureCredential` resolves, and set `files:AccountEndpoint`.

Slice 5 copies existing share documents; blob names equal the previous file names.

Package note: Azure.Storage.Blobs 12.19.1 / Azure.Identity 1.10.4 required updating System.Runtime.CompilerServices.Unsafe (6.0.0),
System.Diagnostics.DiagnosticSource (6.0.1), Microsoft.Bcl.AsyncInterfaces (1.1.1) and System.Threading.Tasks.Extensions (4.5.4), with binding redirects in Web.config and the test app.config.
