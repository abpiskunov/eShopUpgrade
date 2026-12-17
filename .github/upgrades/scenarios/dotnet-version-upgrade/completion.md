# eShopUpgrade -> .NET 10: completion

## Destination and scope
- Target: `net10.0` (SDK 10.0.405). All 4 projects, no exclusions: `eShopLegacy.Common`, `eShopLegacy.Utilities`, `eShopLegacyMVC`, `eShopLegacyMVC.Test`.

## Waves delivered
- Common wave: PR #50. Utilities wave: PR #51.
- MVC + Test wave: PR #52 (native ASP.NET Core rewrite, tests ported to MSTest on net10.0).
- Consolidation, transitional `net461` removed from the libraries: PR #53.
- Residual `using System.Web;` removal in `eShopLegacy.Common`: PR #54.

## Decisions honored
- In-place rewrite to native ASP.NET Core; EntityFramework 6.5.2 for catalog data; ASP.NET Core Identity with EF Core SqlServer stores (10.0.16); WebHelper refactored so Utilities stays framework-neutral; MSMQ via `MSMQ.Messaging` 1.0.4 (Windows only); MSTest 4.5.3 + Moq; `BinaryFormatter` replaced by System.Text.Json (`api/files` returns JSON).

## Checks (default branch, at cf2e273)
| Check | Command | Result |
|---|---|---|
| Target conformance | `git grep TargetFramework -- '*.csproj'` | 4 SDK-style projects, all `net10.0`; no `net461`/`net472`/`TargetFrameworkVersion`; no `packages.config` |
| Build | `dotnet build eShopLegacyMVC.sln` | 0 warnings, 0 errors |
| Tests | `dotnet test eShopLegacyMVC.sln` | 33 passed, 0 failed, 0 skipped |
| Vulnerabilities | `dotnet list eShopLegacyMVC.sln package --vulnerable --include-transitive` | none in all 4 projects |
| Packages | `dotnet list ... package` | log4net 3.6.0, Newtonsoft.Json 13.0.3, no `Microsoft.AspNet.Identity.Owin`; jQuery 3.7.1 and jQuery Validation 1.21.0 served from `wwwroot/Scripts` |
| Source sweep | `git grep` for `System.Web`, `HttpContext.Current`, `BinaryFormatter`, OWIN, `Global.asax`, `RouteCollection`, `GlobalFilterCollection`, `System.Web.Optimization`, `STUB:`, `TODO` | no matches in code (only prose in comments) |
| Startup | `UseMockData=true`, run on 127.0.0.1, GET `/` | HTTP 200 |

## Required assessment findings (16 rules, 26 findings), rule by rule
| Rule | Disposition and evidence |
|---|---|
| Project.0001 | Resolved: all 4 csproj are SDK-style; no `packages.config` in `git ls-files`. |
| Project.0002 | Resolved: all 4 are `net10.0` (`git grep TargetFramework`). |
| Api.0001 | Resolved: clean build of the solution on net10.0, 0 errors/0 warnings; `BinaryFormatter` and `System.Web` absent from source. |
| NuGet.0001 (incompatible package) | Resolved: old packages removed from `eShopLegacyMVC.csproj`; replaced by EntityFramework 6.5.2, Microsoft.AspNetCore.Identity.EntityFrameworkCore and EF Core SqlServer 10.0.16, MSMQ.Messaging 1.0.4, ApplicationInsights.AspNetCore 3.2.0; test project uses MSTest 4.5.3 + Moq (`dotnet list package`). |
| NuGet.0003 (in framework) | Resolved: no `packages.config`; the MVC and Test project files reference only the packages listed above plus project references to Common (and Utilities for MVC); framework-supplied packages are no longer referenced. |
| NuGet.0004 (vulnerable) | Resolved: log4net 3.6.0, Newtonsoft.Json 13.0.3, jQuery 3.7.1; `dotnet list package --vulnerable --include-transitive` reports none. |
| Binding.0006 (redirects) | Resolved: `eShopLegacyMVC/Web.config` and `eShopLegacyMVC.Test/app.config` are removed (not in `git ls-files`), so no manual `bindingRedirect` remains; SDK auto-generates them. |
| Feature.0001 (bundling) | Resolved: `System.Web.Optimization` gone; `Views/Shared/_Layout.cshtml` references static scripts under `wwwroot/Scripts` directly. |
| Feature.0002 (RouteCollection) | Resolved: `app.MapControllerRoute` in `Program.cs`. |
| Feature.0003 (GlobalFilterCollection) | Resolved: no `GlobalFilterCollection`; MVC filters/error handling via `AddControllersWithViews` and `UseExceptionHandler("/Error")` in `Program.cs`. |
| Feature.0004 (EF initialization) | Resolved: `Database.SetInitializer<CatalogDBContext>` set at startup in `Program.cs` (EF6 kept per decision). |
| Feature.0005 (Identity) | Resolved: `AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>()` in `Program.cs`; `Microsoft.AspNet.Identity.Owin` absent. |
| Feature.0006 (Autofac) | Resolved: no Autofac reference; services registered via `AddApplicationServices` in the ASP.NET Core container. |
| Feature.0007 (OWIN) | Resolved: no OWIN in source; `UseAuthentication`/`UseAuthorization` middleware in `Program.cs`. |
| Feature.0008 (System.Messaging) | Resolved: `using MSMQ.Messaging;` and `MessageQueue` in `Controllers/CatalogController.cs:8,82`. |
| Feature.1000 (Global.asax) | Resolved: no `Global.asax`; startup in `Program.cs`. |

No required finding is an exception.

## Identity tables
`ApplicationDbContext : IdentityDbContext<ApplicationUser>` (connection string `IdentityDBContext`); `Program.cs` calls `Database.EnsureCreated()` at startup. Tables are created if the database is empty, with no EF Core migrations.

## Exceptions and limitations
- No exceptions to the target.
- Not exercised at runtime: MSMQ publishing (needs a Windows host with MSMQ) and the file-share access used by `DocumentsController` (`DocumentsController.cs:21-45` via `FileService.cs:37-65`; needs the share). A manual check on a host with the share should exercise the Documents pages. `api/files` (`FilesController.cs:19-29`) reads catalog brands, not the share; with mock data it returned HTTP 200 and a JSON array of five brands. The home page was verified only with mock data, not a real SQL Server database.
