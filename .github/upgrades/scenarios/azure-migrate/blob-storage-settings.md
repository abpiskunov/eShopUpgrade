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

Package note: Azure.Storage.Blobs 12.19.1 / Azure.Identity 1.12.1 (Azure.Core 1.44.1, Microsoft.Identity.Client 4.66.2, patched for CVE-2024-29992 and CVE-2024-35255) pull newer System.* and Microsoft.Extensions.* packages (System.Text.Json 11.0.0, System.Memory 4.6.3, etc.), with binding redirects in Web.config and the test app.config. System.ValueTuple comes from the framework, so it has no redirect.
