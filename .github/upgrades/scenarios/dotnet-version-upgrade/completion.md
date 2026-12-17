# eShopUpgrade: upgrade to net10.0 — completion

## Destination and scope

- Destination: **net10.0** (SDK 10.0.405).
- Scope: all 4 projects of `eShopLegacyMVC.sln`, no exclusions: `eShopLegacy.Common`, `eShopLegacy.Utilities`, `eShopLegacyMVC`, `eShopLegacyMVC.Test`.

## Waves delivered

- Wave 0: Common and Utilities on net10.0 (SDK-style, packages.config removed).
- Wave 1: eShopLegacyMVC ported in place to ASP.NET Core MVC.
- Wave 2: eShopLegacyMVC.Test on net10.0 with MSTest + Moq.
- Final validation fix: removed the two unused `using System.Web;` lines from Common models.

## Decisions

- aspnet-port-strategy: full in-place ASP.NET Core MVC port.
- ef-strategy: EF6 6.5.
- identity-di-strategy: ASP.NET Core Identity + built-in DI.
- identity-store-strategy: EF Core Identity store over the existing IdentityDb, plus `eShopLegacyMVC/Setup/IdentitySchemaUpgrade.sql`.
- test-framework: MSTest + Moq.
- library-targets: net10.0 only.
- sdk-conversion: convert_project_to_sdk_style, then review.
- messaging-strategy: MSMQ package for .NET.
- binaryformatter-strategy: System.Text.Json.
- plan-checkpoint: Proceed.
- Agreed behavior change: `GET api/files` now returns JSON.

## Exceptions

- EntityFramework 6.5.2 is retained (Common and eShopLegacyMVC) with its classic `DbConfiguration`, per ef-strategy.

## Checks (run on the code after the System.Web fix)

All commands run from the repository root with `$env:PATH` including `Q:\.copilot_work\dotnet-10.0.405`.

| Check | Command | Result |
|---|---|---|
| Project format and target | `Select-String -Path **/*.csproj -Pattern '<Project Sdk','TargetFramework'` | All 4 SDK-style, `<TargetFramework>net10.0</TargetFramework>` only |
| No packages.config | `Get-ChildItem -Recurse -File -Filter packages.config \| measure` | 0 |
| Build | `dotnet build eShopLegacyMVC.sln` | 0 warnings, 0 errors |
| Tests | `dotnet test eShopLegacyMVC.sln --no-build` | 31 passed, 0 failed, 0 skipped |
| Vulnerabilities | `dotnet list eShopLegacyMVC.sln package --vulnerable --include-transitive` | No vulnerable packages in any project |
| Package versions | `dotnet list eShopLegacyMVC.sln package` | log4net 3.6.0; EntityFramework 6.5.2 in both projects; no Newtonsoft.Json; no Microsoft.AspNet.Identity.Owin |
| Client libraries | `jquery-3.7.1.js` and `jquery.validate.js` headers under `eShopLegacyMVC/wwwroot` | jQuery 3.7.1; jQuery Validation 1.21.0 |
| Legacy references, STUB, TODO | `Get-ChildItem -Recurse -File -Include *.cs,*.cshtml,*.csproj \| ? FullName -notmatch '\\(obj\|bin)\\' \| Select-String -Pattern 'System\.Web\|Microsoft\.Owin\|\bOwin\b\|Autofac\|System\.Messaging\|BinaryFormatter\|STUB:\|TODO'` | 0 matches |
| Identity schema script | `Test-Path eShopLegacyMVC/Setup/IdentitySchemaUpgrade.sql` | present |
| Smoke test | `$env:UseMockData='true'; dotnet <bin>/eShopLegacyMVC.dll --urls http://localhost:5187`, then `Invoke-WebRequest` on each path | `/` 200, `/Catalog` 200, `/api/files` 200 `application/json` listing the brands; process stopped by PID |

## Required assessment findings (26 project/rule pairs, 16 rules)

All are resolved; none are open.

| Project | Rule(s) | Evidence |
|---|---|---|
| Common, Utilities, MVC, Test | Project.0001 (4) | All 4 `.csproj` start with `<Project Sdk=...>`; no packages.config |
| Common, Utilities, MVC, Test | Project.0002 (4) | All 4 declare only `net10.0` |
| Common, MVC, Test | Api.0001 (3) | `dotnet build eShopLegacyMVC.sln`: 0 errors, 0 warnings; no `System.Web` references in source |
| MVC | NuGet.0001 (incompatible packages) | Old packages replaced; `eShopLegacyMVC.csproj` references EntityFramework 6.5.2, log4net 3.6.0, Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.16, Microsoft.EntityFrameworkCore.SqlServer 10.0.16, MSMQ.Messaging 1.0.4, ApplicationInsights.AspNetCore 2.23.0; builds clean |
| MVC, Test | NuGet.0003 (functionality in framework reference) | Framework-provided packages dropped from the SDK-style projects; Test uses MSTest 3.11.1, Moq 4.20.72, Microsoft.NET.Test.Sdk 18.13.0; builds clean |
| MVC | NuGet.0004 (vulnerable packages) | `dotnet list ... --vulnerable --include-transitive`: none; log4net 3.6.0; jQuery 3.7.1; jQuery Validation 1.21.0; Identity.Owin absent |
| MVC, Test | Binding.0006 (redirects) | No `Web.config`/`app.config` remain, so no manual binding redirects (file search for web.config, app.config: none); SDK auto-generates redirects where needed |
| MVC | Feature.0001 (System.Web.Optimization) | No `BundleConfig`; `Views/Shared/_Layout.cshtml:8-12,55-57` link static files under `~/Content` and `~/Scripts`; `UseStaticFiles` at `Program.cs:108` |
| MVC | Feature.0002 (RouteCollection) | No `RouteConfig`; `Program.cs:109` `UseRouting`, `Program.cs:117` `MapControllerRoute` |
| MVC | Feature.0003 (GlobalFilterCollection) | No `FilterConfig`; MVC set up with `AddControllersWithViews` at `Program.cs:31`, `UseExceptionHandler("/Error")` at `Program.cs:105` |
| MVC | Feature.0004 (classic EF init) | `CatalogDbConfiguration.cs` kept (EF6 retained per ef-strategy); `Program.cs:70-72` DI registration, `Program.cs:92` `SetInitializer<CatalogDBContext>` |
| MVC | Feature.0005 (Identity) | `Program.cs:48-51` `AddDbContext<ApplicationDbContext>` and `AddIdentity<ApplicationUser, IdentityRole>`; `Setup/IdentitySchemaUpgrade.sql` |
| MVC | Feature.0006 (Autofac) | No Autofac reference; built-in DI at `Program.cs:41,45,70-72` |
| MVC | Feature.0007 (Owin) | No Owin reference or Startup class; middleware at `Program.cs:110-116` (`UseAuthentication`, `UseSession`, `RequestLoggingMiddleware`, `SessionStartMiddleware`) |
| MVC | Feature.0008 (System.Messaging) | `Controllers/CatalogController.cs:2` `using MSMQ.Messaging;` and `:83` `new MessageQueue(...)`; `MSMQ.Messaging` 1.0.4 package reference |
| MVC | Feature.1000 (Global.asax) | No `Global.asax*` file; startup in `Program.cs` (logging `:26`, services, pipeline, `app.Run()`) |
## Unverified

- LocalDB data path (smoke test used mock data).
- MSMQ queue send/receive.
- IIS hosting.

