# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

## Table of Contents

- [Executive Summary](#executive-summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Detailed Reports](#detailed-reports)
  - [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
  - [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)
  - [Project Details](#project-details)

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 4 | All require upgrade |
| Total NuGet Packages | 62 | 29 need upgrade |
| Total Code Files | 64 |  |
| Total Code Files with Incidents | 40 |  |
| Total Lines of Code | 3853 |  |
| Total Number of Issues | 635 |  |
| Proposed Target Framework | net10.0 |  |
| Estimated LOC to modify | 539+ | at least 14.0% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Test Coverage | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [eShopLegacy.Common\eShopLegacy.Common.csproj](assessment/projects/eShopLegacy.Common.md) | net461 | 🟢 Low | 🧪 Recommended | 1 | 3 | 1 | 3+ | ClassicClassLibrary, Sdk Style = False |
| [eShopLegacy.Utilities\eShopLegacy.Utilities.csproj](assessment/projects/eShopLegacy.Utilities.md) | net461 | 🟢 Low | 🧪 Recommended | 0 | 6 | 1 | 6+ | ClassicClassLibrary, Sdk Style = False |
| [eShopLegacyMVC.Test\eShopLegacyMVC.Test.csproj](assessment/projects/eShopLegacyMVC.Test.md) | net472 | 🔴 High | — | 6 | 67 | 3 | 67+ | ClassicClassLibrary, Sdk Style = False |
| [eShopLegacyMVC\eShopLegacyMVC.csproj](assessment/projects/eShopLegacyMVC.md) | net472 | 🔴 High | 🧪 Recommended | 47 | 463 | 9 | 463+ | Wap, Sdk Style = False |

🧪 **Test Coverage** — projects risky enough to add behavior-locking tests before upgrading, to catch regressions the upgrade may introduce. Requires the **dotnet-test** plugin.

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 33 | 53.2% |
| ⚠️ Incompatible | 20 | 32.3% |
| 🔄 Upgrade Recommended | 9 | 14.5% |
| ***Total NuGet Packages*** | ***62*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 427 | High - Require code changes |
| 🟡 Source Incompatible | 110 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 2 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 2648 |  |
| ***Total APIs Analyzed*** | ***3187*** |  |

### Binding Redirect Configuration

| Severity | Count | Description |
| :--- | :---: | :--- |
| 🔴Mandatory | 6 | Must be fixed to avoid runtime failures |
| 🟡Potential | 8 | May cause issues in certain scenarios |
| ***Total Binding Issues*** | ***14*** | ***Across 4 project(s)*** |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| ASP.NET Framework (System.Web) | 458 | 85.0% | Legacy ASP.NET Framework APIs for web applications (System.Web.*) that don't exist in ASP.NET Core due to architectural differences. ASP.NET Core represents a complete redesign of the web framework. Migrate to ASP.NET Core equivalents or consider System.Web.Adapters package for compatibility. |
| Legacy Configuration System | 18 | 3.3% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |
| MSMQ & Message Queuing | 11 | 2.0% | Microsoft Message Queue (MSMQ) APIs for Windows-based message queuing that are not supported in .NET Core/.NET. MSMQ is a Windows-specific technology. Migrate to RabbitMQ, Azure Service Bus, or other modern message queues. |
| Deprecated Remoting & Serialization | 3 | 0.6% | Legacy .NET Remoting, BinaryFormatter, and related serialization APIs that are deprecated and removed for security reasons. Remoting provided distributed object communication but had significant security vulnerabilities. Migrate to gRPC, HTTP APIs, or modern serialization (System.Text.Json, protobuf). |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Web.Mvc.ActionResult | 35 | 6.5% | Binary Incompatible |
| T:System.Web.Mvc.ViewResult | 18 | 3.3% | Binary Incompatible |
| M:System.Web.Mvc.Controller.View(System.Object) | 13 | 2.4% | Binary Incompatible |
| M:System.Web.Mvc.Controller.#ctor | 12 | 2.2% | Binary Incompatible |
| T:System.Web.HttpContext | 10 | 1.9% | Source Incompatible |
| P:System.Configuration.ConfigurationManager.AppSettings | 9 | 1.7% | Source Incompatible |
| P:System.Web.Mvc.ControllerBase.ViewBag | 9 | 1.7% | Binary Incompatible |
| T:System.Configuration.ConfigurationManager | 9 | 1.7% | Source Incompatible |
| M:System.Web.Mvc.HttpPostAttribute.#ctor | 8 | 1.5% | Binary Incompatible |
| T:System.Web.HttpContextBase | 8 | 1.5% | Source Incompatible |

The table above is the top 10. See [the complete list](assessment/api-issues/most-frequent-api-issues.md) for every affected API.

## Detailed Reports

- [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
- [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)

### Project Details

- [eShopLegacy.Common\eShopLegacy.Common.csproj](assessment/projects/eShopLegacy.Common.md)
- [eShopLegacy.Utilities\eShopLegacy.Utilities.csproj](assessment/projects/eShopLegacy.Utilities.md)
- [eShopLegacyMVC.Test\eShopLegacyMVC.Test.csproj](assessment/projects/eShopLegacyMVC.Test.md)
- [eShopLegacyMVC\eShopLegacyMVC.csproj](assessment/projects/eShopLegacyMVC.md)

## Synthesis (eShopUpgrade, target net10.0 LTS)

Assessment: `assessment_01M9H8A4QA846Q347ZAG05TPWN` (scenario dotnet-upgrade, scanned at revision 0119cdd85fd5d5257644242482f1a199ef140334 with packages restored; project and source files are identical to base 40c861dd, only assessment Markdown differs). Picked projects: 4. `resolved: []` (the graph shows no related project outside the list). Coverage: 4 of 4 units assessed with complete source analysis (an earlier attempt, `assessment_01M9H82VHY71VFGDSY25RESPEA`, could not compile MVC and Test because NuGet packages were not restored; it is superseded).

Dependency graph: Common <- Utilities <- eShopLegacyMVC <- eShopLegacyMVC.Test. MVC also references Common directly, and Test references Common and MVC directly.

| Project | Current TFM | Format | Notes |
| :--- | :--- | :--- | :--- |
| eShopLegacy.Common | net461 | Legacy csproj, packages.config | EF 6.0.0; leaf of the graph; contains the BinaryFormatter use (Utilities/Serializing.cs); Low difficulty |
| eShopLegacy.Utilities | net461 | Legacy csproj | References Common; System.Web.HttpContext/HttpRequest uses; Low difficulty |
| eShopLegacyMVC | net472 | Legacy WAP csproj, packages.config, Web.config, Global.asax | ASP.NET MVC 5 / System.Web; High difficulty; 47 package issues, 463 API issues |
| eShopLegacyMVC.Test | net472 | Legacy csproj, packages.config | MSTest 2.2.10, Moq; 67 API issues (System.Web.Mvc types used by tests); High difficulty |

### Package incompatibilities (20 incompatible, 9 upgrade-recommended of 62)

- MVC / Web stack: Microsoft.AspNet.Mvc, Razor, WebPages, Web.Optimization (bundling), WebApi.Core/WebHost, Web.Infrastructure, SessionState module (in-framework or removed; replace with ASP.NET Core equivalents).
- Identity / OWIN: Microsoft.AspNet.Identity.Core/EntityFramework/Owin, Microsoft.Owin, Owin.Host.SystemWeb, Owin.Security(.Cookies/.OAuth) (Cookies and JwtBearer authentication replace the last two).
- DI: Autofac.Mvc5 and Autofac.WebApi2 are incompatible; Autofac 4.9.1 core is compatible.
- Telemetry: ApplicationInsights.Web, Agent.Intercept, AspNet.TelemetryCorrelation (replace with Microsoft.ApplicationInsights.AspNetCore).
- Compiler packages: Microsoft.CodeDom.Providers.DotNetCompilerPlatform and Microsoft.Net.Compilers are not needed on SDK-style.
- Others: Antlr 3.5 (replace with Antlr4), log4net 2.0.8 (to 3.x), jQuery and jQuery.Validation (version bumps), Newtonsoft.Json 12.0.1 (to 13.x), EntityFramework 6.0.0/6.2.0 (to 6.5.x, which supports .NET Core), System.* backport packages (drop or take 10.0.x).

### API incompatibilities (427 binary, 110 source incompatible)

- System.Web (about 458 issues, 85%): System.Web.Mvc ActionResult/ViewResult/Controller/ViewBag/HttpPost, HttpContext(Base), HttpRequest. No direct ASP.NET Core equivalent.
- Web.config, Global.asax, App_Start bundling/routing/filters: replaced by Program.cs, appsettings.json, middleware and the ASP.NET Core bundling/static-asset story. System.Configuration.ConfigurationManager (18 issues) can bridge interim.
- Legacy MSMQ / System.Messaging (11 issues): not supported on .NET; needs a replacement or removal decision.
- BinaryFormatter (Common's Utilities/Serializing.cs and CatalogController): removed in modern .NET.
- Binding redirects (14 findings): obsolete on .NET. SDK-style conversion alone does not remove .NET Framework binding redirects; they go on retarget.

### Port decisions for the upgrade planning interview

1. MVC 5 to ASP.NET Core: in-place port or new project (optionally incremental via System.Web.Adapters).
2. EF6 on .NET (EF 6.5.x) vs migrating to EF Core.
3. ASP.NET Identity 2.x to ASP.NET Core Identity (schema/password-hash compatibility).
4. Autofac (Autofac.Extensions.DependencyInjection) vs built-in DI.
5. Replacement for BinaryFormatter and MSMQ use.

Also required: SDK-style/PackageReference conversion for all four projects (do it on the current TFM first), and an MSTest upgrade (2.2.10 to MSTest 3.x/4.x) with Moq/Castle retained.

### Suggested dependency-first waves

1. eShopLegacy.Common: SDK-style conversion, retarget (multi-target or net10.0), EF update, BinaryFormatter replacement.
2. eShopLegacy.Utilities: SDK-style, retarget, replace System.Web uses.
3. eShopLegacyMVC: web host port (decisions above); the largest wave.
4. eShopLegacyMVC.Test: SDK-style, MSTest upgrade, retarget after the MVC host.
