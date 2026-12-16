# eShopUpgrade: upgrade to .NET 10 — WorkItem plan

## Decision

- Destination: **net10.0**, explicit in the work-item request and the scenario parameter `target-framework`; no confirmation needed.
- Scope: all four projects in eShopUpgrade, no exclusions (approval source: the work-item request; pinned note "eShopUpgrade .NET 10 decision").
- Delivery: pull requests are opened for review and not merged.

## Evidence (investigation report art_01M9YT31QQK8A7Z565AWRCW0A9)

| Project | Current framework | Style | References |
|---|---|---|---|
| eShopLegacy.Common | .NET Framework 4.6.1 | old-style csproj, packages.config | — |
| eShopLegacy.Utilities | .NET Framework 4.6.1 | old-style csproj, packages.config | Common |
| eShopLegacyMVC (ASP.NET MVC web app) | .NET Framework 4.7.2 | old-style csproj, packages.config | Common, Utilities |
| eShopLegacyMVC.Test | .NET Framework 4.7.2 | old-style csproj, packages.config | Common, MVC |

One reference group of 4 projects, 0 unresolved references. No Directory.Build.*, Directory.Packages.props or global.json. No assessment exists yet, so package and API/System.Web impact are unknown.

## Shape

The dotnet-version-upgrade scenario fixes the WorkItem's plan at two steps: no delivery step may exist before an assessment synthesis does, and waves are planned by the upgrade planning Stage from that synthesis.

0. **Assessment Stage** (`stage`, role `assessment-stage`, phases investigating/planning/executing/validating, assessmentBinding role `report`, scope.repos = this repository, units unset). Sizes, scans and synthesizes the net10.0 assessment of all four projects. Brief: `files/tasks/assessment-stage.md` in the session folder.
1. **Upgrade planning Stage** (`stage`, role `upgrade-planning`, phases investigating/planning, depends on 0). Reads the assessment, runs one interview (port strategy, packages, tests, plan checkpoint) and plans waves plus one final validation Stage. Brief: `files/tasks/upgrade-planning-stage.md`.

Split reason: the assessment and the wave planning are different scopes with a hard ordering (planning needs the synthesis), as the scenario's tree prescribes.

## Acceptance (whole work item)

- Every one of eShopLegacy.Common, eShopLegacy.Utilities, eShopLegacyMVC and eShopLegacyMVC.Test is SDK-style and targets net10.0.
- `dotnet build eShopLegacyMVC.sln` succeeds with no errors on the .NET 10 SDK.
- `dotnet test` of eShopLegacyMVC.Test runs and passes.
- Application behaviour is preserved: existing tests that passed before the upgrade still pass.
- Delivery pull requests are open for review and none is merged by the work item.
