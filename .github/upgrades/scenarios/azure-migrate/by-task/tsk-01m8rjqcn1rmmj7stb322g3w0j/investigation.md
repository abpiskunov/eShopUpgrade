# eShopUpgrade Azure migration: investigation

Intent: migration (not assessment-only). No explicit Azure target agreed; assessment uses target `Any`.

Structure (solution `eShopLegacyMVC.sln`, 4 projects, .NET Framework 4.7.2, classic csproj):
- eShopLegacyMVC: the only deployable app (ASP.NET MVC/WebApi, OWIN, ASP.NET Identity, EF6, Autofac, log4net, System.Web)
- eShopLegacy.Common, eShopLegacy.Utilities: libraries
- eShopLegacyMVC.Test: tests

Observed in eShopLegacyMVC/Web.config (structural read only):
- SQL connection strings to (localdb)\MSSQLLocalDB with Integrated Security (catalog and identity DBs)
- `files:BasePath` is a UNC share (\\bvtsrv2\...) plus service-account credential settings (empty)
- `weather:ApiKey` setting
- No Dockerfile, pipeline or IaC in the repo

Sizing: 4 projects in one build context is an affordable single assessment task; no stage is needed.
Plan: assessment task, then a migration planning stage that depends on it.
Likely landing (to be confirmed by the assessment's enrichment): App Service Windows (System.Web/.NET Framework), Azure SQL, Azure Files/Blob for the UNC share, Key Vault, Application Insights.
