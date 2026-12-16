# Wave 2 plan: eShopLegacyMVC ported to ASP.NET Core on net10.0

Node: `tsk_01M9ZQVA3PEBP7AHSDYGSE6KX1` (wave). Repository `rep_01M9ZQ3ETRXKMHTF9Y0T6HYF0J` (eShopUpgrade), base `e2e-accept1`.

## Destination and decisions

- Target `net10.0`, as configured for the scenario and in the request. Pinned note: "Upgrade decision: net10.0, whole eShopLegacyMVC.sln".
- From the upgrade planning Stage `tsk_01M9ZQ7W5RT9Q23KG4KTYXZPWE`:
  - `aspnet-port-strategy`: full ASP.NET Core rewrite in place, no System.Web adapters, no side-by-side host.
  - `identity-owin-replacement`: ASP.NET Core Identity with cookie authentication.
  - `data-access`: EF6 6.5.2, no EF Core.
  - `autofac-di`: built-in DI.
  - `msmq-messaging`: an interface with a replaceable implementation.
  - `binaryformatter-replacement`: `api/files` returns JSON.
  - `library-targeting`: net10.0 only, with interim test-project breakage accepted.
  - `plan-checkpoint`: Proceed.
- Asked in this wave's planning (`identity-store`, question `art_01M9ZRWCP5QKD4K91GZB03PS5N`). The user chose a custom ASP.NET Core Identity user store written on EF6 6.5.2 over the existing Identity 2 tables: no EF Core, and existing users and password hashes keep working. It was asked because ASP.NET Core Identity's stock store is EF Core, which `data-access` ("no EF Core") rules out, and `Microsoft.AspNet.Identity.EntityFramework` has no .NET 10 build.

## Evidence read

- The project files: legacy csproj (net472), `packages.config` (56 packages), `Global.asax.cs` (Autofac, routes, filters, bundles, EF initializer, `Session_Start`, log4net `Application_BeginRequest`), `Startup.cs`/`Startup.Auth.cs` (OWIN cookie auth), `IdentityConfig.cs`, `IdentityModels.cs` (Identity 2 `IdentityDbContext` on `IdentityDBContext`), `ApplicationModule.cs`, all controllers, `_Layout.cshtml`, `_LoginPartial.cshtml`, `Web.config`, `CatalogDBInitializer.cs` (`HostingEnvironment`, SQL scripts from the base directory), `FileService.cs` (impersonation, `HttpFileCollectionBase`) and `WeatherService.cs` (Newtonsoft, only depends on `ApplicationUser`, unused).
- Wave 1, as merged: Common/Utilities are net10.0. `Serializing.SerializeJson` exists. `WebHelper.UserAgent` uses `HttpContext.Current` through SystemWebAdapters 2.3.0, which this app does not register, so `_Layout` must read the user agent from the ASP.NET Core request instead.
- Assessment `issues project=eShopLegacyMVC`: 20 rules, 364 places, all mapped below. Security (NuGet.0004): jQuery 3.3.1 to 3.7.1, jQuery.Validation 1.17.0 to 1.21.0, Newtonsoft.Json 12.0.1 to 13.0.1, log4net 2.0.8 to 3.3.0, and Microsoft.AspNet.Identity.Owin 2.2.3 removed.
- Application Insights has no instrumentation key configured and no `TelemetryClient` usage, so it is removed without a replacement.
- Memory search: no exclusions.

## Split

The port is one project but can fail in three independent places: the host and the catalog slice; Identity with a custom EF6 store (the riskiest, and it depends on a person's decision); and the Web API, documents and session demo. To make each Task a buildable pull request, Task 1 temporarily excludes the files that Tasks 2 and 3 own from compilation. Each exclusion is a marked `STUB:port Task2-identity` or `STUB:port Task3-api-documents-session` group, and the owning Task removes it. The investigation's six-way split (csproj, DI and EF, Identity, MSMQ, controllers, views) was not used. It leaves the project unbuildable until the last Task, and its parts share `CatalogController.cs`, `_Layout.cshtml` and `Program.cs`. So DI, EF6 init, MSMQ, bundling and static assets go with the host in Task 1.

Dependencies: Task 2 and Task 3 depend on Task 1. Task 3 also depends on Task 2, because both edit the csproj exclusion groups and `Program.cs`, and Task 3 is the final sweep that proves no exclusion or `STUB:` remains.

## Finding ownership (assessment rules for eShopLegacyMVC)

| Rule | Task |
|---|---|
| Project.0001, Project.0002, NuGet.0001, NuGet.0003, Binding.0006, Binding.0007, Feature.1000, Feature.0001, Feature.0002, Feature.0003, Feature.0004, Feature.0006, Feature.0008; NuGet.0004 jQuery, jQuery.Validation, log4net | 1 |
| Feature.0005, Feature.0007; NuGet.0004 Microsoft.AspNet.Identity.Owin, Newtonsoft.Json | 2 |
| Api.0001/Api.0002/Api.0003 places | Each Task for its own files; Task 3 proves the whole project builds with none excluded |
| NuGet.0002 (potential) | Resolved by package removal in Task 1 |

## Steps

1. **eShopLegacyMVC is an SDK-style ASP.NET Core net10.0 app serving the catalog pages.** Brief: `mvc-core-host-catalog.md`. Depends on: none.
2. **eShopLegacyMVC authenticates with ASP.NET Core Identity and cookies over an EF6 store.** Brief: `mvc-identity-cookie-auth.md`. Depends on: 1.
3. **eShopLegacyMVC serves its Web API, documents and session demo on ASP.NET Core, with no temporary exclusions left.** Brief: `mvc-api-documents-session.md`. Depends on: 1 and 2.

Each brief carries its full goal, files, approach and acceptance in the child's description.

## Acceptance for this wave

- `dotnet build eShopLegacyMVC/eShopLegacyMVC.csproj` succeeds with no errors.
- The csproj is `Sdk="Microsoft.NET.Sdk.Web"` with `<TargetFramework>net10.0</TargetFramework>`. No `packages.config`, `Global.asax` or `Web.config` remains.
- No `System.Web`, `Microsoft.AspNet.*`, `Microsoft.Owin*`, `Owin`, `Autofac*`, `Microsoft.AspNet.Web.Optimization`, `Microsoft.ApplicationInsights.Web`/`Agent.Intercept`, `Microsoft.AspNet.TelemetryCorrelation`, `System.Messaging` or EF Core reference remains in eShopLegacyMVC.
- Endpoint routing, MVC-options filters, ASP.NET Core middleware, built-in DI, and EF6 6.5.2 initialized at startup.
- ASP.NET Core Identity with cookie auth over a custom EF6 store on the Identity 2 tables.
- An MSMQ abstraction with an in-memory implementation registered in DI.
- jQuery 3.7.1 or later, jQuery.Validation 1.21.0 or later, Newtonsoft.Json 13.0.1 or later or absent, and log4net 3.3.0 or later.
- `api/files` returns the brand list (Id, Brand) as JSON.
- The app starts and the catalog home page and Web API endpoints respond, or the reason is recorded.
- No `STUB:` markers in `eShopLegacyMVC/`, and no Common, Utilities or Test file changed.
