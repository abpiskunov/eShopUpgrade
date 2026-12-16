# Plan: assessment Stage for eShopUpgrade net10.0

## Decisions

- Destination `net10.0`, explicit in scenario configuration and the request (pinned work-item note "Upgrade decision: net10.0, whole eShopLegacyMVC.sln"); no person was asked.
- Scope: all four `eShopLegacyMVC.sln` projects; no exclusions.

## Sizing (from this Stage's investigation, art_01M9ZQ90F738E8SM42VPDH0KZJ)

`get_repository_structure(repoId rep_01M9ZQ3ETRXKMHTF9Y0T6HYF0J, platform dotnet, capacity 200)` at `40c861dd197a519ee777c4fb3de5a995e440128e`: collected, 4 projects, 0 unresolved references, one group, one list `list-1` (4 projects). No reusable coverage. Re-paged in Planning: `list-1` and `*` both return the same four keys, so the Stage's scope equals the repository scope.

## Why one step

One list, far under the assessor cap of 200, one connected reference chain. Per the scenario's assessment guidance, a single list is a one-step plan bound as a scan that the Stage does itself (scan, then synthesis). The Stage's binding was set with `assessment_bind` to `role: assessment` over the four units.

## Step 0 — Scan all four projects for net10.0 and synthesize (task, modify)

Units:

- `project:eShopUpgrade/eShopLegacy.Common/eShopLegacy.Common.csproj`
- `project:eShopUpgrade/eShopLegacy.Utilities/eShopLegacy.Utilities.csproj`
- `project:eShopUpgrade/eShopLegacyMVC/eShopLegacyMVC.csproj`
- `project:eShopUpgrade/eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj`

Follows `ref/scan.md` then `ref/synthesis.md`. Risk: unrestored packages.config projects; restore into ignored `packages/` or use `allowUnrestored` and state partial findings. Commits only the rendered assessment folder.

## Acceptance

- Completed assessment bound to `dotnet-version-upgrade` over the repository covering all four units, destination `net10.0`.
- Rendered assessment folder committed under `.github/upgrades/scenarios/dotnet-version-upgrade/`.
- Synthesis `investigation_report` accepts coverage (or names the gap), lists open decisions and a wave outline.
- No source, project, package or solution file changes.
