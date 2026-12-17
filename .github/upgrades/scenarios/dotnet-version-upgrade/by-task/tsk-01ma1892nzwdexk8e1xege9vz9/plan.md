# Plan: assessment Stage tsk_01MA1892NZWDEXK8E1XEGE9VZ9 (eShopUpgrade -> net10.0)

## Decision record

- Target `net10.0`: explicit in scenario config and work-item intent (pinned note
  "Work-item decision: eShopUpgrade -> net10.0"). No person was asked; none needed.
- Scope: whole repository `rep_01MA1857TYSKMJEW9DDMV9BMHG`, 4 projects, no exclusions.

## Evidence

- Sizing (Investigating report `art_01MA18A2BCMFVHW24037PN19DQ`, pinned note "Assessment
  sizing"): `get_repository_structure` repoId `rep_01MA1857TYSKMJEW9DDMV9BMHG`, platform
  `dotnet`, capacity 200 -> collected at 40c861dd, 4 projects, 1 group, 0 unresolved
  references, one proposed list `list-1` of 4.
- Paging `group=list-1` with the same arguments returned these units:
  - `project:eShopUpgrade/eShopLegacy.Common/eShopLegacy.Common.csproj`
  - `project:eShopUpgrade/eShopLegacy.Utilities/eShopLegacy.Utilities.csproj`
  - `project:eShopUpgrade/eShopLegacyMVC/eShopLegacyMVC.csproj`
  - `project:eShopUpgrade/eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj`
- `assessment_query query=projects`: no assessment exists; nothing reused or excluded.

## Strategy

One list, so a one-step plan: this Stage runs the scan itself (per `ref/scan.md`) and then
the synthesis over its own assessment (per `ref/synthesis.md`). No split: 4 projects are far
below the `assess_projects` cap of 200, and the scenario forbids nested coordinators over an
unchanged scope. The Stage's binding was set with `assessment_bind` to role `assessment`
over the four units above (scope is the whole repository, so no narrowing beyond the list).

## Step 0: Scan all 4 projects for net10.0, render, and synthesize

- kind: task, role: scan, deliverable: modify, depends on: none
- suggestedPhasePlan: executing, validating
- assessmentBinding: scenario `dotnet-version-upgrade`, repos
  `rep_01MA1857TYSKMJEW9DDMV9BMHG`, units the four above, role `assessment`
- Known risk: packages.config projects may be unrestored; `assess_projects` needs a
  restore or `allowUnrestored` with partial code coverage stated.

## Acceptance criteria

- All four projects are assessed at `net10.0` with complete coverage; none dropped.
- The rendered assessment folder is committed in the repository.
- The synthesis `investigation_report` accepts coverage, lists required findings
  (including security) per project, open decisions with evidence, and a wave outline.
- No source, project or configuration file changes.
