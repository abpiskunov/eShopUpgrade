# Plan: eShopUpgrade assessment for net10.0 (assessment Stage tsk_01M9XRZ05XV8DHD5HYP93D7WYN)

## Decisions in force

- Target: **net10.0**, explicit in the request and scenario configuration (work-item note "Agreed scope: upgrade eShopUpgrade to net10.0", report art_01M9XRWK8QPF9170Y7HAKA9ZT9). Not re-asked.
- Scope: whole eShopUpgrade repository (rep_01M9XRVAJT2241PTRD101C8B9E), no exclusions.
- Sizing (this Stage's investigation, art_01M9XS03QE0CE8DSRD8H86K0SD; note "Assessment sizing: eShopUpgrade net10.0"):
  `get_repository_structure(repoId=rep_01M9XRVAJT2241PTRD101C8B9E, platform=dotnet, capacity=200)` at rev 40c861dd197a519ee777c4fb3de5a995e440128e gave one list, `list-1` (4 projects, closure 4), no split since 4 < capacity 200. 0 covered units, no reused assessments.

## Unit keys (paged with `group: list-1`)

- project:eShopUpgrade/eShopLegacy.Common/eShopLegacy.Common.csproj (net461)
- project:eShopUpgrade/eShopLegacy.Utilities/eShopLegacy.Utilities.csproj (net461)
- project:eShopUpgrade/eShopLegacyMVC/eShopLegacyMVC.csproj (ASP.NET MVC 5, net472)
- project:eShopUpgrade/eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj (net472)

## Shape

One list, so one step that this Stage does itself (scan, then synthesis over its own assessment), per the scenario's assessment.md "One list" rule. No children, no nested planning Stage.

The Stage's binding was set with `assessment_bind` to the scan binding: scenario `dotnet-upgrade`, repos [rep_01M9XRVAJT2241PTRD101C8B9E], the 4 units above, role `assessment`. Scope equals the whole repo, so no separate narrowing was needed.

## Step 0: eShopUpgrade's 4 projects are scanned for net10.0 and the assessment synthesized

- kind: task, role: assessment (scan done by the Stage), deliverable: modify
- assessmentBinding: dotnet-upgrade, role assessment, units above.
- Executing: follow ref/scan.md (assess_dotnet_projects over the bound units with this Stage as subject, package upgrades as applicable, report progress, finish), then ref/synthesis.md over its own assessment: render and commit the assessment folder under `.github/upgrades/scenarios/dotnet-version-upgrade/`, and write the synthesis `investigation_report`.
- The synthesis must answer:
  - whether eShopLegacyMVC needs an ASP.NET Framework to ASP.NET Core port and which approach fits (in-place rewrite vs. incremental System.Web Adapters / YARP side-by-side);
  - which packages (packages.config) lack net10.0 builds and their replacements;
  - what SDK-style conversion involves for the 4 legacy csproj files;
  - baseline build/test commands and the test framework of eShopLegacyMVC.Test;
  - a proposed wave outline and open decisions.
- Changes no source or project files.

## Acceptance

- Assessment folder rendered and committed under `.github/upgrades/scenarios/dotnet-version-upgrade/`.
- Synthesis investigation_report covers all 4 projects with blockers, open decisions and a wave outline.
- No source, project or package files changed.
