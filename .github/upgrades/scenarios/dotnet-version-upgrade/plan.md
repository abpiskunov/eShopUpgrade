# eShopUpgrade: upgrade to .NET 10 — WorkItem plan

Task: tsk_01M9XRVAK3TRDS11H6HCDN67ET · Repository: rep_01M9XRVAJT2241PTRD101C8B9E (eShopUpgrade, base `e2e-prompts`)

## Agreed decision

- Destination: `net10.0`. Source: explicit in the work-item request ("upgrade to .NET 10") and the scenario configuration (`target-framework: net10.0`); no confirmation needed.
- Scope: the whole eShopUpgrade repository, no exclusions. Recorded in the pinned work-item note "Agreed scope: upgrade eShopUpgrade to net10.0" and investigation report art_01M9XRWK8QPF9170Y7HAKA9ZT9.
- Behaviour must be preserved. Delivery PRs are opened for review and never merged.

## Evidence (from investigation report art_01M9XRWK8QPF9170Y7HAKA9ZT9)

- 4 projects in one reference group, 0 unresolved references (graph rev 40c861dd):
  - `eShopLegacy.Common` — .NET Framework v4.6.1
  - `eShopLegacy.Utilities` — .NET Framework v4.6.1
  - `eShopLegacyMVC` — .NET Framework v4.7.2, ASP.NET MVC 5 host
  - `eShopLegacyMVC.Test` — .NET Framework v4.7.2
- All are legacy non-SDK csproj (ToolsVersion 15.0) with `packages.config`.
- No `Directory.Build.*`, `Directory.Packages.props` or `global.json`.
- Open: whether eShopLegacyMVC needs an ASP.NET Core port strategy, which packages lack net10.0 builds, and the baseline build/test commands. These belong to the assessment and the upgrade planning Stage.

## Why two steps

Per the scenario, the WorkItem does not size the assessment or plan delivery: no delivery task exists until an assessment synthesis does. The WorkItem therefore emits exactly two Stages:

0. **Assessment Stage** (`role: assessment-stage`, phases investigating/planning/executing/validating, `assessmentBinding` role `report`, scenario `dotnet-upgrade`, `scope.repos` = this repository, units and parent unset). It sizes the assessment, runs scans and produces the rendered assessment folder `.github/upgrades/scenarios/dotnet-version-upgrade/` plus its synthesis `investigation_report`.
1. **Upgrade planning Stage** (`role: upgrade-planning`, phases investigating/planning, depends on 0). It reads the synthesis, runs one batched interview for open decisions (e.g. ASP.NET Core port strategy, incompatible packages, test expectations) and plans the waves and one final validation Stage.

The split is sequential: planning depends on the assessment's synthesis. Waves, delivery and final validation are planned by step 1, not here.

## Acceptance (whole work item)

- Every project in the repository (`eShopLegacy.Common`, `eShopLegacy.Utilities`, `eShopLegacyMVC`, `eShopLegacyMVC.Test`) targets `net10.0` (TargetFramework in each project file).
- `dotnet build eShopLegacyMVC.sln` succeeds with the .NET 10 SDK.
- `dotnet test` on the test project runs and passes, with no test removed or skipped to make it pass unless a recorded decision allows it.
- No project targets a .NET Framework version (`TargetFrameworkVersion` v4.x) or uses `packages.config` after the upgrade.
- Application behaviour is preserved: the web application starts and serves its catalog pages.
- An assessment synthesis exists before any delivery change.
