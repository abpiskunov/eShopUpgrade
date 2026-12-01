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

## Significant findings
Source: live lenses `assessment_unit_findings` and `assessment_places` at revision 3553. "No navigable line" means the analyzer reported the incident at file/project level without a source line.

| Severity | Rule | Category | Project | Finding | Locations |
|---|---|---|---|---|---|
| required | `Identity.0002` | identity | eShopLegacyMVC | Windows authentication detected | no navigable line |
| required | `Local.0004` | storage | eShopLegacyMVC | Logging to local or network paths detected | no navigable line |
| potential | `Scale.0002` | hosting | eShopLegacyMVC | Session state stored in-proc | no navigable line |
| potential | `Connection.0001` | other | eShopLegacyMVC | Connection string detected | no navigable line |
| potential | `Local.0006` | storage | eShopLegacyMVC | Hardcoded URLs detected | `eShopLegacyMVC/Models/IdentityModels.cs:28`, `eShopLegacyMVC/Services/WeatherService.cs:12` |
| optional | `Local.0009` | storage | eShopLegacyMVC | Native API calls (`LogonUser`, advapi32.dll) | `eShopLegacyMVC/Services/FileService.cs:19`, `eShopLegacyMVC/Services/FileService.cs:87` |
| optional | `Security.0003` | identity | eShopLegacyMVC | Hardcoded sensitive data detected | `eShopLegacyMVC/Models/AccountViewModels.cs:14,31,35,36` (2 places on line 36), `eShopLegacyMVC/Services/FileService.cs:33` |
| optional | `Security.0002` | identity | eShopLegacyMVC | Connection strings without configuration builders | no navigable line |
| optional | `Database.0003` | data | eShopLegacyMVC | System.Data.SqlClient dependency | no navigable line |
| optional | `Scale.0001` | hosting | eShopLegacyMVC | Static content detected | no navigable line |
| optional | `Runtime.0002` | hosting | eShopLegacy.Common | Upgrade to newer target framework | no navigable line |
| optional | `Runtime.0002` | hosting | eShopLegacy.Utilities | Upgrade to newer target framework | no navigable line |

`eShopLegacyMVC.Test` has no assessment-owned findings (assessed, partial coverage). `Security.0003` places flag the word "password" in view models and `FileService`; the analyzer does not prove embedded credentials.

## Limitations
- Coverage is partial for all four projects; absence of findings is not evidence of readiness.
- The proposed landing `AppService.Windows` for eShopLegacyMVC was refused as `invalid_evidence`: the publisher did not recognize the legacy non-SDK csproj as deployable. The project declares a legacy web project (lines 14–19) and imports WebApplication targets (line 433). No landing destination is recorded; this is a gap, not a decision.
- `no_observations` confirms only the bounded config read, not the absence of secrets.
