# Upgrade plan: eShopUpgrade to net10.0 (waves and final validation)

Planning node: tsk_01M9YT5ZF13WHFYYTXVEX9YDB5 (upgrade planning Stage). Repository rep_01M9YT1QH5V740919AQDJAEXT1 (eShopUpgrade), base `e2e-assess1` at 40c861dd.

## Destination and scope

- Target **net10.0**, explicit in the work-item request and scenario parameter (pinned note not_01M9YT2VH404ER4PP7CKNAFGQZ). Not re-asked.
- Scope: all four projects, no exclusions: eShopLegacy.Common (net461), eShopLegacy.Utilities (net461), eShopLegacyMVC (ASP.NET MVC 5 / Web API 2, net472), eShopLegacyMVC.Test (MSTest, net472). All old-style csproj; packages.config in Common, MVC, Test.
- References: Utilities→Common; MVC→Common, Utilities; Test→Common, MVC.

## Evidence

- Assessment assessment_01M9YT9G6DFWC4HK6GFWV83ER5 (synthesis art_01M9YTK9KYV83Z94NJP3ZJ6CP8 on tsk_01M9YT5ZF13WHFYYTXVEX9YDB4): coverage accepted, 45 findings (26 required), 454 places. Required per project: MVC 16, Test 5, Common 3, Utilities 2.
- Security (NuGet.0004, all in eShopLegacyMVC.csproj): jQuery 3.3.1→3.7.1, jQuery.Validation 1.17.0→1.21.0, Newtonsoft.Json 12.0.1→≥13.0.1, log4net 2.0.8→≥3.3.0, Microsoft.AspNet.Identity.Owin 2.2.3 (no supported version).
- Common: `Utilities/Serializing.cs` BinaryFormatter (Api.0001 line 21), sole caller `eShopLegacyMVC/Controllers/WebApi/FilesController.cs` (GET api/files).
- Utilities: `WebHelper.cs` uses `HttpContext.Current` (System.Web), consumed by `Views/Shared/_Layout.cshtml`.
- MVC: MSMQ in `Controllers/CatalogController.cs` (XmlMessageFormatter, label "New catalog item"); Identity 2 on OWIN (`App_Start/Startup.Auth.cs`, `IdentityConfig.cs`, `Models/IdentityModels.cs`, IdentityDb); EF6 6.2.0 with `Database.SetInitializer` in Global.asax.cs; Autofac `Modules/ApplicationModule.cs`; App Insights config-only (no TelemetryClient in code); impersonation in `Services/FileService.cs`.
- No CI pipeline files, no global.json, Directory.Build.* or Directory.Packages.props tracked.

## Interview (asked once, answered by the user)

| Key | Answer |
|---|---|
| aspnet-port-strategy | In-place port to ASP.NET Core MVC on net10.0 |
| common-utilities-tfm | Multi-target net472;net10.0 in the library wave, drop net472 in a consolidation wave |
| binaryformatter-replacement | Replace with System.Text.Json (GET api/files returns JSON) |
| msmq-replacement | MSMQ.Messaging package behind a small interface |
| auth-identity-migration | ASP.NET Core Identity on EF Core mapped to existing IdentityDb tables |
| catalog-data-access | Keep EF6 (latest 6.5.x), configuration moved to code |
| mstest-upgrade | Latest stable MSTest with Microsoft.NET.Test.Sdk |
| telemetry | Microsoft.ApplicationInsights.AspNetCore |
| plan-checkpoint | Proceed |

Planner defaults not asked (the required rule names the replacement): native ASP.NET Core DI for Autofac (Feature.0006), static wwwroot files for bundling (Feature.0001), `WindowsIdentity.RunImpersonated` for FileService, ASP.NET Core session for session demo.

## Waves

Deviation from the synthesis outline: the synthesis proposed separate waves for eShopLegacyMVC and eShopLegacyMVC.Test. They are one wave here because the test project references the web project; a net472 test project cannot reference a net10.0 web project, so neither half would be independently green. The wave splits into delivery Tasks itself.

| # | Step | Scope | Depends on |
|---|---|---|---|
| 0 | Wave 1: libraries SDK-style, net472;net10.0, BinaryFormatter→System.Text.Json, EF 6.5.x | eShopLegacy.Common, eShopLegacy.Utilities, any new shared build files | — |
| 1 | Wave 2: eShopLegacyMVC in-place ASP.NET Core port + eShopLegacyMVC.Test on net10.0 | eShopLegacyMVC, eShopLegacyMVC.Test | 0 |
| 2 | Wave 3: consolidation, libraries net10.0 only | eShopLegacy.Common, eShopLegacy.Utilities | 0, 1 |
| 3 | Final validation | whole repository | 0, 1, 2 |

Why these splits: Wave 1 is independently verifiable (solution still builds thanks to multi-targeting) and owns the shared library code both consumers compile against; Wave 2 needs Wave 1's net10.0 library targets; Wave 3 can only drop net472 after every consumer is on net10.0; final validation proves the combined result.

Validation commands (after Wave 2): `dotnet build eShopLegacyMVC.sln`; `dotnet test eShopLegacyMVC.sln`. Before Wave 2 the legacy web and test projects need Visual Studio `msbuild.exe` with WebApplication targets and packages.config restore.

## Acceptance (this node)

See the plan artifact's acceptanceCriteria: all four projects SDK-style on net10.0 only; no packages.config; solution builds with 0 errors; tests pass with none removed; required and security findings resolved; interview decisions implemented; app runs with UseMockData=true and routes respond; this planning Stage itself changed no source or project file.
