# Completion: eShopLegacyMVC.sln on net10.0

## Destination and scope

- Destination: `net10.0` (explicit in the scenario configuration).
- Scope: all four projects of `eShopLegacyMVC.sln`: eShopLegacy.Common, eShopLegacy.Utilities, eShopLegacyMVC, eShopLegacyMVC.Test. No exclusions.

## Waves delivered

Merged to `e2e-accept1` (head `e36a263`):

- Wave 1 (libraries):
  - PR #38 (`723ad4f`): SDK-style conversion of Common and Utilities.
  - PR #39 (`136a680`): retarget of the libraries to net10.0 with EF6 and System.Text.Json.
- Wave 2 (web application):
  - PR #40 (`73d493c`): MSMQ replacement and port groundwork (notes in `by-task/tsk-01m9zs494myxjdnbad2ay42eyh/notes.md`).
  - PR #41 (`29fde91`): ASP.NET Core Identity with cookies over an EF6 store (notes in `by-task/tsk-01m9zs494myxjdnbad2ay42eyj/identity-notes.md`).
  - PR #42 (`b842266`): eShopLegacyMVC on ASP.NET Core (Web API, documents, session demo; no temporary exclusions left).
- Wave 3 (tests):
  - PR #43 (`e36a263`): eShopLegacyMVC.Test on net10.0 with current MSTest.

## Decisions

- `aspnet-port-strategy`: full ASP.NET Core rewrite.
- `identity-owin-replacement`: ASP.NET Core Identity + cookies.
- `data-access`: EF6 6.5.2 retained.
- `autofac-di`: replaced by built-in DI.
- `msmq-messaging`: `ICatalogItemQueue` with `InMemoryCatalogItemQueue`.
- `library-targeting`: net10.0 only.
- `test-framework`: current MSTest (4.5.3), tests ported, count and intent kept.
- `binaryformatter-replacement`: System.Text.Json; `api/files` returns JSON.

## Exceptions

None. Every required finding is fixed.

## Known limitations (not blocking)

- Identity passwords re-hashed in V3 format can no longer be read by the old OWIN app.
- `Sequence.sql` scripts hardcode `USE` of the default catalog.
- MSMQ was replaced by an in-memory queue behind `ICatalogItemQueue`; a durable implementation is a later choice.
- Utilities `WebHelper.cs` still uses `System.Web`, which compiles through `Microsoft.AspNetCore.SystemWebAdapters` 2.3.0 (referenced in `eShopLegacy.Utilities.csproj`). Common `CatalogType.cs` and `CatalogBrand.cs` have unused `using System.Web;` lines only; Common has no adapter dependency.

## Check results

- `dotnet restore eShopLegacyMVC.sln`: succeeded.
- `dotnet build eShopLegacyMVC.sln`: 0 warnings, 0 errors.
- `dotnet test eShopLegacyMVC.sln`: 31 passed, 0 failed, 0 skipped.
- Target conformance: all four csproj are SDK-style (`Microsoft.NET.Sdk`; `Microsoft.NET.Sdk.Web` for eShopLegacyMVC) with `TargetFramework` exactly `net10.0`. No `packages.config`, `Global.asax` or `Web.config` remain.
- Residual sweep: no `// STUB:` markers; no TODOs in `.cs`/`.cshtml`. TODO hits exist only in vendored assets under `wwwroot` (scripts and Bootstrap CSS source maps).
- Security packages: log4net 3.6.0 (>= 3.3.0); jQuery 3.7.1 and jQuery Validation 1.21.0 vendored in `eShopLegacyMVC/wwwroot/Scripts`; no Newtonsoft.Json reference; no `Microsoft.AspNet.Identity.Owin`.

## Required assessment findings (16 rules, 26 project findings)

All are fixed; there are no exceptions. Evidence from the merged head:

| Rule | Projects | Evidence |
|---|---|---|
| Project.0001 (SDK-style) | all 4 | Each csproj starts with `<Project Sdk="Microsoft.NET.Sdk">` (`.Web` for MVC); no `packages.config`. |
| Project.0002 (target framework) | all 4 | Each csproj has `<TargetFramework>net10.0</TargetFramework>`. |
| Api.0001 (binary incompatible) | Common, MVC, Test | Clean solution build, 0 errors, 0 warnings, covers all three projects. Separately, Utilities `WebHelper.cs` still uses `System.Web` through SystemWebAdapters 2.3.0 (a compatibility note, not an Api.0001 finding). |
| NuGet.0001 (incompatible packages) | MVC | `eShopLegacyMVC.csproj` references only EntityFramework 6.5.2 and log4net 3.6.0. The OWIN, Autofac, WebApi, Identity.Owin, Web.Optimization and ApplicationInsights packages are gone; jQuery 3.7.1 and jQuery.Validation 1.21.0 are vendored in `wwwroot/Scripts`. |
| NuGet.0003 (included in framework) | MVC, Test | The SDK-style `eShopLegacyMVC.csproj` and `eShopLegacyMVC.Test.csproj` list only the packages above and MSTest 4.5.3 and Moq 4.20.72. None of the 18 flagged package-reference locations remain. |
| NuGet.0004 (vulnerable packages) | MVC | log4net 3.6.0 (>= 3.3.0); jQuery 3.7.1; jQuery.Validation 1.21.0; no Newtonsoft.Json or `Microsoft.AspNet.Identity.Owin` reference. |
| Binding.0006 (manual redirects) | MVC, Test | `eShopLegacyMVC/Web.config` and `eShopLegacyMVC.Test/app.config` no longer exist (`git ls-files` shows no `Web.config` or Test `app.config`), so no manual redirects remain. |
| Feature.0001 (bundling) | MVC | `Views/Shared/_Layout.cshtml` and `_ValidationScriptsPartial.cshtml` use static `<script>`/`<link>` tags; no `System.Web.Optimization`. |
| Feature.0002 (route registration) | MVC | `Program.cs`: `MapControllers()` and `MapControllerRoute(...)`. |
| Feature.0003 (global filters) | MVC | `Program.cs`: `AddControllersWithViews(options => options.Filters.Add<GlobalExceptionFilter>())`. |
| Feature.0004 (EF initialization) | MVC | `Program.cs`: `Database.SetInitializer<CatalogDBContext>(...)`; `Models/CatalogDBConfiguration.cs` (`DbConfiguration`, applied via `[DbConfigurationType]`). |
| Feature.0005 (Identity) | MVC | `Program.cs`: `AddIdentityCore<ApplicationUser>` with an EF6 store (`Models/Identity/ApplicationUserStore.cs`). |
| Feature.0006 (Autofac) | MVC | `Program.cs`: built-in DI registrations (`AddScoped`/`AddSingleton`); no Autofac package. |
| Feature.0007 (OWIN) | MVC | `Program.cs`: `AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies()`, `UseSession()`; no Owin packages. |
| Feature.0008 (MSMQ) | MVC | `Services/ICatalogItemQueue.cs` defines `ICatalogItemQueue` and `InMemoryCatalogItemQueue`, registered in `Program.cs`; no `System.Messaging`. |
| Feature.1000 (Global.asax) | MVC | No `Global.asax*` file; startup lives in `Program.cs`. |
