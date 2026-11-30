# eShopUpgrade: .NET 10 (LTS) assessment

Target: net10.0 (confirmed decision `target-framework`). Scope: whole repository, no exclusions.

## Assessment IDs

- Subject assessment: `assessment_01M8QCVGMPZCV05NGZ583QR7VP` (task `tsk_01M8QCTPA7JQVC212K8M97YKZ6`)
- Analyzer import: `gai_01M8QCXNRZQZSWFZ3E3M1S73BH` (`assess_dotnet_projects`, net10.0, 4 projects analyzed, 0 failed)

All 4 project paths are covered. All four were picked; dependencies lie inside the set.

## Projects

| Project | Framework | Format | Packages | Depends on |
|---|---|---|---|---|
| eShopLegacy.Common | net461 | legacy, packages.config | EntityFramework 6.0.0 | none |
| eShopLegacy.Utilities | net461 | legacy, no packages.config | none | Common |
| eShopLegacyMVC | net472, ASP.NET MVC 5 | legacy, packages.config | ~55 (see below) | Common, Utilities |
| eShopLegacyMVC.Test | net472 | legacy, packages.config | Moq 4.20.72, Castle.Core 5.1.1, MSTest 2.2.10, Microsoft.AspNet.Mvc 5.2.7 and Razor/WebPages | Common, eShopLegacyMVC |

eShopLegacyMVC packages by family: ASP.NET MVC/WebApi/Razor/WebPages/Web.Optimization 5.x, OWIN and ASP.NET Identity 2.2.3, Autofac (Mvc5, WebApi2) 4.x, EntityFramework 6.2.0, Application Insights 2.9 family, log4net 2.0.8, Newtonsoft.Json 12.0.1, front-end content packages (bootstrap, jQuery, Modernizr, popper.js, Respond), and System.* polyfill packages (Memory, Buffers, Threading.*, IO.Pipelines, etc.).

## Findings (16 issues, 92 incidents, 92 story points)

Mandatory 60, Potential 27, Optional 5. By category: NuGet 54, Binding 14, Api 9, Project 8, Feature 7.

- `Project.0001` x4, `Project.0002` x4: every project needs SDK-style conversion and retargeting.
- `NuGet.0001` x20 (incompatible with net10.0; eShopLegacyMVC only): the ASP.NET MVC 5, OWIN, Identity 2 and WebApi 5 packages have no .NET 10 build.
- `NuGet.0003` x18: polyfill packages that the framework now provides (remove).
- `NuGet.0002` x11: upgrades recommended. `NuGet.0004` x5: packages with known vulnerabilities.
- `Binding.*` x14: binding redirects become unnecessary after conversion.
- `Feature.0001` x6: System.Web.Optimization bundling is unsupported. `Feature.1000`: Global.asax.cs startup must move to Program/Startup.
- `Api.0001` x1, `Api.0002` x8: binary and source incompatible APIs.

Implication: eShopLegacyMVC needs an ASP.NET MVC to ASP.NET Core port, a decision for the planning interview. Common, Utilities and Test need SDK conversion and retarget. Common's EntityFramework 6 works on net10.0 (EF6 6.5+) or may move to EF Core.

## SDK and CI pins

None found. No global.json, Directory.Build.*, Dockerfile or CI/pipeline files. No `.github` or `.azure` folder existed before this file (hidden entries at the root: only `.git`, `.gitignore`).

## Baseline (before changes)

- `dotnet build eShopLegacyMVC.sln` with the default SDK 11.0.100-rc.1 (10.0.x SDKs also installed): FAILED, 4 errors, all environmental:
  - MSB3644: .NET Framework 4.6.1 reference assemblies missing (Common, Utilities).
  - MSB4019: `Microsoft.WebApplication.targets` missing (eShopLegacyMVC).
  - Test project: packages.config packages not restored (`MSTest.TestAdapter.props`).
- Tests: not run, because the solution does not build here. The baseline test result is unavailable. Legacy projects need MSBuild with Visual Studio and the .NET Framework developer packs, or conversion first.
- The default SDK is an 11.0 RC, so the upgrade should add a global.json pinning a 10.0.x SDK.
