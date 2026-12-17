# eShopUpgrade: upgrade to .NET 10 — WorkItem plan

## Decisions

- Destination: **net10.0**, supplied by the request and the work-item `target-framework` config; no ask needed.
- Scope: all 4 projects in `eShopLegacyMVC.sln`, no exclusions (WorkItem investigation art_01MA1EAXHWBRWGCDGD9ZM4KG8Z, pinned note "Decision: eShopUpgrade to net10.0; assessment list").
- SDK 10.0.405 is installed; nothing to install.

## Evidence

- `eShopLegacy.Common`, `eShopLegacy.Utilities`: non-SDK csproj, net461, packages.config.
- `eShopLegacyMVC`: non-SDK ASP.NET MVC (System.Web) web app, net472, packages.config.
- `eShopLegacyMVC.Test`: non-SDK, net472, packages.config.
- One project reference group (id `project:eShopUpgrade/eShopLegacy.Common/eShopLegacy.Common.csproj`), 4 projects, 0 unresolved references, no prior assessment.
- No `global.json` or `Directory.Build.*` at the repository root.

## Steps

The scenario fixes the WorkItem's plan at two steps; delivery waves come only after the assessment synthesis exists.

0. **Assessment Stage** (`kind: stage`, role `assessment-stage`, phases investigating/planning/executing/validating, `assessmentBinding` role `report` on this repository). Scans the 4 projects as one list, renders the assessment folder, and writes the synthesis report with decisions (notably the ASP.NET Core port strategy) and a proposed wave outline.
1. **Upgrade planning Stage** (`kind: stage`, role `upgrade-planning`, phases investigating/planning, depends on 0). Reads the assessment, runs one interview (with the soft checkpoint, since .NET Framework projects and an ASP.NET host are in scope), then plans waves and one final validation Stage.

Split reason: the assessment must exist before delivery can be planned (scenario rule), and the planning Stage needs the assessment's merged results.

## Acceptance for the whole work item

- Every project in `eShopLegacyMVC.sln` targets `net10.0` (`TargetFramework` in each csproj).
- `dotnet build eShopLegacyMVC.sln` succeeds with no errors on the SDK 10 toolchain.
- `dotnet test` on the test project passes, with no previously passing test removed or disabled without a recorded reason.
- Application behavior is preserved: the catalog pages and operations the MVC app exposes remain available after the upgrade.
- Delivery pull requests are opened for review and not merged by the work.
