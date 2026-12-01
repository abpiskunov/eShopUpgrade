# Spec: Upgrade eShopUpgrade to .NET 10 (LTS)

Task: `tsk_01M8RW8MXHY69CTMZ7CCTDVVH1` (repository `abpiskunov/eShopUpgrade`, base `main`).

## Decision

- Target framework: **.NET 10 (LTS)**, TFM `net10.0`. Source: user, `ask_user` key `target-framework`.
- Scope: all four projects in `eShopLegacyMVC.sln`. No exclusions.

## Current state (read from the repository)

| Project | Current TFM | Format | Packages | Notes |
|---|---|---|---|---|
| `eShopLegacy.Common` | net461 (`v4.6.1`) | legacy, non-SDK | `packages.config` (EntityFramework 6.0.0) | `App.config` |
| `eShopLegacy.Utilities` | net461 (`v4.6.1`) | legacy, non-SDK | none | references Common |
| `eShopLegacyMVC` | net472 (`v4.7.2`) | legacy web application | `packages.config` (ASP.NET MVC 5.2.7, Web API 5.2.7, OWIN/Identity 2.x, Autofac 4.9 + Mvc5/WebApi2, EF 6.2, log4net 2.0.8, Application Insights 2.9, Web.Optimization) | `Global.asax`, `Web.config` + transforms, `Views/Web.config`, `ApplicationInsights.config`, `log4Net.xml` |
| `eShopLegacyMVC.Test` | net472 (`v4.7.2`) | legacy, non-SDK | `packages.config` (MSTest 2.2.10, Moq 4.20.72, Castle.Core, MVC 5.2.7, EF 6.2) | references Common and eShopLegacyMVC |

No `global.json`, CI pipeline, Dockerfile, or `Directory.Build.*` file is present.

## Shape of the work

The scenario sets the order: assess first, then plan. The investigation sized the assessment as one scan Task over all four project paths, and that Task also writes the synthesis. An upgrade planning Stage comes next. It runs the interview, which covers the ASP.NET MVC 5 to ASP.NET Core port strategy, the EF6 data-access strategy, the System.Web-dependent packages and a plan checkpoint, because a .NET Framework ASP.NET host is in scope. It then plans the delivery waves and a final validation Stage. This spec does not choose the port strategy. The interview owns that decision.

Known risks for the interview:

- `Web.config` holds `NewItemQueuePath`, an MSMQ `FormatName`. `System.Messaging` does not exist on .NET 10.
- `files:*` settings point at a UNC share and carry service-account impersonation settings.
- The app uses OWIN cookie auth with ASP.NET Identity 2 on EF6.
- The app uses Autofac MVC5/WebApi2 integration and bundling through `System.Web.Optimization`.

## Acceptance criteria

1. **Assessment exists and covers the scope.** One dotnet-upgrade assessment is bound to this task's scan child, and its synthesis covers all four project paths. An assessment document is checked in under `.github/upgrades/scenarios/dotnet-version-upgrade/`. Check this with `assessment_get` and with the file on disk.
2. **Baseline recorded.** Before any project file changes, a checked-in document records the result of building `eShopLegacyMVC.sln` and running `eShopLegacyMVC.Test` on the original frameworks: pass, fail and skip counts, or the exact reason the baseline could not be produced, such as no .NET Framework MSBuild or targeting pack on the machine.
3. **Interview decisions recorded.** The planning Stage's spec records every open decision, its answer and the evidence behind it. That includes the ASP.NET MVC to ASP.NET Core strategy and how `plan-checkpoint` was answered.
4. **All projects target net10.0.** Each of the four `.csproj` files is SDK-style (`<Project Sdk="...">`) and has `<TargetFramework>net10.0</TargetFramework>`. `git grep -nE "TargetFrameworkVersion|net4[0-9]{1,2}|netcoreapp|net[5-9]\.0" -- "*.csproj" "*.props" "*.targets"` returns nothing.
5. **No legacy packaging.** No `packages.config` file remains, `git ls-files "*packages.config"` is empty, and no `.csproj` contains a `<HintPath>` into `..\packages\`. Every package is a `PackageReference` whose version supports `net10.0`.
6. **No System.Web dependency.** No project references `System.Web`, `System.Web.Mvc`, `Microsoft.AspNet.*`, `Microsoft.Owin*`, `Owin` or `Microsoft.Web.Infrastructure`. `git grep -nE "using System\.Web|Microsoft\.Owin" -- "*.cs"` returns nothing. This holds unless the user explicitly chose, in the interview, a strategy that keeps a System.Web interop component. In that case the exception is listed in the planning spec.
7. **Clean restore and build.** In a fresh clone, `dotnet restore eShopLegacyMVC.sln` and `dotnet build eShopLegacyMVC.sln -c Release` succeed with 0 errors on the .NET 10 SDK. Every new warning that remains, such as an obsolete API or a NU1901-NU1904 vulnerable package, is listed in the validation report with a justification.
8. **Tests pass with no regressions.** `dotnet test eShopLegacyMVC.sln` runs on `net10.0`, and no baseline test that passed now fails. Tests that were rewritten because their target APIs changed (MVC 5 to ASP.NET Core) map one-to-one, or are justified, in the validation report. The test count is not lower than the baseline unless the report justifies each removal.
9. **Application runs.** `dotnet run --project eShopLegacyMVC` starts the host on .NET 10. Smoke test: an HTTP GET to `/` returns 200 and renders the catalog list, and the catalog details, create, edit and delete pages return 200 for an existing item. The smoke test may override `UseMockData=true` (today it is `false` in `Web.config`) to avoid LocalDB. If it uses a database instead, the report names it. Results are recorded in the validation report.
10. **Configuration migrated.** Every setting the app reads from `Web.config` (`appSettings`, `connectionStrings`) is available through the .NET configuration system, either `appsettings.json` or an equivalent, and the app reads it from there. Logging (log4net or its replacement) and Application Insights, or their replacements, are either set up and working on .NET 10 or removed with a recorded decision.
11. **SDK pinning consistent.** If a `global.json` is added, it pins a 10.0.x SDK with a `rollForward` policy. No file in the repository pins an older SDK or runtime: no CI file, Dockerfile or script references `net4x`, `netcoreapp`, `net5.0`-`net9.0`, or an SDK below 10.
12. **Solution consistent.** `eShopLegacyMVC.sln` still contains exactly the four in-scope projects, or a documented replacement set agreed in the interview, and `dotnet sln list` matches the `.csproj` files on disk.

## Out of scope

- NuGetGallery, which its own task handles.
- Functional changes beyond what the framework move forces.
