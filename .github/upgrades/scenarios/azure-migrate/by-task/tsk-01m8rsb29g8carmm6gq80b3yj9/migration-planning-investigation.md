# Azure migration planning investigation: eShopUpgrade

Task `tsk_01M8RSB29G8CARMM6GQ80B3YJ9`, base commit `40c861dd197a519ee777c4fb3de5a995e440128e`.

## Inputs

- Azure migration assessment `assessment_01M8RSD5KN5QM2G1Y632E94HNY` (task `tsk_01M8RSB29G8CARMM6GQ80B3YJ8`): completed, target `Any`, 4/4 projects published (partial coverage per project), AppCAT publication `appcat-81B827135E37C2E1-1c49fc9c31a640f0b1c3bcb3d414384f`, enrichment `no_observations` (5 config files inspected). The landing proposal for eShopLegacyMVC was refused by the publisher (`OutputType` Library), so no landing is published.
- Hosting decision (ask_user key `hosting-target`, answered 2026-12-01): **Azure App Service (Windows), keep .NET Framework 4.7.2, replace MSMQ / file share / LocalDB with Azure equivalents.**

## Deployable units

| Project | Kind | Framework | Notes |
|---|---|---|---|
| eShopLegacyMVC | ASP.NET MVC 5 + Web API 2 web app (IIS) | net472 | Only deployable unit |
| eShopLegacy.Common | Library | net461 | Models, BinaryFormatter helper |
| eShopLegacy.Utilities | Library | net461 | Helper |
| eShopLegacyMVC.Test | MSTest | net472 | 31 tests, all pass at base |

No CI/CD, IaC or `.github` assets existed at base.

## Live findings (12) mapped to source

| Rule | Severity | Source evidence | Planned slice |
|---|---|---|---|
| Identity.0002 Windows authentication | required | `Services/FileService.cs` `WindowsIdentity.Impersonate` (lines 39-67) | File storage |
| Local.0009 Native API calls | optional | `Services/FileService.cs:19-20` `LogonUser` P/Invoke | File storage |
| Local.0004 Logging to local paths | required | `log4Net.xml` RollingFileAppender `logFiles\myapp.log`; `Properties/AssemblyInfo.cs:37` | Runtime readiness |
| Scale.0002 In-proc session | potential | `Web.config` `sessionState mode="InProc"`; `Global.asax.cs:43-44`; `AspNetSessionController.cs:11,20` | Runtime readiness |
| Local.0006 Hardcoded URLs | potential | `Models/IdentityModels.cs:28` `http://10.0.0.42/UserLookup.svc`; `Services/WeatherService.cs:12` | Runtime readiness |
| Connection.0001 / Security.0002 / Security.0003 | potential/optional | `Web.config` connection strings (LocalDB, Integrated Security), `files:ServiceAccountPassword`, `weather:ApiKey` | Each slice externalizes its own settings; IaC wires Key Vault |
| Database.0003 System.Data.SqlClient | optional | `Web.config` providers, EF6 | Azure SQL (only if passwordless auth requires it) |
| Runtime.0002 (Common, Utilities) | optional | net461 | Out of scope (user kept .NET Framework) |
| Scale.0001 Static content | optional | `Pics/*.png`, `PicController` | Out of scope (works on App Service) |

Source-verified, not reported by the analyzer:

- **MSMQ**: `Controllers/CatalogController.cs:3,81-92` sends an XML-formatted `CatalogItem` to `NewItemQueuePath` (`FormatName:DIRECT=OS:servername\private$\newitems`); `eShopLegacyMVC.csproj:169` references `System.Messaging`. App Service cannot host or reach MSMQ. No consumer exists in this repository.
- **LocalDB**: `Web.config` `CatalogDBContext` and `IdentityDBContext` use `(localdb)\MSSQLLocalDB` with Integrated Security; EF6 `LocalDbConnectionFactory`. `CatalogDBInitializer` creates and seeds the catalog schema.
- **UNC share**: `files:BasePath = \\bvtsrv2\Team\MikeRou\eShopFiles`. Setting names in code (`Files:ServiceAccountUsername`) differ from `Web.config` (`files:ServiceAccountId`), so the service account is currently never used.

## Proposed delivery slices (for the planning phase)

0. **Azure SQL Database for catalog and identity data** - connection configuration for Azure SQL with passwordless (managed identity) auth, remove LocalDB defaults, keep `CatalogDBInitializer` seeding. Tests stay green.
1. **Azure Blob Storage for documents** - replace UNC + `LogonUser`/impersonation in `FileService` with Blob Storage (managed identity), keep list/download/upload behavior, update `FileServiceTest`. Resolves Identity.0002, Local.0009.
2. **Azure Service Bus for new-item messages** - replace `System.Messaging` in `CatalogController` with a Service Bus queue sender, preserving body/label semantics; add tests behind an abstraction.
3. **App Service runtime readiness** (depends on 0) - log4net to Application Insights / App Service logs (Local.0004), out-of-proc session via the async SQL session-state provider (Scale.0002), configurable UserLookup endpoint (Local.0006).
4. **Infrastructure as code and CI/CD** (depends on 0-3) - Bicep for App Service plan (Windows) + Web App, Azure SQL, Storage, Service Bus, Key Vault, Application Insights, managed identity and RBAC; GitHub Actions build/test/deploy.
5. **Provision, deploy, smoke test and hand off** (depends on 4) - requires an Azure subscription decision; smoke tests catalog CRUD, login, documents, queue send; architecture/runbook doc.

## Validation commands (repository root, Windows)

```
nuget restore eShopLegacyMVC.sln -NonInteractive
"C:\Program Files\Microsoft Visual Studio\18\Main\MSBuild\Current\Bin\MSBuild.exe" eShopLegacyMVC.sln /t:Rebuild /p:Configuration=Debug /p:TargetFrameworkFallbackSearchPaths=Q:\.da\caches\nuget\microsoft.netframework.referenceassemblies.net461\1.0.3\build
"C:\Program Files\Microsoft Visual Studio\18\Main\Common7\IDE\Extensions\TestPlatform\vstest.console.exe" eShopLegacyMVC.Test\bin\Debug\eShopLegacyMVC.Test.dll /TestAdapterPath:packages
```

Base result: build succeeded, 31/31 tests passed.

## Open questions

- Who consumes the `newitems` MSMQ queue? The consumer is outside this repository; it must be pointed at the Service Bus queue at cutover.
- Is `10.0.0.42/UserLookup.svc` reachable from Azure (VNet integration / Hybrid Connection) or should it be stubbed/configured off? Affects slices 3 and 4.
- Which existing documents on `\\bvtsrv2\...\eShopFiles` must be copied to Blob Storage at cutover? Affects slice 5.
- Azure subscription, region and resource naming for provisioning (slice 5).
