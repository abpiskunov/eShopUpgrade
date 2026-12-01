# eShopUpgrade .NET 10 assessment (scan and synthesis)

Destination: .NET 10 (LTS), `net10.0` (user-confirmed, ask_user key `target-framework`).
Scanned commit: `40c861dd197a519ee777c4fb3de5a995e440128e`. Task: `tsk_01M8RYR06ZCTR4BX3E8K2HPAEH`. Repository copy: `.github/upgrades/scenarios/dotnet-version-upgrade/by-task/tsk-01m8ryr06zctr4bx3e8k2hpaeh/assessment.md` (commit 79a4eb7).

## Scope and coverage

All 4 projects in `eShopLegacyMVC.sln` are covered. None is reused or excluded.

- Subject assessment: `assessment_01M8RZ9Z1R1TSJWNSPSBHMSR0K` (completed; repository `done`).
- Imports: `gai_01M8RZBHBQ55NGNWK81QRRFPQZ` (projects scan), `gai_01M8RZC7F8JRWVMZ5SM8W7F9T5` (package scan).
- Limitation: the analyzer warns "incomplete inventory/findings coverage" per project. This is the bulk analyzer's normal partial claim, not a gap.
- Scan totals: 16 issues, 92 incidents, effort 92 points. Mandatory 60, Potential 27, Optional 5. 3,853 LOC, 787 API references. All 4 projects are non-SDK-style.
- ARM64 was not assessed (not requested).

resolved (project reference edges):

- `eShopLegacy.Utilities` -> `eShopLegacy.Common`
- `eShopLegacyMVC` -> `eShopLegacy.Common`, `eShopLegacy.Utilities`
- `eShopLegacyMVC.Test` -> `eShopLegacy.Common`, `eShopLegacyMVC`

## Pre-upgrade baseline

Measured on the unchanged solution at the scanned commit (in a scratch copy, with no repository edits and no toolchain installation):

- Build: **succeeds** for all 4 projects (0 errors), Debug configuration.
  - Tool: Visual Studio 18 (Main) MSBuild, which has `Microsoft.WebApplication.targets`.
  - Command: `MSBuild.exe eShopLegacyMVC.sln /restore /p:RestorePackagesConfig=true /p:Configuration=Debug /p:TargetFrameworkFallbackSearchPaths=<nuget cache>\microsoft.netframework.referenceassemblies.net461\1.0.3\build`.
  - The fallback search path supplies the net461 reference assemblies for Common and Utilities; the net472 pack is installed.
  - Restore warnings (pre-existing): NU1902/NU1903/NU1904 vulnerabilities in `jQuery` 3.3.1, `jQuery.Validation` 1.17.0, `log4net` 2.0.8 (critical), `Microsoft.AspNet.Identity.Owin` 2.2.3 and `Newtonsoft.Json` 12.0.1.
- Tests: **31 passed, 0 failed, 0 skipped**.
  - Command: VS 18 `vstest.console.exe eShopLegacyMVC.Test\bin\Debug\eShopLegacyMVC.Test.dll /TestAdapterPath:packages\MSTest.TestAdapter.2.2.10\build\_common`.
  - Test classes: `CatalogControllerTest`, `PicControllerTest`, `CatalogDBContextTest`, `CatalogItemTest`, `FileServiceTest`.
- The older VS 2022 BuildTools MSBuild cannot build it (MSB4226, no Web workload; MSB3644 without the net461 fallback path). Use VS 18 MSBuild for any net472 re-check.
- Acceptance for the upgrade: the net10.0 test run must keep every one of these 31 passing tests passing, or list each removed or rewritten test with its reason.

## Per-project findings

| Project | TFM / format | Main findings |
|---|---|---|
| eShopLegacy.Common | net461, non-SDK, packages.config | Needs SDK-style conversion and retarget. EntityFramework 6.0.0 has no net10.0 build (candidate: EF 6.5.x, which supports net6+, or EF Core). `Utilities/Serializing.cs` uses `BinaryFormatter`, which does not compile on net10.0 (CS1061, SYSLIB0011) and throws at runtime (see Blockers). 190 LOC: models (`CatalogItem`, `CatalogBrand`, `CatalogType`, `SessionDemoModel`), `PaginatedItemsViewModel`, `Serializing`. |
| eShopLegacy.Utilities | net461, non-SDK | Needs SDK-style conversion and retarget. `WebHelper` uses `System.Web.HttpContext.Current.Request.UserAgent` (45 LOC). Replace with `IHttpContextAccessor`/`HttpRequest` and a FrameworkReference to `Microsoft.AspNetCore.App`, or move it into the web project. |
| eShopLegacyMVC | net472, WAP, ASP.NET MVC 5, packages.config (about 60 packages) | Carries nearly all the work. 2,853 LOC. Mandatory findings: NuGet.0001 (20 incompatible packages), NuGet.0003 (18 packages now in the framework), Feature.0001 (System.Web.Optimization bundling), Feature.1000 (Global.asax). Also binding-redirect rules and a security finding on 5 packages (NuGet.0004). The published Api.0001/Api.0002 findings belong to Common and Utilities (`BinaryFormatter` and `System.Web.HttpContext`), not MVC. |
| eShopLegacyMVC.Test | net472, MSTest 2.2.10, Moq 4.20.72 | Needs SDK-style conversion and retarget. References System.Web.Mvc 5.2.7, EF 6.2.0 and System.Messaging. Controller tests (`CatalogControllerTest`, `PicControllerTest`) depend on MVC 5 types and must be rewritten for ASP.NET Core. MSTest and Moq move to current versions (MSTest 3.x/4.x, Moq 4.20.x). |

## Blockers: packages with no net10.0 build and candidate successors

- `EntityFramework` 6.0.0 (Common), 6.2.0 (MVC, Test). EF 6.5.x runs on net10.0 for the code-first model. Alternative: EF Core 10 (SQL Server provider). This is decision D2.
- `Microsoft.AspNet.Mvc`, `Razor`, `WebPages`, `WebApi.Core`/`WebHost`, `Web.Infrastructure`, `Web.Optimization`/`WebGrease`/`Antlr`. All are System.Web based (`Microsoft.AspNet.WebApi.Client` is not; see below). Replace with ASP.NET Core MVC (`Microsoft.NET.Sdk.Web`), Razor views and static-asset tags. Web API controllers (`Controllers/Api`, `Controllers/WebApi`) become ASP.NET Core API controllers.
- `Microsoft.AspNet.Identity.Core`/`EntityFramework`/`Owin`, `Microsoft.Owin.*`, `Owin`. Replace with ASP.NET Core Identity (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`) and cookie authentication. Touches `Startup.cs`, `Startup.Auth.cs`, `IdentityConfig.cs`, `IdentityModels.cs` and `AccountController`. This needs a data decision: ASP.NET Identity v2 schemas differ from Core Identity.
- `Autofac.Mvc5`/`Autofac.WebApi2`. Replace with built-in DI, or `Autofac.Extensions.DependencyInjection` if Autofac must stay. `ApplicationModule` is small (4 registrations).
- `Microsoft.ApplicationInsights.Web`/`WindowsServer`/`PerfCounterCollector`/`Agent.Intercept`, `Microsoft.AspNet.TelemetryCorrelation`. Replace with `Microsoft.ApplicationInsights.AspNetCore` (or OpenTelemetry/Azure Monitor distro). `ApplicationInsights.config` is dropped and `httpModules` go with it.
- `System.Messaging` (MVC `CatalogController` uses `MessageQueue`; the test project references it). Has no .NET Core build. See the `migrating-to-msmq-messaging` skill (`MSMQ.Messaging` package) or replace with another queue. The queue path comes from the `NewItemQueuePath` appSetting.
- `log4net` 2.0.8 -> 3.x (supports net10.0, small API changes). `Newtonsoft.Json` 12.0.1 -> 13.x (a security finding applies). `Microsoft.Net.Compilers`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `Modernizr`, `Respond`, `jQuery`, `bootstrap` and `popper.js` as NuGet content packages. Drop the compiler packages. Move client assets to `wwwroot` (static files or LibMan).
- Compile and runtime blocker (not a package): `BinaryFormatter`. `eShopLegacy.Common/Utilities/Serializing.cs` (namespace `eShopLegacy.Utilities`) uses `BinaryFormatter.Serialize` and `UnsafeDeserialize`. Compiling the unchanged file against net10.0 (SDK 10.0.404) fails: CS1061 at line 21 (`UnsafeDeserialize` does not exist on .NET), and SYSLIB0011 errors at lines 11 and 19 (`BinaryFormatter` obsolete; an error when targeting net10.0, whereas .NET 5 introduced it as a warning). Even if the deserializer is removed and SYSLIB0011 suppressed, `Serialize` throws `NotSupportedException` at runtime on .NET 9+. `eShopLegacyMVC/Controllers/WebApi/FilesController.cs` (line 32) calls `SerializeBinary(brands)` for the brands download, and no code calls `DeserializeBinary`. The response is a .NET-specific binary blob, so replacing it changes the response format: identify the endpoint's consumers and agree the new format (for example JSON with `System.Text.Json`) under decision D9. The waves cover this in the libraries wave (`Serializing`) and the web host wave (`FilesController` response migration plus endpoint verification). The analyzer flags this: `Api.0001` (reported severity mandatory, graph severity required) at `Serializing.cs:21` for `UnsafeDeserialize`, and `Api.0002` (potential) for the obsolete `BinaryFormatter` calls.
- `Microsoft.AspNet.WebApi.Client` 5.2.7 is not System.Web based: it ships a netstandard2.0 build and can stay, or be replaced by `System.Net.Http.Json`.
- `System.*` shim packages (Buffers, Memory, Numerics.Vectors, Unsafe, Threading.Tasks.Extensions, IO.Compression, DiagnosticSource and others). Already in the framework (NuGet.0003). Remove them.

## SDK-style conversion needs

- All 4 projects are non-SDK. Three use packages.config (Common, MVC, Test); Utilities has none. Convert with `convert_dotnet_project_to_sdk_style`, then change to PackageReference, and remove `AssemblyInfo.cs` duplicates plus the binding redirects (Binding.0003/0004/0006/0007).
- The MVC project is a WAP with `Web.config`, `Web.Debug.config`, `Web.Release.config`, `Views/Web.config`, `ApplicationInsights.config` and `Global.asax`. Its SDK becomes `Microsoft.NET.Sdk.Web`.
- No `global.json`, CI pipeline or Dockerfile exists, so none needs updating. The upgrade may add a `global.json` pinning SDK 10.0.x. The machine has SDK 10.0.404 installed.

## ASP.NET MVC to ASP.NET Core port surface (eShopLegacyMVC)

- Controllers (MVC 5): `AccountController`, `CatalogController`, `PicController`, `DocumentsController`, `UserInfoController`, `AspNetSessionController`. Web API: `Api/CatalogController`, `WebApi/BrandsController`, `WebApi/FilesController`. All derive from System.Web types and need `ActionResult`/`IActionResult`, `HttpPostedFileBase`->`IFormFile` and `Server.MapPath`->`IWebHostEnvironment`/`wwwroot` changes (`PicController`).
- Views: 17 Razor `.cshtml` files, including `_Layout`, `_ViewStart` and `Views/Web.config`. Convert HTML helpers and `@Scripts.Render`/`@Styles.Render`, and add `_ViewImports` with tag helpers. Delete `Views/Web.config`.
- Bundling: `App_Start/BundleConfig.cs` (System.Web.Optimization, Feature.0001, 6 incidents). Replace with direct `<script>`/`<link>` tags (see the `migrating-mvc-bundling` skill).
- Global.asax: `Application_Start`, `Session_Start` (writes MachineName and SessionStartTime into the session), `Application_BeginRequest` (log4net `LogicalThreadContext` properties), `Database.SetInitializer`. Move to `Program.cs` middleware and DI. Session `InProc` -> `AddSession` plus `UseSession`.
- App_Start: `RouteConfig`, `FilterConfig`, `WebApiConfig`, `BundleConfig` -> `MapControllerRoute`, global filters, `AddControllers` options. `IdentityConfig`/`Startup.Auth.cs`/`Startup.cs` -> Core Identity and cookie auth.
- DI container: Autofac (`ApplicationModule`: `ICatalogService` mock vs real based on `UseMockData`, `CatalogDBContext`, `CatalogDBInitializer`, `CatalogItemHiLoGenerator`) -> `Program.cs` service registrations.
- Web.config settings to move to `appsettings.json`/options:
  - connection strings `CatalogDBContext` and `IdentityDBContext` (LocalDB, `Microsoft.eShopOnContainers.Services.CatalogDb` and `IdentityDb`);
  - appSettings `UseMockData`, `UseCustomizationData`, `files:BasePath`, `files:ServiceAccountId`, `files:ServiceAccountDomain`, `files:ServiceAccountPassword`, `weather:ApiKey`, `NewItemQueuePath`;
  - client validation flags (`ClientValidationEnabled`, `UnobtrusiveJavaScriptEnabled`), `sessionState`, `httpModules`.
- Secrets: `files:ServiceAccountPassword` and `weather:ApiKey` are blank in source. Use user-secrets or environment variables, not committed values.
- Data: `CatalogDBContext` plus `CatalogDBInitializer`/`PreconfiguredData`/`CatalogItemHiLoGenerator` (EF6 code-first initializer and a HiLo ID generator). Port depends on decision D2. If the two hosts share a database, schema changes must stay additive.
- Test project: 5 test classes, 31 tests (see baseline). `DbSetExtensions` provides EF6 `DbSet` mocking and needs rework for EF Core or EF 6.5.

## Dependency order

1. `eShopLegacy.Common` (leaf)
2. `eShopLegacy.Utilities` (depends on Common)
3. `eShopLegacyMVC` (Common, Utilities)
4. `eShopLegacyMVC.Test` (Common, MVC host)

## Proposed wave outline (outcomes only; the planning Stage owns the final plan)

Constraint: a net10.0-only library cannot be referenced by a net472 project. `eShopLegacyMVC` and `eShopLegacyMVC.Test` stay on net472 until the host port lands, so the libraries cannot move to net10.0 alone ahead of them. The outline uses a temporary multi-targeting bridge (decision D10); the alternative is to group all four projects into one coupled wave.

1. Tooling: add `global.json` for SDK 10.0.x. The baseline is already recorded above (build succeeds, 31/31 tests pass), so no baseline wave is needed. This can fold into wave 2.
2. Libraries bridge: `eShopLegacy.Common` and `eShopLegacy.Utilities` are SDK-style with `<TargetFrameworks>net472;net10.0</TargetFrameworks>` (net461 raised to net472, the consumers' TFM) and PackageReference. Both TFMs build, and the net472 MVC and test projects still build against them unchanged. Package references are conditioned per TFM where needed: EF 6.5.x supports both TFMs; EF Core, if chosen, goes on net10.0 only. `Serializing` gains the agreed replacement format (D9) on both TFMs, and the `BinaryFormatter` code is confined to net472 behind `#if NETFRAMEWORK`, because it does not compile on net10.0. `WebHelper` uses `System.Web` on net472 and ASP.NET Core `HttpContext` (FrameworkReference `Microsoft.AspNetCore.App`) on net10.0, unless D6 folds it into the web project.
3. Web host and tests port (coupled, one wave because the test project references the host): `eShopLegacyMVC` is an SDK-style ASP.NET Core app on net10.0, and `eShopLegacyMVC.Test` is SDK-style on net10.0 with its tests ported and passing. Split into independently failing slices if large: (a) project, `Program.cs`, configuration and DI; (b) controllers, views and bundling, including the `FilesController` brands download moved off `SerializeBinary` to the agreed format (D9) and the endpoint verified with a request or test that checks status, content type and body; (c) Identity/auth; (d) data (EF) and initializer; (e) telemetry and System.Messaging; (f) tests.
4. Retire the bridge: drop net472 from `eShopLegacy.Common` and `eShopLegacy.Utilities`, delete the `#if NETFRAMEWORK` code (including `BinaryFormatter`) and the net472-only package references. Every project targets only net10.0.
5. Final validation: clean restore/build with SDK 10, `dotnet test`, start the app, serve the catalog home page with HTTP 200, call the brands download endpoint and check the new format, and search for leftover old TFMs, packages.config, `BinaryFormatter` or SDK pins.

If D10 chooses grouping instead, waves 2 to 4 become one wave that converts and retargets all four projects to net10.0 together, with the same slices and the same `Serializing`/`FilesController` outcomes.

## Open decisions for the planning interview

- D1 `aspnet-port-strategy`: in-place port of `eShopLegacyMVC` vs side-by-side new ASP.NET Core project (incremental, e.g. YARP). Recommended: in-place port. It is a small app (2.9k LOC) and the acceptance criteria require no System.Web or MVC 5 references.
- D2 `ef-strategy`: EF 6.5.x on net10.0 vs EF Core 10. Recommended: EF Core 10 for the web host and Common. It is the supported path for ASP.NET Core and Identity. EF 6.5 is the lower-risk alternative if behavior parity (initializers, HiLo) matters more. This may warrant a decision spike on `CatalogDBInitializer`/HiLo.
- D3 `identity-strategy`: ASP.NET Core Identity with a schema migration vs a minimal replacement. Evidence: Owin and Identity v2 usage in `AccountController`/`Startup.Auth.cs`. Recommended: Core Identity with the existing LocalDB schema recreated in dev.
- D4 `messaging-strategy`: System.Messaging -> MSMQ.Messaging vs another queue or removal. Evidence: `CatalogController` plus `NewItemQueuePath`. Recommended: MSMQ.Messaging (Windows only) to preserve behavior.
- D5 `telemetry-strategy`: `Microsoft.ApplicationInsights.AspNetCore` vs OpenTelemetry/Azure Monitor. Recommended: ApplicationInsights.AspNetCore.
- D6 `utilities-system-web`: keep `eShopLegacy.Utilities` as a library using `IHttpContextAccessor`, or fold `WebHelper` (45 LOC) into the web project. Recommended: fold it in and retire the project if nothing else needs it; otherwise convert to a net10.0 library.
- D7 `baseline-acceptance`: the baseline is measured (solution builds; 31 passed, 0 failed, 0 skipped). Decide how controller tests rewritten for ASP.NET Core count against it: require a 1:1 port of all 31 tests, or allow listed removals and replacements with reasons. Recommended: port all 31 and list any test that cannot be ported, with its reason.
- D8 `dependency-versions`: confirm the target versions for `log4net` 3.x, `Newtonsoft.Json` 13.x and MSTest (3.x or later).
- D9 `binary-serialization`: replace `BinaryFormatter` in `Serializing` and the `FilesController` brands download with JSON (`System.Text.Json`) vs another format. Evidence: `Serializing.cs` fails to compile on net10.0 (CS1061 line 21, SYSLIB0011) and `Serialize` throws at runtime; `FilesController.cs` line 32 is the only caller. Recommended: JSON, after confirming the consumers of the brands endpoint.
- D10 `library-bridge`: multi-target `eShopLegacy.Common`/`eShopLegacy.Utilities` as `net472;net10.0` during the host port vs one grouped wave for all four projects. Evidence: the net472 MVC and test projects reference both libraries, and a net10.0-only library cannot be consumed from net472. Recommended: multi-targeting bridge, so the libraries are verified separately before the larger host port.

Soft checkpoint signals fire (the ASP.NET host is in scope, there are multiple waves and unresolved decisions), so the planning interview must include `plan-checkpoint`.
