# eShopUpgrade .NET 10 (LTS) assessment

Target: net10.0 (user-approved, ask_user key `target-framework`). Scanned commit `40c861dd197a519ee777c4fb3de5a995e440128e`.
Assessment record: `assessment_01M8RWGZ5TMFWSM1MH42NVFZMH` (scan task `tsk_01M8RWFZ3JV8V36BTSS4SCB7SD`, import `gai_01M8RWJD6SG891S00XE03Y1GV5`). `assessment_by_unit` shows 4/4 units assessed and complete. Nothing excluded or reused.

## Per-project findings

| Project | TFM | Kind | LOC | Findings (required/potential/optional) | Effort |
|---|---|---|---|---|---|
| eShopLegacy.Common | net461 | classic class lib, packages.config (EntityFramework 6.0.0) | 190 | 6 (3/3/0) | 7 |
| eShopLegacy.Utilities | net461 | classic class lib, references Common; WebHelper.cs uses System.Web | 45 | 4 (2/2/0) | 9 |
| eShopLegacyMVC | net472 | classic WAP (ASP.NET MVC 5, Web API 5.2.7) | 2,853 | 10 (7/2/1) | 65 |
| eShopLegacyMVC.Test | net472 | MSTest 2.2.10 + Moq, packages.config | 765 | 7 (4/3/0) | 11 |

Project references: Utilities -> Common; MVC -> Common, Utilities; Test -> Common and MVC (eShopLegacyMVC.Test.csproj:113, :117).

Coverage note: all 4 units are complete in `assessment_by_unit`. The analyzer additionally warns of incomplete inventory/findings for every project; that means absence of a finding is not proof of resolution, not that a unit is unscanned.

Rules hit (all 4 projects: Project.0001 convert to SDK-style, Project.0002 retarget):

- NuGet.0001 incompatible packages (20, MVC), NuGet.0003 functionality now in framework (18), NuGet.0002 upgrades recommended (11), NuGet.0004 vulnerabilities (5, MVC).
- Feature.0001 System.Web.Optimization bundling (6), Feature.1000 Global.asax.cs initialization (1).
- Api.0001 binary-incompatible (1), Api.0002 source-incompatible (8).
- Binding.0003/0004/0006/0007 binding redirects (not obsolete merely by SDK-style conversion while still on .NET Framework; they go away only on net10.0, or via auto-generated redirects).

## Facts for planning

- Web.config appSettings: `UseMockData`, `UseCustomizationData`, `files:BasePath` (UNC `\\bvtsrv2\Team\MikeRou\eShopFiles`), `files:ServiceAccountId/Domain/Password`, `weather:ApiKey`, `NewItemQueuePath` (MSMQ `FormatName:DIRECT=OS:servername\private$\newitems`), webpages/ClientValidation keys. Connection strings `CatalogDBContext` and `IdentityDBContext` (LocalDB, `System.Data.SqlClient`). Web.config has binding redirects and transforms.
- `System.Messaging` is referenced by MVC and Test csproj and used in `Controllers/CatalogController.cs` (`MessageQueue`). Not available on .NET 10.
- `Services/FileService.cs` uses `WindowsIdentity.Impersonate` against the UNC share (Windows-only; `WindowsIdentity.RunImpersonated` exists on .NET).
- System.Web / OWIN / DbContext usage in about 30 .cs files: Global.asax.cs, Startup.cs, App_Start (Bundle, Filter, Identity, Route, Startup.Auth, WebApiConfig), Controllers (MVC, Api, WebApi), Models (CatalogDBContext, IdentityModels, initializers), Modules/ApplicationModule (Autofac), Services, tests.
- Test project references MVC types (controllers, FileService, CatalogDBContext) and Microsoft.AspNet.Mvc.
- No global.json, CI, Dockerfile or Directory.Build files. Nothing pins an older SDK.
- Installed SDKs include 10.0.x.

## Blockers

1. ASP.NET MVC 5 / Web API 2 / System.Web / System.Web.Optimization / Global.asax cannot run on net10.0; requires an ASP.NET Core port of eShopLegacyMVC.
2. OWIN cookie auth + ASP.NET Identity 2 (EF6) needs ASP.NET Core Identity or equivalent.
3. Autofac.Mvc5 / Autofac.WebApi2 have no net10.0 build; need Autofac.Extensions.DependencyInjection or the built-in container.
4. System.Messaging (MSMQ) unavailable; needs a replacement or removal.
5. Application Insights 2.9 / Microsoft.AspNet.TelemetryCorrelation need the ASP.NET Core SDK; log4net needs a current version (works on net10.0).
6. EntityFramework 6.0.0 (Common) / 6.2 (MVC) are not supported on .NET 10; EF 6.5+ supports modern .NET, EF Core is the alternative.
7. All 4 projects are legacy-format csproj. Common, MVC and Test use packages.config; Utilities has none (direct references only). Convert to SDK-style first.

## Baseline (pre-change)

Not produced. Restore succeeded (`nuget restore eShopLegacyMVC.sln`, 62 packages), but `MSBuild eShopLegacyMVC.sln` from VS 2022 BuildTools failed (a retry with the VS 18 MSBuild, which does have Microsoft.WebApplication.targets, still gave MSB3644, so the targeting pack is the real blocker):

- MSB3644: reference assemblies for .NETFramework v4.6.1 not found (Common, Utilities).
- MSB4226: `Microsoft.WebApplication.targets` not found (eShopLegacyMVC; web application build tools missing).

Tests were not run. Pass/fail/skip counts are unknown. To produce them, install the .NET Framework 4.6.1 targeting pack and the VS "Web development build tools" workload on a Windows host. DB tests also need LocalDB.

## Decisions for the interview (recommendation first)

1. ASP.NET MVC 5 -> ASP.NET Core strategy: in-place rewrite of eShopLegacyMVC as an ASP.NET Core MVC app (recommended; keeps one project) vs side-by-side/incremental (YARP) vs keep a System.Web island.
2. Data access: EF6 on .NET 10 (EF 6.5+, minimal change; recommended) vs EF Core migration.
3. Auth: ASP.NET Core Identity with cookie auth (recommended) vs other; Identity DB schema must stay compatible.
4. DI/bundling: built-in DI or Autofac.Extensions.DependencyInjection; replace Web.Optimization with static files or plain tags.
5. MSMQ `NewItemQueuePath`: replace with an abstraction (e.g. Azure Service Bus/RabbitMQ) vs remove/stub vs Windows-only MSMQ package.
6. UNC share + impersonation: keep `WindowsIdentity.RunImpersonated` (Windows only) vs abstract file storage.
7. log4net and Application Insights: keep log4net, move to the ASP.NET Core Application Insights SDK (recommended).
8. Configuration: Web.config appSettings/connectionStrings to appsettings.json plus options.
9. Test project: keep MSTest + Moq, retarget to net10.0 and rewrite controller tests for Core.
10. plan-checkpoint (applies: .NET Framework + ASP.NET host).

## Proposed waves (outcomes only)

Reference constraint: net461/net472 consumers cannot reference a net10.0-only library, so libraries cannot move before their consumers unless a transitional target is used. Intermediate outcomes must keep references buildable.

1. Wave 1: baseline environment (4.6.1 targeting pack) + SDK-style conversion of all 4 projects on current TFMs (packages.config -> PackageReference).
2. Wave 2: Common + Utilities multi-target `net472;net10.0` (or netstandard2.0 transitional), EF choice, remove System.Web from WebHelper. MVC and Test stay on net472 and keep building.
3. Wave 3: eShopLegacyMVC ASP.NET Core port to net10.0 (startup, config, DI, Identity, bundling, MSMQ, file service, telemetry/logging), coordinated with Wave 4 since Test references MVC and Common; Test moves in the same wave (or is temporarily excluded from the build).
4. Wave 4: eShopLegacyMVC.Test retarget to net10.0 and port tests; then drop the transitional net472 target from Common/Utilities.
5. Final validation Stage: restore/build/test sln on net10.0, smoke run, compare with baseline.
