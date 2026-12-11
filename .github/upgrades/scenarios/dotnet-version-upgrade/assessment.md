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
| Total Code Files with Incidents | 15 |  |
| Total Lines of Code | 3853 |  |
| Total Number of Issues | 92 |  |
| Proposed Target Framework | net10.0 |  |
| Estimated LOC to modify | 9+ | at least 0.2% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Test Coverage | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [eShopLegacy.Common\eShopLegacy.Common.csproj](assessment/projects/eShopLegacy.Common.md) | net461 | 🟢 Low | 🧪 Recommended | 1 | 3 | 1 | 3+ | ClassicClassLibrary, Sdk Style = False |
| [eShopLegacy.Utilities\eShopLegacy.Utilities.csproj](assessment/projects/eShopLegacy.Utilities.md) | net461 | 🟢 Low | 🧪 Recommended | 0 | 6 | 1 | 6+ | ClassicClassLibrary, Sdk Style = False |
| [eShopLegacyMVC.Test\eShopLegacyMVC.Test.csproj](assessment/projects/eShopLegacyMVC.Test.md) | net472 | 🟢 Low | — | 6 | 0 | 3 |  | ClassicClassLibrary, Sdk Style = False |
| [eShopLegacyMVC\eShopLegacyMVC.csproj](assessment/projects/eShopLegacyMVC.md) | net472 | 🔴 High | 🧪 Recommended | 47 | 0 | 9 |  | Wap, Sdk Style = False |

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
| 🔴 Binary Incompatible | 1 | High - Require code changes |
| 🟡 Source Incompatible | 8 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 778 |  |
| ***Total APIs Analyzed*** | ***787*** |  |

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
| ASP.NET Framework (System.Web) | 6 | 66.7% | Legacy ASP.NET Framework APIs for web applications (System.Web.*) that don't exist in ASP.NET Core due to architectural differences. ASP.NET Core represents a complete redesign of the web framework. Migrate to ASP.NET Core equivalents or consider System.Web.Adapters package for compatibility. |
| Deprecated Remoting & Serialization | 3 | 33.3% | Legacy .NET Remoting, BinaryFormatter, and related serialization APIs that are deprecated and removed for security reasons. Remoting provided distributed object communication but had significant security vulnerabilities. Migrate to gRPC, HTTP APIs, or modern serialization (System.Text.Json, protobuf). |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Runtime.Serialization.Formatters.Binary.BinaryFormatter | 2 | 22.2% | Source Incompatible |
| T:System.Web.HttpContext | 2 | 22.2% | Source Incompatible |
| M:System.Runtime.Serialization.Formatters.Binary.BinaryFormatter.UnsafeDeserialize(System.IO.Stream,System.Runtime.Remoting.Messaging.HeaderHandler) | 1 | 11.1% | Binary Incompatible |
| P:System.Web.HttpContext.Current | 1 | 11.1% | Source Incompatible |
| P:System.Web.HttpContext.Request | 1 | 11.1% | Source Incompatible |
| P:System.Web.HttpRequest.UserAgent | 1 | 11.1% | Source Incompatible |
| T:System.Web.HttpRequest | 1 | 11.1% | Source Incompatible |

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

Assessment: `assessment_01M9H82VHY71VFGDSY25RESPEA` (scenario dotnet-upgrade, revision 40c861dd). Picked projects: 4. `resolved: []` (no related project outside the list). Coverage: 4 of 4 units observed.

| Project | Current TFM | Format | Notes |
| :--- | :--- | :--- | :--- |
| eShopLegacy.Common | net461 | Legacy csproj, packages.config | EF 6.0.0; source-incompatible APIs; leaf of the graph |
| eShopLegacy.Utilities | net461 | Legacy csproj | References Common; 6 API issues (System.Web.HttpContext/HttpRequest, BinaryFormatter) |
| eShopLegacyMVC | net472 | Legacy WAP csproj, packages.config, Web.config, Global.asax | ASP.NET MVC 5 / System.Web; references Common and Utilities; difficulty High, 47 package issues |
| eShopLegacyMVC.Test | net472 | Legacy csproj, packages.config | MSTest 2.2.10, Moq; references eShopLegacyMVC |

Code analysis could not compile eShopLegacyMVC and eShopLegacyMVC.Test, so code-based findings for them are partial and not evidence of absence.

### Package incompatibilities (no net10.0 asset or successor needed)

- MVC / Web stack: Microsoft.AspNet.Mvc, Razor, WebPages, Web.Optimization (bundling), WebApi.Core/WebHost, Web.Infrastructure, SessionState module (in-framework or removed; replace with ASP.NET Core equivalents).
- Identity / OWIN: Microsoft.AspNet.Identity.Core/EntityFramework/Owin, Microsoft.Owin, Owin.Host.SystemWeb, Owin.Security(.Cookies/.OAuth) (Cookies and JwtBearer authentication replace the last two).
- DI: Autofac.Mvc5 and Autofac.WebApi2 are incompatible; Autofac 4.9.1 core is compatible.
- Telemetry: ApplicationInsights.Web, Agent.Intercept, AspNet.TelemetryCorrelation (replace with Microsoft.ApplicationInsights.AspNetCore).
- Others: Antlr 3.5 (replace with Antlr4), log4net 2.0.8 (to 3.x), jQuery and jQuery.Validation (version bumps), Newtonsoft.Json 12.0.1 (to 13.x), EntityFramework 6.0.0/6.2.0 (to 6.5.x, which supports .NET Core), System.* backport packages (drop or take 10.0.x).

### API incompatibilities

- System.Web: HttpContext.Current, HttpRequest.UserAgent (Utilities and MVC).
- ASP.NET MVC 5 types, Web.config, Global.asax, App_Start bundling/routing/filters: no direct ASP.NET Core equivalent.
- BinaryFormatter (including UnsafeDeserialize, binary incompatible): removed in modern .NET.
- Binding redirects (14 findings): obsolete after SDK-style conversion.

### Port decisions for the upgrade planning interview

1. MVC 5 to ASP.NET Core: in-place port or new project (optionally incremental via System.Web.Adapters).
2. EF6 on .NET (EF 6.5.x) vs migrating to EF Core.
3. ASP.NET Identity 2.x to ASP.NET Core Identity (schema/password-hash compatibility).
4. Autofac (Autofac.Extensions.DependencyInjection) vs built-in DI.
5. Replacement for BinaryFormatter use.

Also required: SDK-style/PackageReference conversion for all four projects (do it on the current TFM first), and an MSTest upgrade (2.2.10 to MSTest 3.x/4.x) with Moq/Castle retained.

### Suggested dependency-first waves

1. eShopLegacy.Common: SDK-style conversion, retarget (multi-target or net10.0), EF update.
2. eShopLegacy.Utilities: SDK-style, retarget, replace System.Web and BinaryFormatter uses.
3. eShopLegacyMVC: web host port (decisions above); the largest wave.
4. eShopLegacyMVC.Test: SDK-style, MSTest upgrade, retarget after the MVC host.
