# Final validation plan: eShopLegacyMVC.sln on net10.0

## Evidence

The final validation investigation (`art_01M9ZWG7CX7N3K01NQ7N2GRKF4`) ran every check from `execution.md` "Final validation Stage" on the branch with Waves 1-3 merged (merge commit `e36a263`, PR #43):

1. Restore, build and test of `eShopLegacyMVC.sln`: 0 warnings, 0 errors; 31 passed, 0 failed, 0 skipped (meets Wave 3's 31+ baseline). No NU19xx vulnerability warnings.
2. Target conformance: all four csproj files are SDK-style with a single `TargetFramework` of `net10.0`. No `packages.config`, `Global.asax`, `Web.config`, `Directory.Build.*` or `global.json` remain.
3. Residual sweep: no `// STUB:` markers. The only TODOs are in vendored third-party scripts.
4. Assessment check: every required finding is fixed and no exceptions are needed. The remaining `System.Web` usings compile through SystemWebAdapters 2.3.0. Security packages: log4net 3.6.0, jQuery 3.7.1, jquery.validate 1.21.0. Newtonsoft.Json and Microsoft.AspNet.Identity.Owin are not referenced.

## Decisions

The destination and scope come from the pinned note: net10.0, all four projects, no exclusions. The port decisions come from upgrade planning Stage `tsk_01M9ZQ7W5RT9Q23KG4KTYXZPWE`. This Stage asked no new questions.

## Steps

Every check passed, so no fix Task is needed. The plan has one step:

0. **Verification Task** (`role: final-validation`, `suggestedPhasePlan: [executing, validating, integrating]`, `deliverable: modify`, no dependencies). It re-runs the checks and commits `.github/upgrades/scenarios/dotnet-version-upgrade/completion.md`. Brief: `verify-and-document.md` in the planner's session folder.

## Known limitations for the completion document

None of these blocks completion:

- Identity V3 re-hashed passwords cannot be read by the old OWIN app.
- `Sequence.sql` hardcodes `USE` of the default catalog.
- MSMQ is replaced by an in-memory `ICatalogItemQueue` implementation.
