# eShopUpgrade: upgrade to .NET 10 — work-item plan

## Decision

- Destination: `net10.0`. Source: explicit in the scenario configuration
  (`target-framework: net10.0`) and the work-item intent "Upgrade eShopUpgrade to .NET 10".
  No question was asked; none is needed.
- Scope: the whole repository `rep_01MA1857TYSKMJEW9DDMV9BMHG` (eShopUpgrade, base
  `e2e-graph1`), 4 projects, no exclusions.
- SDK 10.0.405 installed (`Q:\.copilot_work\dotnet-10.0.405\sdk`); no install step.

## Evidence

- Projects (old-style csproj, packages.config): `eShopLegacy.Common` (v4.6.1),
  `eShopLegacy.Utilities` (v4.6.1, System.Web, refs Common), `eShopLegacyMVC` (v4.7.2,
  ASP.NET MVC5/OWIN web host, refs Common and Utilities), `eShopLegacyMVC.Test` (v4.7.2,
  MSTest, refs Common and MVC). Confirmed on disk in this session.
- Graph collected at 40c861dd: one reference group of 4, 0 unresolved references.
- No shared build files (Directory.Build.*, CPM, global.json, nuget.config, CI, Dockerfile).
- Work-item investigation report: `art_01MA186YNXJEQCJ1JXX7GKM59X`.

## Steps

Per the scenario's WorkItem planning shape, exactly two steps; no delivery tasks until
the assessment synthesis exists.

0. **Assessment Stage** — `kind: stage`, `role: assessment-stage`,
   `suggestedPhasePlan: [investigating, planning, executing, validating]`,
   `assessmentBinding` role `report`, scenario `dotnet-version-upgrade`,
   scope repos `[rep_01MA1857TYSKMJEW9DDMV9BMHG]`. Deliverable: rendered assessment
   folder and synthesis `investigation_report`. Depends on nothing.
1. **Upgrade planning Stage** — `kind: stage`, `role: upgrade-planning`,
   `suggestedPhasePlan: [investigating, planning]`, depends on 0. Reads the assessment,
   runs the batched interview (with the soft checkpoint: .NET Framework projects and an
   ASP.NET host are in scope), then plans waves and one final validation Stage.

## Why this split

The assessment must exist before any wave can be chosen (scenario rule: assess before
planning delivery), and the planning Stage needs its synthesis; that is the only edge.

## Acceptance (this node)

- All four projects target `net10.0` (SDK-style `TargetFramework`), none left on .NET Framework.
- `dotnet build eShopLegacyMVC.sln` succeeds with the .NET 10 SDK.
- `dotnet test` on `eShopLegacyMVC.Test` passes.
- Application behavior is preserved (catalog pages served by the ported web app).
- Delivery pull requests are opened against `e2e-graph1` and not merged.
