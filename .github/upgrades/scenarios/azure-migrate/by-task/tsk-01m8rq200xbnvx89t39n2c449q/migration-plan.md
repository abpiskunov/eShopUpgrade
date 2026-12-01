# Azure migration plan: eShopUpgrade

Inputs: assessment `assessment_01M8RQ2YHMW67G4EN5N20E4FBC` (completed; target `Any`; 4/4 units; 12 live findings: 2 required, 3 potential, 7 optional; enrichment `no_observations`, no landing proposal published) and direct reads of source at base commit `40c861dd197a519ee777c4fb3de5a995e440128e`. Assessment findings are category evidence; the facts below were verified in source.

Intent: migration (not assessment-only). Behavior must stay unchanged. No explicit Azure target was agreed by a user.

## Deployable and shared units

- `eShopLegacyMVC` - ASP.NET MVC 5 / Web API 2 on .NET Framework 4.7.2 (System.Web, OWIN cookie auth, EF6, Autofac, log4net, Application Insights). The only deployable.
- `eShopLegacy.Common`, `eShopLegacy.Utilities` - libraries. No proposal.
- `eShopLegacyMVC.Test` - MSTest project. No proposal.

## Source-verified migration blockers and targets

| Concern | Source evidence | Azure target |
|---|---|---|
| Hosting | System.Web/Global.asax, `Web.config` 4.7.2, classic ASP.NET pipeline | Azure App Service (Windows), .NET Framework stack; no retarget to .NET 8 (a rewrite, out of scope) |
| Database | `Web.config` connection strings `CatalogDBContext`, `IdentityDBContext` use `(localdb)\MSSQLLocalDB` with `Integrated Security=True`; EF6 `LocalDbConnectionFactory` | Azure SQL Database; EF6 initializer must run against it |
| File share | `Services/FileService.cs`: `Files:BasePath` is a UNC path; `LogonUser` P/Invoke and `WindowsIdentity.Impersonate` | Azure Blob Storage. Impersonation and UNC are unavailable on App Service |
| Messaging | `Controllers/CatalogController.cs` `QueueItemCreatedMessage` uses `System.Messaging.MessageQueue` with `NewItemQueuePath` (MSMQ) | Azure Service Bus queue |
| Secrets/config | `Web.config` appSettings: `files:ServiceAccountPassword`, `weather:ApiKey`, connection strings; hardcoded `http://10.0.0.42/UserLookup.svc` in `Models/IdentityModels.cs` | App Service settings + Key Vault references; managed identity |
| Logging | `log4Net.xml` RollingFileAppender to `logFiles\myapp.log`; Application Insights already referenced | App Service logs plus workspace-based Application Insights |
| Session | `<sessionState mode="InProc"/>`, `AspNetSessionController` demo | Keep InProc on a single instance; scale-out needs an out-of-proc store (follow-up, not a task) |
| Auth | OWIN cookie + ASP.NET Identity (EF); not Windows auth in the request path. Analyzer Identity.0002 likely stems from `WindowsIdentity` use in `FileService` | Resolved by the Blob change; Identity DB moves to Azure SQL |

The analyzer's landing proposal `AppService.Windows` for `eShopLegacyMVC` was rejected as `invalid_evidence` (legacy csproj not recognized as deployable). The recommendation rests on source reads, not a published landing proposal.

## Decision

Target: App Service (Windows) + Azure SQL + Blob Storage + Service Bus + Key Vault + Application Insights. The alternative (modernize to .NET 8 / Linux) changes framework scope and risk materially; it is not selected and would need a user decision under `hosting-target`.

## Task graph (this repository only)

1. Replace MSMQ with Azure Service Bus.
2. Replace UNC/impersonation file access with Azure Blob Storage (after 1; both edit `Web.config`, `eShopLegacyMVC.csproj`, `packages.config`).
3. Externalize configuration and secrets (after 2).
4. Bicep infrastructure (after 3).
5. Build/test/deploy workflow (after 4).
6. Deployment validation, smoke tests and handoff docs (after 5).

## Not covered / limits

- Assessment coverage is partial per project; absent findings are not resolution. The reported 24 vs live 12 findings difference is unexplained.
- Enrichment inspected five MVC config files; `packages.config`, `App.config`, `app.config` files were not inspected for secrets.
- Prior validation could not build locally: .NET Framework 4.6.1 reference assemblies and restored NuGet packages were missing. Tasks need a Windows environment with those.
- Live Azure provisioning and smoke tests need a subscription and credentials not available in the sandbox; task 6 delivers scripts and procedures, and a real deployment needs user-supplied access.
- Other repositories (NuGetGallery) are unaffected.
