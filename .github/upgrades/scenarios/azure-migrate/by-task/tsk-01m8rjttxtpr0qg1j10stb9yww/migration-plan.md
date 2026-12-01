# eShopUpgrade Azure migration plan

Evidence: assessment `assessment_01M8RJWGCVWP74VH7YH8TRJNP2` (target Any, 4/4 projects, partial coverage, 12 findings, no landing/secret observations) plus direct source reads at base `40c861dd`.

## Workload
Single deployable: `eShopLegacyMVC` (non-SDK, ASP.NET MVC 5 / Web API, .NET Framework 4.7.2, OWIN cookie auth + ASP.NET Identity, EF6, Autofac, Application Insights). Libraries: `eShopLegacy.Common`, `eShopLegacy.Utilities` (4.6.1); tests: `eShopLegacyMVC.Test`.

## Blockers found in source
- SQL: LocalDB + Integrated Security (`Web.config` connectionStrings, EF `LocalDbConnectionFactory`).
- Files: UNC share `files:BasePath`, `LogonUser`/`WindowsIdentity.Impersonate` in `Services/FileService.cs`; service-account password in appSettings.
- Messaging: MSMQ `NewItemQueuePath` used in `Controllers/CatalogController.cs:81`.
- Session: `sessionState mode="InProc"`.
- Secrets: `weather:ApiKey`, `files:ServiceAccountPassword` empty placeholders in `Web.config`.
- Local content: `Pics`, `Setup` read via `Server.MapPath`/`ApplicationPhysicalPath` (fine on App Service).

## Target (recommended, not user-confirmed)
Azure App Service (Windows) keeping .NET Framework 4.7.2; Azure SQL Database; Blob Storage; Service Bus; Key Vault + managed identity; Application Insights. Porting to modern .NET is out of scope (unrelated rewrite).

## Tasks
1. Externalize config/secrets and move to Azure SQL.
2. Replace UNC/impersonation file store with Blob Storage (after 1).
3. Replace MSMQ with Service Bus (after 1).
4. Bicep + GitHub Actions deploy, smoke test, handoff docs (after 1-3).
