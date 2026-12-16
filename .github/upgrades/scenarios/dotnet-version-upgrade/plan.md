# eShopUpgrade: upgrade to .NET 10 — WorkItem plan

## Decision record

- Target: `net10.0`, the explicit scenario parameter `target-framework`; no confirmation needed (pinned note "eShopUpgrade upgrade decision").
- Scope: the whole repository `eShopUpgrade` (`rep_01MA03YZNJ9AY7KTWGNABB0XM7`), no exclusions.
- Delivery: pull requests opened for review, not merged.

## Evidence

From the WorkItem investigation report `art_01MA040AJFCYDJBRCZ2V30Z8AM`: 4 old-style non-SDK csproj projects in one reference group, a linear chain Common (net461) <- Utilities (net461) <- eShopLegacyMVC (net472, ASP.NET MVC) <- eShopLegacyMVC.Test (net472); packages.config in three projects; no shared build files or global.json; SDK 10.0.405 installed. No assessment exists yet.

## Shape

Per the scenario, the WorkItem plan has exactly two steps; delivery waves come from the upgrade planning Stage after the assessment synthesis exists.

0. **Assessment Stage** (`stage`, role `assessment-stage`, phases investigating/planning/executing/validating, `assessmentBinding` role `report`, scope repo `rep_01MA03YZNJ9AY7KTWGNABB0XM7`, units unset). Deliverable: rendered assessment folder and synthesis `investigation_report` covering all 4 projects.
1. **Upgrade planning Stage** (`stage`, role `upgrade-planning`, phases investigating/planning, depends on 0). Reads the assessment, runs the interview (soft checkpoint applies: .NET Framework projects and an ASP.NET host are in scope), plans waves and one final validation Stage.

Split reason: the scenario requires the assessment before any delivery planning; the planning Stage depends on its synthesis.

## Acceptance

- All 4 projects target `net10.0` in SDK-style project files.
- `dotnet build eShopLegacyMVC.sln` succeeds with no errors on the final branch.
- `dotnet test` on eShopLegacyMVC.Test passes on the final branch.
- Application behavior is preserved (no removed features or routes beyond what the port requires and records).
- Delivery pull requests are open for review and not merged.
