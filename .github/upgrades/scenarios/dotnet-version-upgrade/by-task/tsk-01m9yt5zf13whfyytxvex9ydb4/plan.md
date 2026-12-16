# Plan: net10.0 assessment of eShopUpgrade (assessment Stage tsk_01M9YT5ZF13WHFYYTXVEX9YDB4)

## Decisions

- Destination net10.0, scope all 4 projects, no exclusions (explicit in the request and scenario parameter; pinned note "eShopUpgrade .NET 10 decision"). No person was asked; none needed.
- Sizing (this Stage's Investigating, art_01M9YT75N0AA1HJMPX1KX9HPXK): `get_repository_structure(repoId=rep_01M9YT1QH5V740919AQDJAEXT1, platform=dotnet, capacity=200)` gives one list `list-1` of 4 units; no prior coverage to reuse; no reason to split.
- Re-paged `list-1` in Planning with the pinned arguments: same 4 units.
- Agreed scope equals the whole repository's dotnet projects, so the binding is the list itself.

## Shape

One list, so one step bound as a scan (role `assessment`, list-1 units), done by this Stage itself in Executing/Validating: scan per `ref/scan.md`, then synthesis per `ref/synthesis.md` over its own assessment. The Stage was rebound with `assessment_bind` to role `assessment`, scenario `dotnet-version-upgrade`, repos `rep_01M9YT1QH5V740919AQDJAEXT1`, units:

- project:eShopUpgrade/eShopLegacy.Common/eShopLegacy.Common.csproj
- project:eShopUpgrade/eShopLegacy.Utilities/eShopLegacy.Utilities.csproj
- project:eShopUpgrade/eShopLegacyMVC/eShopLegacyMVC.csproj
- project:eShopUpgrade/eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj

## Step 0: net10.0 assessment of list-1 scanned and synthesized

- kind task, deliverable modify, repos rep_01M9YT1QH5V740919AQDJAEXT1, no dependencies.
- Scans: project compatibility and package upgrades for net10.0 (packages.config; check restore state, allowUnrestored if needed). No ARM64.
- Synthesis themes: SDK-style conversion, packages.config to PackageReference, System.Web/MVC to ASP.NET Core strategy for eShopLegacyMVC, test framework compatibility, wave outline Common → Utilities → MVC → MVC.Test.

## Acceptance

- Assessment for rep_01M9YT1QH5V740919AQDJAEXT1, destination net10.0, reports all 4 units complete.
- Synthesis investigation_report accepts coverage and lists blockers, open decisions and a wave outline.
- No source or project file changes; only the rendered assessment folder under `.github/upgrades/`.

## Risks

- Old-style packages.config projects may not restore in the sandbox; findings may be partial and must be reported as such.
