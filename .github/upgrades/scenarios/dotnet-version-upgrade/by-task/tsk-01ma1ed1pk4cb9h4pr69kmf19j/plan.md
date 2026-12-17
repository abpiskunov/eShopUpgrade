# Plan: eShopUpgrade net10.0 assessment Stage (tsk_01MA1ED1PK4CB9H4PR69KMF19J)

## Decisions carried in

- Destination **net10.0**, supplied by the request and work-item config (`target-framework`); scope all 4 projects, no exclusions (pinned note "Decision: eShopUpgrade to net10.0; assessment list").
- SDK 10.0.405 installed; nothing to install.

## Sizing (from this Stage's Investigating, art_01MA1EDY76V306WDB6ZW53WRWE)

`get_repository_structure(repoId rep_01MA1E9PP90XAXAD0AF7ASNSC3, platform dotnet, capacity 200)` at 40c861dd: 1 group, 4 projects, 0 unresolved references, one list `list-1`. No prior coverage. 4 is far below the 200-project cap: no split.

Paging `group: list-1` in Planning returned:

- `project:eShopUpgrade/eShopLegacy.Common/eShopLegacy.Common.csproj`
- `project:eShopUpgrade/eShopLegacy.Utilities/eShopLegacy.Utilities.csproj`
- `project:eShopUpgrade/eShopLegacyMVC/eShopLegacyMVC.csproj`
- `project:eShopUpgrade/eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj`

## Binding

`assessment_bind` on this Stage (subject tsk_01MA1ED1PK4CB9H4PR69KMF19J): scenario `dotnet-version-upgrade`, role `assessment`, repos `[rep_01MA1E9PP90XAXAD0AF7ASNSC3]`, the 4 units above. Done in Planning, per the scenario's one-list rule.

## Steps

One step, done by this Stage itself in Executing/Validating:

0. **Scan and synthesize the eShopUpgrade net10.0 assessment** (`deliverable: modify`, assessment binding role `assessment`, the 4 units). Scan per `ref/scan.md`, then synthesize per `ref/synthesis.md`: render and commit the assessment folder under `.github/upgrades/scenarios/dotnet-version-upgrade/`, write the synthesis `investigation_report` with required/security findings, open decisions (ASP.NET MVC→ASP.NET Core port strategy, SDK-style conversion, packages.config→PackageReference, EF6 vs EF Core, test framework/runner) and a proposed wave outline.

## Why not split

One list of 4 projects in one repository, below capacity; the scenario says one list is scanned and synthesized by the Stage itself. A separate synthesis Task would add nothing.

## Acceptance

- Assessment covers exactly the 4 projects; synthesis accepts coverage.
- Rendered assessment folder on this Stage's branch under `.github/upgrades/scenarios/dotnet-version-upgrade/`.
- Synthesis `investigation_report` with required findings, security findings, open decisions (at least the ASP.NET Core port strategy for `eShopLegacyMVC`) and a wave outline.
- No project or source file modified (`git diff --name-only origin/e2e-graph2` lists only `.github/upgrades/` paths).
