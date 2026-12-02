# eShopUpgrade .NET 10 (LTS) assessment

Repository: abpiskunov/eShopUpgrade. Target: net10.0 (user-confirmed, key `target-framework`). Scope: whole repository, no exclusions.
Assessment record: `assessment_01M8W6FPYX9ADT0FRP9YWETJA0` (task tsk_01M8W6EG87Z9SWS91EPB1JSTG4), scanned at commit 40c861dd197a519ee777c4fb3de5a995e440128e. Project import: gai_01M8W6HDFRAFX9504J9ZNBKVZA; plus 14 package-scan imports.

## Coverage

4 of 4 projects covered (assessment_by_unit: all `complete`); 0 failed, 0 not assessed, 0 reused, 0 excluded.
Limitation: the bulk analyzer reports "incomplete inventory/findings coverage" per project; this is its normal partial claim, not a gap.

resolved:

| Project | Reason |
|---|---|
| eShopLegacy.Common | picked; dependency of Utilities, eShopLegacyMVC, eShopLegacyMVC.Test |
| eShopLegacy.Utilities | picked; uses Common; dependency of eShopLegacyMVC |
| eShopLegacyMVC | picked; uses Common and Utilities; dependency of eShopLegacyMVC.Test |
| eShopLegacyMVC.Test | picked; uses Common and eShopLegacyMVC |

No related project exists outside the picked list. NuGetGallery has no edges to this repo.

## Scan results (net10.0)

16 issues, 92 incidents. Severity: Mandatory 60, Potential 27, Optional 5. Categories: NuGet 54, Binding 14, Api 9, Project 8, Feature 7. All 4 projects are non-SDK-style (Project.0001) and need a TFM change (Project.0002). 3,853 LOC, 787 API references scanned.

## Blockers

- **System.Web / ASP.NET MVC 5 / Web API 2 host** (eShopLegacyMVC): System.Web does not exist on .NET 10. Needs an ASP.NET Core port (Microsoft.NET.Sdk.Web, Program.cs), not a retarget. Includes Global.asax init (Feature.1000), controllers (Account, AspNetSession, Catalog, Documents, Pic, UserInfo, plus Web API Catalog/Brands/Files), Autofac `ApplicationModule`, Razor views, Web.config modules/handlers.
- **Packages with no .NET 10 build**: Microsoft.AspNet.Mvc 5.2.7, Microsoft.AspNet.WebApi.Core/WebHost 5.2.7 (server packages, incompatible), Microsoft.AspNet.Razor/WebPages, Autofac.Mvc5 4.0.2, Autofac.WebApi2 4.3.1, Microsoft.AspNet.Web.Optimization (bundling, Feature.0001 x6), Microsoft.AspNet.Identity.* 2.2.3 and Microsoft.Owin.* (System.Web hosting), Microsoft.ApplicationInsights.Web and its System.Web modules, Microsoft.Web.Infrastructure, SessionStateModule, TelemetryCorrelation. NuGet.0001 x20, NuGet.0003 x18 (functionality now in the framework; many System.* shims).
- Not a blocker: Microsoft.AspNet.WebApi.Client 5.2.7 has no net10.0 build but its .NET Standard 2.0 asset restores and runs on .NET 10 (no NU1701); it can stay or move to HttpClient JSON extensions.
- **Library API blockers** (found in source, not only counted in the scan):
  - `eShopLegacy.Common/Utilities/Serializing.cs` uses `BinaryFormatter` (`Serialize`, `UnsafeDeserialize`). BinaryFormatter is removed from .NET 9+ (the in-box implementation throws). It is used by `eShopLegacyMVC/Controllers/WebApi/FilesController.cs:29` for the response, so the serializer needs a replacement (System.Text.Json or similar) and a wire-format decision for the endpoint. Decision `serialization-replacement`.
  - `eShopLegacy.Utilities/WebHelper.cs` uses `System.Web.HttpContext.Current.Request.UserAgent` (static), consumed by `eShopLegacyMVC/Views/Shared/_Layout.cshtml:45`. This forces Utilities off System.Web: replace with `IHttpContextAccessor` or read the header in the host. It also means `library-tfm` must not be netstandard2.0 without that rework, and Wave 1 depends on the host design from Wave 2.
- **Test project** references MVC 5 types through eShopLegacyMVC, so controller tests must be rewritten against ASP.NET Core types.

## Risks

- EntityFramework 6.0.0 (Common) vs 6.2.0 (MVC): version skew. EF 6.x runs on .NET 10 via EntityFramework 6.5.x, but `IdentityDbContext` (Identity 2) coupling and migrations tooling constrain the EF6 vs EF Core choice.
- Autofac 4.9.1, log4net 2.0.8, Newtonsoft.Json 12.0.1, MSTest 2.2.10 and Moq need upgrades. NuGet.0004 (vulnerable packages) x5; NuGet.0002 x11.
- Binding redirects (Binding.0003/0004/0006/0007) disappear with SDK-style; remove them.
- Api.0002 x8 and Api.0001 x1 source/binary incompatibilities; detail is in the graph (`assessment_unit_findings`).
- Web.config settings to migrate to ASP.NET Core configuration: connection strings `CatalogDBContext` and `IdentityDBContext` (LocalDB, System.Data.SqlClient); appSettings `UseMockData=false`, `UseCustomizationData=false`, `files:BasePath` (UNC share), `files:ServiceAccount*`, `weather:ApiKey`, `NewItemQueuePath` (MSMQ, unavailable on .NET 10 without a replacement), `webpages:*`.
- packages.config exists only in Common, MVC and Test (Utilities has none) and becomes PackageReference; all four projects need SDK-style conversion (keep conversion separate from retargeting).
- Static content packages (bootstrap, jQuery, Modernizr, popper.js, Respond) are content; move to wwwroot or libman.

## Test baseline

31 test attributes across 5 files (FileServiceTest, CatalogItemTest, PicControllerTest, CatalogControllerTest, CatalogDBContextTest). The final executed count must not drop without a recorded reason. No CI definitions, global.json, Directory.Build.* or Directory.Packages.props exist.

## Decisions raised (planning interview)

1. `aspnet-port-strategy`: in-place port (recommended, one small app) vs incremental side-by-side with YARP vs rewrite.
2. `data-access`: stay on EF 6.5.x (recommended, least change) vs EF Core.
3. `identity-auth`: OWIN/Identity 2 to ASP.NET Core Identity (recommended) vs drop.
4. `di-container`: Autofac.Extensions.DependencyInjection (recommended) vs built-in DI.
5. `library-tfm`: net10.0 for Common/Utilities (recommended; no other consumers) vs netstandard2.0.
6. `config-migration`: Web.config to appsettings.json plus user-secrets/env (recommended).
7. `bundling-and-telemetry`: replace Web.Optimization with static files; ApplicationInsights.Web with the AspNetCore SDK.
8. `legacy-features`: MSMQ (`NewItemQueuePath`) and UNC file share: replace or drop.
9. `test-stack`: MSTest 3.x+ and Moq retained (recommended).
10. `serialization-replacement`: replace BinaryFormatter in Serializing.cs (System.Text.Json recommended) and decide the FilesController response format.
11. `user-agent-access`: replace static HttpContext.Current in WebHelper with IHttpContextAccessor/host-supplied value (affects Utilities API and _Layout).

## Proposed wave outline (dependency-first, outcomes only)

1. Wave 1, libraries: Common and Utilities are SDK-style, PackageReference, net10.0 (per library-tfm), and build; includes removing BinaryFormatter and the System.Web dependency in WebHelper (or a clearly marked temporary stub resolved in Wave 2).
2. Wave 2, web host: eShopLegacyMVC is SDK-style and ported to ASP.NET Core on net10.0 (config, DI, data access, identity, views, bundling) and serves the catalog with UseMockData=true.
3. Wave 3, tests: eShopLegacyMVC.Test is SDK-style on net10.0; tests pass with count at least the baseline.
4. Final validation Stage: clean `dotnet restore/build/test` of eShopLegacyMVC.sln on the .NET 10 SDK; no legacy TFMs or packages.config remain.

Wave 3 test rewrites depend on the new controller surface from wave 2; the planning Stage owns ordering.
