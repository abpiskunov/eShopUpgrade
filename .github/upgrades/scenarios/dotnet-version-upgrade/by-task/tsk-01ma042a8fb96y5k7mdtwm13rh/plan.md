# Plan: eShopUpgrade assessment for net10.0 (tsk_01MA042A8FB96Y5K7MDTWM13RH)

## Decisions and evidence

- Target `net10.0`, whole repository, no exclusions (pinned note "eShopUpgrade upgrade decision"; explicit scenario parameter, no confirmation needed).
- Sizing (Stage investigation `art_01MA043D29NNXVQ873Q6C7Y4JJ`, pinned note "eShopUpgrade assessment sizing"): `get_repository_structure(repoId=rep_01MA03YZNJ9AY7KTWGNABB0XM7, platform=dotnet, capacity=50)` at revision `40c861dd197a519ee777c4fb3de5a995e440128e` gives 4 projects, 1 reference group, 0 unresolved references, one list `list-1`. No earlier assessments to reuse.
- Re-paged `list-1` in this session with the same arguments and `group=list-1`: 4 units —
  - `project:eShopUpgrade/eShopLegacy.Common/eShopLegacy.Common.csproj`
  - `project:eShopUpgrade/eShopLegacy.Utilities/eShopLegacy.Utilities.csproj`
  - `project:eShopUpgrade/eShopLegacyMVC/eShopLegacyMVC.csproj`
  - `project:eShopUpgrade/eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj`
- No split: 4 projects is far below capacity 50, one reference group, no differing capability or known-failing part. Per the scenario's "one list" rule the plan is one step the Stage does itself.
- Scope equals the whole repository, so no narrowing bind was needed. The Stage was bound with `assessment_bind` (subject `tsk_01MA042A8FB96Y5K7MDTWM13RH`, scenario `dotnet-version-upgrade`, role `assessment`, the 4 units above), as the scenario requires for a one-list plan.

## Step 0: Scan all 4 projects for net10.0 and synthesize the assessment

- kind `task`, deliverable `modify` (assessment steps are `modify` per the scenario), repos `rep_01MA03YZNJ9AY7KTWGNABB0XM7`, depends on nothing.
- `assessmentBinding`: scenario `dotnet-version-upgrade`, role `assessment`, scope repos `rep_01MA03YZNJ9AY7KTWGNABB0XM7`, units the 4 keys above.
- Executing: `ref/scan.md` over the 4 units, then `ref/synthesis.md` over the Stage's own assessment; render and commit the assessment folder; write the synthesis `investigation_report` (coverage accepted, wave outline, open decisions: SDK-style conversion, MVC-to-Core port strategy, packages.config migration/CPM, incompatible packages, test runner, base/head build and test commands).
- Risk: non-SDK System.Web project may not evaluate fully under SDK 10.0.405; report analyzer limits rather than claim compatibility.

## Acceptance criteria

1. Assessment covers all 4 units for `net10.0`, none dropped.
2. Synthesis `investigation_report` accepts coverage, proposes a wave outline and lists open decisions.
3. Rendered assessment folder committed; no hand-written `assessment.md`.
4. No source, project, packages.config or solution file changed versus `origin/e2e-accept2`.
