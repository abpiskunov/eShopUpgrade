# Azure migration plan: eShopUpgrade

## Inputs

- Azure migration assessment: `assessment_01M8RWCX8GACNWERVRKKBV2G4K` (completed, target `Any`, publication `appcat-5728FADAA4A339D3-6b89ee6957de4fa1b9a3b0c7ca5167a0`, graph rev 4697, source `40c861dd197a519ee777c4fb3de5a995e440128e`). Task `tsk_01M8RWAT6RCWA5K3J44HR39BKC` validated it (validation v3 passed). Its summary is in `.github/upgrades/scenarios/azure-migrate/assessment-summary.md` at commit `4aaf7452`.
- Hosting decision (`ask_user` key `hosting-target`, answered 2026-12-01): **App Service Windows**. The app keeps .NET Framework. LocalDB moves to Azure SQL, the UNC share and impersonation move to Blob Storage or Azure Files, and MSMQ moves to Service Bus.
- Scope: `eShopLegacyMVC.sln` (eShopLegacyMVC, eShopLegacy.Common, eShopLegacy.Utilities and eShopLegacyMVC.Test). Application behavior is preserved, and there is no ASP.NET Core rewrite.

## Assessment findings and disposition

| Finding (rule) | Location | Disposition |
|---|---|---|
| Runtime.0002 | Common and Utilities target v4.6.1 | Slice 0 retargets them to v4.7.2 to match the web app. The build agent has no 4.6.1 reference assemblies. |
| Connection.0001, Identity.0002 (required), Security.0002, Database.0003 | `Web.config:12-13`: LocalDB with `Integrated Security=True` | Slice 1 moves the data to Azure SQL with managed identity, using Microsoft.Data.SqlClient and the EF 6.5 provider. Local development keeps LocalDB. |
| Local.0009 (native `LogonUser` plus `WindowsIdentity.Impersonate`) | `Services/FileService.cs:19-20,42,54,67,87` | Slice 2 adds a Blob Storage provider that uses managed identity. The local file-system provider stays for development and tests. |
| MSMQ (`System.Messaging`) | `Controllers/CatalogController.cs:81`, `NewItemQueuePath` | Slice 3 moves to a Service Bus queue and keeps the XML `CatalogItem` body and label. |
| Local.0004 (required) | `log4Net.xml:6-7`: rolling file `logFiles\myapp.log` | Slice 4 makes the log path configurable (App Service `%HOME%\LogFiles`) and sends log4net output to Application Insights. |
| Local.0006 | `Models/IdentityModels.cs:28`: `http://10.0.0.42/UserLookup.svc` | Slice 4 makes the URL configurable. In slice 5, network reach is an optional VNet integration parameter. |
| Security.0003 | `weather:ApiKey` and `files:ServiceAccount*` app settings | Across slices 2, 4 and 5, no secrets stay in the repository. Values come from App Service settings and Key Vault references. |
| Scale.0002 (InProc session) | `Web.config sessionState`, `Global.asax.cs:43-44`, `AspNetSessionController` | No code change. Slice 5 keeps ARR affinity on and a single instance by default. Scale-out with Redis is a follow-up. |
| Scale.0001 (static content) | Content and Scripts folders | Optional and not migrated (no CDN). |

## Delivery slices (dependency order)

0. Retarget the libraries to 4.7.2 (Runtime.0002; build prerequisite).
1. Prepare the databases for Azure SQL (depends on 0).
2. Move file storage to Blob Storage (depends on 1; this ordering serializes the shared `packages.config`, csproj and `Web.config` edits).
3. Replace MSMQ with Service Bus (depends on 2).
4. Externalize the logging, UserLookup and secrets configuration (depends on 3).
5. Add the IaC (Bicep) and the GitHub Actions build and deploy pipeline (depends on 0 through 4).
6. Provision, deploy, smoke-test and hand off (depends on 5). Creating live Azure resources needs explicit user approval of the subscription, region and resource group.

Slices 1 to 4 run one after another. They all edit `eShopLegacyMVC.csproj`, `packages.config` and `Web.config`, and they share the Azure.Core and Azure.Identity binding redirects, so parallel edits would conflict when merged.

## Build and test commands (repository root)

The build machine lacks the .NET 4.6.1 reference assemblies and the Visual Studio WebApplication targets. These commands get the Web targets from NuGet and force `TargetFrameworkVersion=v4.7.2`. They work on both the base and the migrated heads. The baseline passes 31 of 31 tests.

```
powershell -NoProfile -Command "nuget restore eShopLegacyMVC.sln -NonInteractive -Verbosity quiet; nuget install MSBuild.Microsoft.VisualStudio.Web.targets -Version 14.0.0.3 -OutputDirectory $env:TEMP\eshop-tools -ExcludeVersion -NonInteractive -Verbosity quiet; & 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe' eShopLegacyMVC.sln /p:Configuration=Debug /p:TargetFrameworkVersion=v4.7.2 /p:VSToolsPath=$env:TEMP\eshop-tools\MSBuild.Microsoft.VisualStudio.Web.targets\tools\VSToolsPath /m /nologo /v:m; exit $LASTEXITCODE"
powershell -NoProfile -Command "& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe' eShopLegacyMVC.Test\bin\Debug\eShopLegacyMVC.Test.dll /Logger:trx /ResultsDirectory:{results}; exit $LASTEXITCODE"
```

## Open items carried to slices

- **MSMQ consumer:** the consumer of `newitems` is not in this repository. Slice 3 keeps the message format compatible, but moving the consumer is out of scope.
- **UserLookup service:** `10.0.0.42` is a private on-premises service. Reaching it from Azure needs hybrid connectivity (VPN, ExpressRoute or a Hybrid Connection), and that connectivity is not decided. The ZipCode smoke test may stay blocked.
- **Existing data:** `CatalogDBInitializer` (`CreateDatabaseIfNotExists`) seeds the catalog. The source of production Identity user data is unknown, so slice 6 must confirm with the user whether any data needs to move.
- **Azure CLI subscription:** the CLI on the build machine is logged into a shared subscription. Slice 6 must ask the user with `ask_user` before it provisions anything.
- **NuGetGallery:** this repository has its own tasks, and no cross-repository dependency was found.
