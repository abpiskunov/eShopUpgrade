# eShopUpgrade .NET 10 (LTS) assessment

Repository: abpiskunov/eShopUpgrade (rep_01M8W5X83H0CFBTXBAJ93ZX3NR). Target: net10.0 (user-confirmed, key `target-framework`). Scope: whole repository, no exclusions. Committed copy: .github/upgrades/scenarios/dotnet-version-upgrade/eshopupgrade-assessment.md (identical text).
Assessment record: `assessment_01M8W6FPYX9ADT0FRP9YWETJA0` (owner task tsk_01M8W6EG87Z9SWS91EPB1JSTG4, status completed, repository state done), scanned at commit 40c861dd197a519ee777c4fb3de5a995e440128e. Project-scan import: gai_01M8W6HDFRAFX9504J9ZNBKVZA; package-scan import: gai_01M8W6JDZ5ZD2KWFM6XBW7GW9D. No project directory changed between the scanned commit and this document's commit (only this file was added).

## Scope and coverage

4 of 4 projects covered (`assessment_by_unit`: assessed and complete for every unit); 0 failed, 0 not published, 0 not assessed, 0 stale, 0 reused, 0 excluded.

| Project | Current target | Format | packages.config |
|---|---|---|---|
| eShopLegacy.Common/eShopLegacy.Common.csproj | net461 | non-SDK-style | yes |
| eShopLegacy.Utilities/eShopLegacy.Utilities.csproj | net461 | non-SDK-style | no |
| eShopLegacyMVC/eShopLegacyMVC.csproj | net472 (ASP.NET MVC 5 / Web API 2 web application) | non-SDK-style | yes |
| eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj | net472 (MSTest) | non-SDK-style | yes |

Limitations:

- The bulk analyzer attaches "incomplete inventory/findings coverage; absence is not resolution" to each of the 4 projects, and "invocation project enumeration is incomplete". This is the analyzer's normal partial claim, not a coverage gap: a missing finding in the graph does not prove a project is clean. The blockers below that are marked "source read" were confirmed by reading the code, not only from the scan.
- File-level incidents without a source line are findings without navigable places (6 places are published, all in the api category).
- The legacy solution cannot be built in this environment (missing .NET Framework 4.6.1/4.7.2 targeting packs, unrestored packages.config packages, missing `Microsoft.WebApplication.targets`). This is pre-existing (it fails identically on the base commit) and does not affect the scan.

resolved (from the published project reference edges, checked in both directions):

| Project | Reason |
|---|---|
| eShopLegacy.Common | picked; dependency of eShopLegacy.Utilities, eShopLegacyMVC, eShopLegacyMVC.Test |
| eShopLegacy.Utilities | picked; uses eShopLegacy.Common; dependency of eShopLegacyMVC |
| eShopLegacyMVC | picked; uses eShopLegacy.Common and eShopLegacy.Utilities; dependency of eShopLegacyMVC.Test |
| eShopLegacyMVC.Test | picked; uses eShopLegacy.Common and eShopLegacyMVC |

5 reference edges, all inside the picked list. No related project exists outside it. NuGetGallery has no dependency edges with this repository.

## Scan results (net10.0)

Graph rollup: 31 findings across 4 affected projects (required 16, potential 11, optional 4). By category: other 13, project 8, nuget 7, api 3 (6 places).

Scan report: 16 issues, 92 incidents. Severity: Mandatory 60, Potential 27, Optional 5. Categories: NuGet 54, Binding 14, Api 9, Project 8, Feature 7. All 4 projects are non-SDK-style (Project.0001) and need a target framework change (Project.0002). 3,853 lines of code and 787 API references scanned.

## Blockers

Findings that stop a project from reaching net10.0 until a design decision and code change are made.

1. **System.Web host (eShopLegacyMVC).** System.Web, ASP.NET MVC 5 and Web API 2 do not exist on .NET 10 (Feature.1000, Feature.0001, NuGet.0001 x20). The project needs a port to ASP.NET Core (Microsoft.NET.Sdk.Web with a Program.cs entry point), not a retarget. The port covers: Global.asax startup (Autofac container, `UseMockData` switch, database initializer, log4net), MVC controllers (Account, AspNetSession, Catalog, Documents, Pic, UserInfo), Web API controllers (Catalog, Brands, Files), the Autofac `ApplicationModule`, Razor views and layout, bundling, OWIN/Identity startup, and Web.config modules, handlers and settings.
2. **Server packages with no .NET 10 build** (cannot be restored usefully for net10.0; each is replaced by ASP.NET Core or dropped):
   - Microsoft.AspNet.Mvc 5.2.7, Microsoft.AspNet.Razor, Microsoft.AspNet.WebPages
   - Microsoft.AspNet.WebApi.Core 5.2.7, Microsoft.AspNet.WebApi.WebHost 5.2.7
   - Autofac.Mvc5 4.0.2, Autofac.WebApi2 4.3.1
   - Microsoft.AspNet.Web.Optimization (bundling, Feature.0001 x6), WebGrease, Antlr
   - Microsoft.AspNet.Identity.Core/EntityFramework/Owin 2.2.3 and Microsoft.Owin.* (System.Web-hosted OWIN)
   - Microsoft.ApplicationInsights.Web and its System.Web modules, Microsoft.AspNet.TelemetryCorrelation, Microsoft.Web.Infrastructure, Microsoft.AspNet.SessionState.SessionStateModule
   - Not a blocker: Microsoft.AspNet.WebApi.Client 5.2.7 has no net10.0 build, but its .NET Standard 2.0 asset restores and runs on net10.0 without NU1701; it can stay or be replaced by `System.Net.Http.Json`.
3. **EntityFramework 6.2.0 (eShopLegacyMVC) and 6.0.0 (eShopLegacy.Common) are .NET Framework-only.** nuget.org lists 6.2.0 as targeting only .NET Framework 4.0 and marks it deprecated (legacy) with EntityFramework 6.5.1 as the suggested alternative. Restoring it for net10.0 would fall back to the net40 asset (NU1701) and is not supported. It must be **upgraded to EF 6.5.x** (the package tool reports EntityFramework 6.5.2 supports net10.0) **or replaced with EF Core**; decision `data-access`. The two projects also disagree on the version (6.0.0 vs 6.2.0); one version must be chosen for both.
4. **BinaryFormatter (source read).** `eShopLegacy.Common/Utilities/Serializing.cs` uses `BinaryFormatter.Serialize` and `UnsafeDeserialize`. BinaryFormatter is removed from .NET 9 and later (the in-box implementation throws `PlatformNotSupportedException`). Its consumer `eShopLegacyMVC/Controllers/WebApi/FilesController.cs:29` serializes the endpoint response with it, so both the serializer and the endpoint's wire format must change. Decision `serialization-replacement`.
5. **Static `HttpContext.Current` in a library (source read).** `eShopLegacy.Utilities/WebHelper.cs` reads `System.Web.HttpContext.Current.Request.UserAgent`; `eShopLegacyMVC/Views/Shared/_Layout.cshtml:45` consumes it. Utilities cannot reach net10.0 while it references System.Web, and the replacement (`IHttpContextAccessor` or a value passed in by the host) changes its API. This ties the library wave to the host design and rules out a netstandard2.0 Utilities without that rework. Decision `user-agent-access`.
6. **MSMQ (source read).** `eShopLegacyMVC/Controllers/CatalogController.cs:81` sends a `System.Messaging.MessageQueue` message (with `XmlMessageFormatter`) to `NewItemQueuePath` (`FormatName:DIRECT=OS:servername\private$\newitems`) after each catalog item is created. System.Messaging does not exist on .NET 10 and has no in-box replacement; both eShopLegacyMVC and eShopLegacyMVC.Test reference the System.Messaging assembly. Decision `legacy-features`.
7. **Windows impersonation for the UNC file share (source read).** `eShopLegacyMVC/Services/FileService.cs` P/Invokes `advapi32 LogonUser` and calls `WindowsIdentity.Impersonate(token)` (lines 42, 54, 67) to read files from `files:BasePath` (`\\bvtsrv2\Team\MikeRou\eShopFiles`). `WindowsIdentity.Impersonate` does not exist on .NET 10; the equivalent is `WindowsIdentity.RunImpersonated`, which is Windows-only (CA1416). Note a pre-existing config mismatch: Web.config defines `files:ServiceAccountId`, but the code reads `Files:ServiceAccountUsername`, so the username is empty today. With no username, `LogonUser` is skipped (FileService.cs:38-67) but `WindowsIdentity.Impersonate` is still called with the current process token on list, download and upload, so the Windows-only impersonation call remains on every file operation. Decision `legacy-features`.
8. **Test project.** eShopLegacyMVC.Test exercises MVC 5 controller types (`CatalogController`, `PicController`) and `FileService` through eShopLegacyMVC, so those tests must be rewritten against the ported ASP.NET Core types; it cannot move before the host does.

## Risks

Findings that need care but have known fixes.

- **Autofac 4.9.1 (eShopLegacyMVC): compatible, not a blocker.** nuget.org lists .NET Standard 1.1 and .NET Framework 4.5 assets; the .NET Standard asset restores on net10.0. Upgrading (the package tool reports Autofac 9.3.4 for net10.0) is modernization and is required anyway if `Autofac.Extensions.DependencyInjection` is chosen, because that package needs a current Autofac. Decision `di-container`.
- **log4net 2.0.8 (eShopLegacyMVC): compatible, but vulnerable.** nuget.org lists .NET Standard 1.3 and .NET Framework 2.0 assets, so it restores on net10.0; framework compatibility is not the problem. It carries advisories GHSA-2cwj-8chv-9pp9 (critical) and GHSA-4f7c-pmjv-c25w, so it must be upgraded (the package tool reports log4net 3.6.0 for net10.0) or replaced with Microsoft.Extensions.Logging. Usage: `Global.asax.cs`, `CatalogController`, `PicController`, and `[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.xml")]` in `Properties/AssemblyInfo.cs`; the assembly attribute must move to startup code in an SDK-style host. Decision `logging`.
- **Other package upgrades and vulnerabilities.** Newtonsoft.Json 12.0.1, MSTest.TestAdapter/TestFramework 2.2.10 and Moq 4.20.72 need current versions; the scan reports NuGet.0004 (vulnerable package) x5 and NuGet.0002 (upgrade recommended) x11. NuGet.0003 x18 are System.* shim packages whose functionality is in the framework; drop them. Microsoft.Net.Compilers 4.2.0 and Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1 are build-time packages for the legacy web project and are dropped with SDK-style.
- **Binding redirects** (Binding.0003/0004/0006/0007, 14 incidents) in Web.config and app.config disappear with SDK-style projects; remove rather than port them.
- **API incompatibilities.** Api.0002 x8 and Api.0001 x1 source/binary incompatibilities (6 places in the graph; query `assessment_unit_findings`). `eShopLegacyMVC/Controllers/WebApi/BrandsController.cs:7` has `using System.Runtime.Remoting.Messaging;` (Remoting does not exist on .NET 10; remove it).
- **EF and Identity coupling.** `IdentityDbContext` (Identity 2 on EF6) and the `CatalogDBContext` initializer (`CatalogDBInitializer`, reads `UseCustomizationData`) constrain the data-access and identity choices. Keep any schema change additive.
- **Configuration migration.** Settings read via `ConfigurationManager` move to ASP.NET Core configuration: connection strings `CatalogDBContext` and `IdentityDBContext` (SQL LocalDB, System.Data.SqlClient); appSettings `UseMockData=false` (read twice in `Global.asax.cs`), `UseCustomizationData=false` (`CatalogDBInitializer.cs:29`), `files:BasePath`, `files:ServiceAccount*`, `weather:ApiKey`, `NewItemQueuePath`, and `webpages:*` (dropped with Razor 3). Secrets (`files:ServiceAccountPassword`, `weather:ApiKey`) belong in user-secrets or environment variables, not appsettings.json.
- **Project format.** All four projects need SDK-style conversion; packages.config exists only in Common, eShopLegacyMVC and Test (Utilities has none) and becomes PackageReference. Keep conversion separate from retargeting where a project can still build on its current target.
- **Static content.** bootstrap, jQuery, Modernizr, popper.js and Respond are content NuGet packages; they move to `wwwroot` (copied or via LibMan). Modernizr and Respond target old browsers and can likely be dropped.

## Test baseline

31 `[TestMethod]` attributes across 5 files: CatalogControllerTest 9, CatalogItemTest 9, CatalogDBContextTest 5, FileServiceTest 5, PicControllerTest 3. The executed count on .NET 10 must not drop without a recorded reason tied to an upgrade decision (for example tests of MSMQ or impersonation behavior removed by `legacy-features`). No CI definitions, global.json, Directory.Build.* or Directory.Packages.props exist; tests cannot run in this environment on the legacy targets (pre-existing).

## Decisions raised for the planning interview

Each decision lists the evidence that raises it and a recommended option.

1. **`aspnet-port-strategy`**
   - Evidence: blocker 1; eShopLegacyMVC is one small app (about 3.9k LOC total in the repo, 9 controllers) with no other hosts or consumers.
   - Options: in-place port to ASP.NET Core; incremental side-by-side with YARP (`scaffold_dotnet_yarp_proxy`); full rewrite.
   - Recommended: **in-place port**. The app is small enough to move in one wave; YARP adds a second host and a proxy for little benefit here.
2. **`data-access`**
   - Evidence: blocker 3 (EF 6.2.0/6.0.0 are .NET Framework-only and deprecated); Identity 2 uses `IdentityDbContext` on EF6; `CatalogDBInitializer` uses EF6 initializers.
   - Options: upgrade to EntityFramework 6.5.x (runs on net10.0) in both Common and eShopLegacyMVC; migrate to EF Core.
   - Recommended: **EF 6.5.x**, unified to one version. Least behavior change during a framework port; EF Core can follow as separate work. Note that EF6 with ASP.NET Core Identity needs either an EF6-based identity store or EF Core for identity only.
3. **`identity-auth`**
   - Evidence: Microsoft.AspNet.Identity.* 2.2.3 and Microsoft.Owin.* have no .NET 10 build (blocker 2); `AccountController` and OWIN startup depend on them.
   - Options: ASP.NET Core Identity (EF Core store against the existing `IdentityDBContext` database); cookie authentication only; drop authentication.
   - Recommended: **ASP.NET Core Identity**, keeping the `IdentityDBContext` connection string; validate password hash compatibility (Identity 2 hashes are verified by Core Identity's V2 compatibility mode).
4. **`di-container`**
   - Evidence: Autofac.Mvc5 and Autofac.WebApi2 have no .NET 10 build; Autofac 4.9.1 itself is compatible (risk list); `ApplicationModule` registers the services.
   - Options: keep Autofac via Autofac.Extensions.DependencyInjection (requires upgrading Autofac); move to built-in `Microsoft.Extensions.DependencyInjection`.
   - Recommended: **Autofac.Extensions.DependencyInjection** with a current Autofac, reusing `ApplicationModule` unchanged.
5. **`library-tfm`**
   - Evidence: Common and Utilities have no consumers outside this repository (no cross-repo edges); WebHelper needs host types (blocker 5); EF 6.5.x supports netstandard2.1, not netstandard2.0.
   - Options: net10.0; netstandard2.0; multi-target net472;net10.0 during transition.
   - Recommended: **net10.0** for both. netstandard2.0 buys nothing without other consumers and conflicts with EF 6.5 and the WebHelper rework; multi-targeting is unnecessary because the host moves in one wave.
6. **`config-migration`**
   - Evidence: configuration keys in the risk list; `ConfigurationManager` reads in `Global.asax.cs`, `CatalogDBInitializer.cs`, `FileService.cs`, `CatalogController.cs`.
   - Options: appsettings.json plus user-secrets/environment variables via `IConfiguration`/`IOptions`; keep `System.Configuration.ConfigurationManager` with an app.config.
   - Recommended: **appsettings.json + `IOptions`**, secrets in user-secrets/environment, and fix the `ServiceAccountId`/`ServiceAccountUsername` key mismatch explicitly (record whichever name is kept).
7. **`bundling-and-telemetry`**
   - Evidence: Microsoft.AspNet.Web.Optimization (Feature.0001 x6) and Microsoft.ApplicationInsights.Web have no .NET 10 build.
   - Options: static files with direct `<link>/<script>` tags (or WebOptimizer) and Microsoft.ApplicationInsights.AspNetCore (or OpenTelemetry); drop telemetry.
   - Recommended: **static files with direct tags** and **Microsoft.ApplicationInsights.AspNetCore** only if an instrumentation key is configured; otherwise drop telemetry and record it.
8. **`legacy-features`** (MSMQ and UNC share)
   - Evidence: blockers 6 and 7. MSMQ: `CatalogController.cs:81` sends to `NewItemQueuePath`, which defaults to a placeholder server (`servername`) in Web.config; that is a placeholder default, not proof that no deployment uses MSMQ, and the code does send a message to the configured queue. UNC: `FileService.cs` reads `\\bvtsrv2\Team\MikeRou\eShopFiles`; because of the key mismatch `LogonUser` is skipped, but `WindowsIdentity.Impersonate` is still called with the current token on list, download and upload.
   - Options for MSMQ: replace with an abstraction (`INewItemNotifier`) backed by a no-op/log implementation, with a real broker (Azure Service Bus, RabbitMQ) as later work; keep MSMQ via a third-party MSMQ client (Windows-only); drop the message.
   - Options for the file share: keep the file service on a configurable path using plain `System.IO` and `WindowsIdentity.RunImpersonated` only when credentials are configured (Windows-only, guarded with `OperatingSystem.IsWindows()`); drop impersonation; move to blob storage.
   - Recommended: **MSMQ behind an interface with a logging implementation** (preserves the call site) as an explicit behavior change that is acceptable only if the user confirms no deployment needs the queue; otherwise keep a Windows-only third-party MSMQ client; and **file service on a configurable path with optional `RunImpersonated` on Windows**. Record the behavior change in the upgrade documents and keep the FileServiceTest cases.
9. **`serialization-replacement`**
   - Evidence: blocker 4 (`Serializing.cs`, `FilesController.cs:29`).
   - Options: System.Text.Json; Newtonsoft.Json; enable the out-of-band unsupported BinaryFormatter package.
   - Recommended: **System.Text.Json**, changing the FilesController response to JSON and recording the wire-format change. The unsupported BinaryFormatter package is insecure and not acceptable for a new target.
10. **`user-agent-access`**
    - Evidence: blocker 5 (`WebHelper.cs`, `_Layout.cshtml:45`).
    - Options: `IHttpContextAccessor` injected into WebHelper (Utilities references `Microsoft.AspNetCore.App` framework); have the view read `Context.Request.Headers.UserAgent` and keep Utilities host-free.
    - Recommended: **read the header in the host** (view or a small tag helper) and remove the System.Web dependency from Utilities, so Utilities stays a plain net10.0 library.
11. **`logging`**
    - Evidence: log4net 2.0.8 critical advisories; assembly-level `XmlConfigurator`.
    - Options: upgrade to log4net 3.x with explicit startup configuration; move to Microsoft.Extensions.Logging (optionally with a log4net provider).
    - Recommended: **Microsoft.Extensions.Logging** in the ported host (the controllers already only call `_log.Info/Error`), which removes the vulnerable package.
12. **`test-stack`**
    - Evidence: MSTest 2.2.10 and Moq; blocker 8.
    - Options: MSTest 3.x+ (or MSTest.Sdk) with Moq; switch framework.
    - Recommended: **keep MSTest (current major) and Moq**, so the 31 tests are ported, not rewritten in another framework.

## Proposed wave outline (dependency-first, outcomes only)

1. **Wave 1, libraries.** eShopLegacy.Common and eShopLegacy.Utilities are SDK-style, use PackageReference (Common), target net10.0 (per `library-tfm`), and build. Outcomes include: EntityFramework at the version chosen in `data-access`; `Serializing.cs` no longer uses BinaryFormatter (per `serialization-replacement`); `WebHelper.cs` no longer references System.Web (per `user-agent-access`; a clearly marked temporary stub is acceptable only if resolved in Wave 2).
2. **Wave 2, web host.** eShopLegacyMVC is SDK-style on Microsoft.NET.Sdk.Web targeting net10.0, with no System.Web, Microsoft.AspNet.Mvc/WebApi, Autofac.Mvc5/WebApi2, Owin or Web.Optimization references. Outcomes include: Program.cs startup with DI (`di-container`), configuration (`config-migration`), data access and initializer (`data-access`), identity (`identity-auth`), logging (`logging`), static assets and telemetry (`bundling-and-telemetry`), MSMQ and file-share replacements (`legacy-features`), FilesController JSON response; with `UseMockData=true` it starts and `GET /`, a catalog item details page and the PicController picture route return 200.
3. **Wave 3, tests.** eShopLegacyMVC.Test is SDK-style on net10.0 with the chosen test stack (`test-stack`), references no System.Messaging or MVC 5 types, and `dotnet test` passes with at least 31 executed tests or a recorded reason for each removed test.
4. **Final validation Stage.** From a clean clone with the .NET 10 SDK: `dotnet restore`, `dotnet build -c Release` and `dotnet test` of eShopLegacyMVC.sln succeed with no NU1701 or NU1901-NU1904 warnings for changed packages; no TargetFrameworkVersion, net4x TFM or packages.config remains; the smoke test above passes.

Ordering notes for the planning Stage: Wave 3 depends on the controller surface from Wave 2; Wave 1's WebHelper and FilesController changes touch host files, so Waves 1 and 2 may be merged or Wave 1 may carry a marked stub. The planning Stage owns the final order and ownership.
