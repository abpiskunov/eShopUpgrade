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
| [eShopLegacyMVC.Test\eShopLegacyMVC.Test.csproj](assessment/projects/eShopLegacyMVC.Test.md) | net472 | 🟢 Low | — | 6 | 0 (partial) | 3 |  | ClassicClassLibrary, Sdk Style = False |
| [eShopLegacyMVC\eShopLegacyMVC.csproj](assessment/projects/eShopLegacyMVC.md) | net472 | 🔴 High | 🧪 Recommended | 47 | 0 (partial) | 9 |  | Wap, Sdk Style = False |

> **Partial analysis:** code analysis could not compile eShopLegacyMVC and eShopLegacyMVC.Test, so their source/API findings are incomplete. "0" API issues for them means none were detected, not none exist. The web app certainly has System.Web gaps (for example `HttpRequest.RawUrl` in `Global.asax.cs`). Package, project-format and binding findings are complete. Re-scan after SDK-style conversion. The API totals below are observations across all four projects, including the partial results: 787 = Common 196 + Utilities 9 + eShopLegacyMVC 441 (partial) + eShopLegacyMVC.Test 141 (partial). All 9 detected API issues (1 binary + 8 source incompatible) come from Common and Utilities; the 582 observations from the two partial projects were all reported compatible.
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
| ***Total APIs Analyzed*** | ***787*** | All 4 projects; MVC and MVC.Test partial |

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

The table above is the top 10. See [the complete list](assessment/api-issues/most-frequent-api-issues.md) for every API detected. It is not exhaustive: eShopLegacyMVC and eShopLegacyMVC.Test were only partially code-analyzed (see the partial-analysis note above).

## Detailed Reports

- [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
- [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)

### Project Details

- [eShopLegacy.Common\eShopLegacy.Common.csproj](assessment/projects/eShopLegacy.Common.md)
- [eShopLegacy.Utilities\eShopLegacy.Utilities.csproj](assessment/projects/eShopLegacy.Utilities.md)
- [eShopLegacyMVC.Test\eShopLegacyMVC.Test.csproj](assessment/projects/eShopLegacyMVC.Test.md)
- [eShopLegacyMVC\eShopLegacyMVC.csproj](assessment/projects/eShopLegacyMVC.md)


