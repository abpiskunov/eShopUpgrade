# Azure migration assessment: eShopUpgrade (assessment-only)

No application edits were made. Findings stay in the live graph; this file records receipts and limits.

## Scope
- Target: `Any`. Source revision: `40c861dd197a519ee777c4fb3de5a995e440128e` (main).
- Expected units (eShopLegacyMVC.sln): `eShopLegacyMVC/eShopLegacyMVC.csproj`, `eShopLegacy.Common/eShopLegacy.Common.csproj`, `eShopLegacy.Utilities/eShopLegacy.Utilities.csproj`, `eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj`.
- Observed: all four, each assessed with partial coverage. Missing: none. Extra: none. Exclusions: none.

## Receipts
- Assessment: `assessment_01M8RJWGCVWP74VH7YH8TRJNP2` (completed, repo done). An earlier assessment (…S1GK) was cancelled for lacking unit scope.
- AppCAT publicationKey: `appcat-BB41A730535B8D73-d552cccc0f3e469c854e1e6e6a2e1741`, revision 3553.
- Enrichment: `no_observations`; 5 config files inspected (`eShopLegacyMVC/Web.config`, `Web.Debug.config`, `Web.Release.config`, `ApplicationInsights.config`, `Views/Web.config`). Landing proposals recorded: 0. Secrets observed: 0.

## Counts
- Live assessment-owned findings: 12 (2 required, 3 potential, 7 optional; 10 navigable places).
- The final progress message quoted 24 findings, which is the scanner's raw count. The live graph's 12 is authoritative for this assessment.

## Significant findings (by category; see graph lens `assessment_unit_findings` for rules and locations)
- Required, identity: Windows authentication detected.
- Required, storage: Logging to local or network paths detected.
- Potential: in-proc session state (hosting); connection string detected (other); hardcoded URLs (storage).
- Optional: System.Data.SqlClient dependency (data); static content, newer target framework (hosting, two units); hardcoded sensitive data and connection strings without configuration builders (identity); native API calls (storage).

## Limitations
- Coverage is partial for all four projects; absence of findings is not evidence of readiness.
- The proposed landing `AppService.Windows` for eShopLegacyMVC was refused as `invalid_evidence`: the publisher did not recognize the legacy non-SDK csproj as deployable. The project declares a legacy web project (lines 14–19) and imports WebApplication targets (line 433). No landing destination is recorded; this is a gap, not a decision.
- `no_observations` confirms only the bounded config read, not the absence of secrets.
