# eShopUpgrade -> .NET 10: completion

## Destination and scope
- Target: `net10.0` (SDK 10.0.405). All 4 projects, no exclusions: `eShopLegacy.Common`, `eShopLegacy.Utilities`, `eShopLegacyMVC`, `eShopLegacyMVC.Test`.

## Waves delivered
- Common and Utilities libraries, then MVC + Test wave: PR #52 (native ASP.NET Core rewrite, tests ported to MSTest on net10.0).
- Transitional `net461` removed from the libraries: PR #53.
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

Required assessment findings: the package rules (NuGet.0001/0003/0004) are covered by the versions above and the clean vulnerability scan; API, Binding, Feature and Project rules by the clean build, the sweep, and the SDK-style net10.0 projects.

## Identity tables
`ApplicationDbContext : IdentityDbContext<ApplicationUser>` (connection string `IdentityDBContext`); `Program.cs` calls `Database.EnsureCreated()` at startup. Tables are created if the database is empty, with no EF Core migrations.

## Exceptions and limitations
- No exceptions to the target.
- Not exercised at runtime: MSMQ publishing (needs a Windows host with MSMQ) and the `api/files` file-share path (needs the share). The home page was verified only with mock data, not a real SQL Server database.
