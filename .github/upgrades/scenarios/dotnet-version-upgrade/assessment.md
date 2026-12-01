# eShopUpgrade .NET 10 assessment

Target: .NET 10 (LTS), `net10.0` (user-confirmed, key `target-framework`). Scope: all 4 projects in `eShopLegacyMVC.sln`, no exclusions.
Produced by task `tsk_01M8RQ5ZMZXRVR3G1D8A6EXWH2` (scan + synthesis). Scanned commit `40c861dd197a519ee777c4fb3de5a995e440128e`.

## Coverage

| Assessment record | Imports | Result |
|---|---|---|
| `assessment_01M8RQ99VC0XYM1MD87H134GP7` (completed) | `gai_01M8RQAXNPHWC44N3DVBPSVCTV` (projects), `gai_01M8RQBN292NWY6EWMHA5R40ZF` (packages) | 4 of 4 units assessed and complete, 0 failed, 0 reused, 0 excluded |

Limitations: bulk analyzer's "incomplete inventory/findings coverage" warnings per project (normal partial claim, not a gap). Package assessment used a quick heuristic scan of 13 key packages.

Totals (project scan): 16 issues, 92 incidents, 92 story points; Mandatory 60, Potential 27, Optional 5. Top rules: NuGet.0001 x20 (package incompatible with net10.0), NuGet.0003 x18 (functionality in framework), NuGet.0002 x11 (upgrade recommended), Api.0002 x8, Binding.0006 x6.

Build assets: no `global.json`, `Directory.Build.*`, CI pipeline (yml) or Dockerfile exists (verified by recursive file search). All 4 csproj are legacy non-SDK format; 3 of them (Common, eShopLegacyMVC, eShopLegacyMVC.Test) use `packages.config`. Utilities has none.

## Projects and resolved references

| Project | TFM today | Kind | LOC | Findings (req/pot/opt) | Project references |
|---|---|---|---|---|---|
| eShopLegacy.Common | net461 | classic library, packages.config (EntityFramework 6.0.0) | 190 | 8 (3/4/1) | none |
| eShopLegacy.Utilities | net461 | classic library, uses System.Web | 45 | 4 (2/2/0) | Common |
| eShopLegacyMVC | net472 | ASP.NET MVC 5 + Web API 2 + OWIN web app (Wap) | 2,853 | 13 (7/4/2) | Common, Utilities |
| eShopLegacyMVC.Test | net472 | MSTest test project | 765 | 8 (4/3/1) | Common, eShopLegacyMVC |

resolved: [{project: eShopLegacy.Common, reason: no project dependencies}, {project: eShopLegacy.Utilities, reason: depends on Common}, {project: eShopLegacyMVC, reason: depends on Common, Utilities}, {project: eShopLegacyMVC.Test, reason: depends on Common, eShopLegacyMVC}]

## Blockers

1. All 4 projects are non-SDK format (Project.0001/0002); 3 of them use packages.config (Utilities does not). SDK-style conversion, and PackageReference migration for the 3, are required first.
2. **eShopLegacyMVC** is System.Web based: Global.asax, `HttpApplication`, `Session_Start`, `HttpContext.Current`, App_Start (Bundle/Filter/Route/WebApi/Identity/Startup.Auth), OWIN/Katana, `DependencyResolver`, Razor views with Web.config. None of this exists on net10.0; it needs a port to ASP.NET Core (Program.cs, MVC controllers/views, middleware, Kestrel).
3. Incompatible packages (NuGet.0001, eShopLegacyMVC): Microsoft.AspNet.Mvc/Razor/WebPages/WebApi.*, Microsoft.AspNet.Web.Optimization + WebGrease + Antlr (bundling), Microsoft.AspNet.Identity.* (Core/EntityFramework/Owin), Microsoft.Owin.*, Owin, Microsoft.AspNet.SessionState.SessionStateModule, Microsoft.AspNet.TelemetryCorrelation, Microsoft.Web.Infrastructure, Microsoft.CodeDom.Providers.DotNetCompilerPlatform, Microsoft.Net.Compilers, Autofac.Mvc5, Autofac.WebApi2, Microsoft.ApplicationInsights.Web/WindowsServer and Agent.Intercept.
4. **Entity Framework 6** (Common 6.0.0, MVC 6.2.0): EF6 6.5 runs on net10.0 but uses `Database.SetInitializer`, `CatalogDBInitializer`, `DbSet` mocks in tests; decide EF6 6.5 vs EF Core (see decisions). Identity-on-EF6 (`IdentityModels`) has no direct port.
5. **Test project** references the net472 web app and MVC 5 types (`System.Web.Mvc`) in controller tests; it cannot reference the ported app without test rewrites.

## Risks (known fixes)

- Framework-included packages (NuGet.0003, 18): System.Buffers, System.Memory, System.Numerics.Vectors, System.Runtime.CompilerServices.Unsafe, System.Threading.Tasks.Extensions, System.IO.Compression(.ZipFile), System.IO.Pipelines, System.Threading.Channels, Microsoft.Bcl.AsyncInterfaces, System.Diagnostics.DiagnosticSource/PerformanceCounter: remove.
- Upgrade-recommended (NuGet.0002): Newtonsoft.Json 12.0.1, log4net 2.0.8, Autofac 4.9.1 (use Autofac.Extensions.DependencyInjection), Moq 4.20.72 / Castle.Core 5.1.1 (compatible), MSTest 2.2.10 (move to MSTest 3.x/4.x with Microsoft.NET.Test.Sdk).
- Binding redirects (Binding.0003/0004/0006/0007) in app.config/Web.config: drop on SDK-style.
- Api.0002 (source-incompatible APIs) in Common and Utilities, plus Api.0001: `System.Web` usage in Utilities `WebHelper.cs` and Common models; Utilities must drop System.Web or use `Microsoft.AspNetCore.Http` via FrameworkReference.
- Pkg.0003: version divergence across projects (e.g. System.Threading.Tasks.Extensions 4.5.2 vs 4.5.4, EF 6.0.0 vs 6.2.0).
- Configuration: appSettings in Web.config (`UseMockData`, `UseCustomizationData`, `files:*`, `weather:ApiKey`, `NewItemQueuePath` MSMQ path) move to appsettings.json; `files:BasePath` is a UNC path and service account credentials are empty strings.
- System.Messaging/MSMQ has no .NET 10 support and is in use: the catalog POST Create path calls `QueueItemCreatedMessage`, which sends to a `MessageQueue` at `NewItemQueuePath` (`eShopLegacyMVC/Controllers/CatalogController.cs:69-90`). The open question is whether that behavior must be preserved and how (replace, drop, abstract), not whether it is used.
- Client assets (bootstrap, jQuery, Modernizr, popper, Respond) are NuGet-delivered content under Scripts/Content; move to wwwroot.
- Session state, `ApplicationInsights.config`, log4net config need ASP.NET Core equivalents.
- Static files, `Web.Debug/Release.config` transforms become appsettings.{Environment}.json.
- Test harness: `dotnet test` requires Microsoft.NET.Test.Sdk and a new run baseline; the old net472 suite cannot be run on the build agent without .NET Framework tooling, so the baseline may be limited to what builds.

## Decisions for the planning interview

1. `aspnet-port-strategy`: in-place port of eShopLegacyMVC to ASP.NET Core MVC (recommended; app is small, 2.9k LOC, same controllers/views), vs side-by-side incremental (YARP) migration, vs rewrite. Evidence: blocker 2, 3.
2. `data-access`: keep EF6 (6.5, runs on net10.0, least change, recommended) vs move to EF Core. Evidence: blocker 4.
3. `identity-approach`: ASP.NET Core Identity (EF-based) replacing ASP.NET Identity 2 + OWIN cookie auth (recommended) vs remove auth.
4. `di-and-logging`: Autofac via `Autofac.Extensions.DependencyInjection` (recommended) vs built-in DI; log4net vs `Microsoft.Extensions.Logging`; App Insights SDK for ASP.NET Core.
5. `bundling-and-assets`: drop System.Web.Optimization, serve static files from wwwroot (recommended) vs add a bundler.
6. `unsupported-features`: MSMQ `NewItemQueuePath`, Web API controllers (`Controllers/WebApi`, `Controllers/Api`), session demo: port, replace or remove. MSMQ is confirmed in use in Create (CatalogController.cs:69-90); decide whether to preserve it and with what replacement.
7. `test-strategy`: rewrite controller tests for ASP.NET Core MVC and move to MSTest 3/4 (recommended).

Soft checkpoint applies (.NET Framework project and ASP.NET host in scope, blockers present, multiple waves).

## Proposed wave outline (dependency-first)

0. Baseline: record pre-change build/test state in a doc (net472 tests may be limited by tooling).
1. Wave 1, libraries: convert Common and Utilities to SDK-style and retarget to `net10.0`; EF 6.x and package cleanup; remove System.Web dependency in Utilities. Add `global.json` pinning a .NET 10 SDK.
2. Wave 2, web host: SDK-style `Microsoft.NET.Sdk.Web`, port startup, DI, config, EF/identity, controllers, Razor views, static assets; run with `UseMockData=true` and verify catalog pages return 200.
3. Wave 3, tests: convert test project, retarget, port controller tests, MSTest/Moq updates, baseline comparison.
4. Final validation Stage: clean restore/build `-c Release`, `dotnet test`, no NU1202/NU1701/NETSDK1138, smoke test pages, confirm no packages.config and no pinned older SDK.

Waves 2 and 3 can be a single wave if the test port stays small; Wave 1 must precede both.
