# Azure migration assessment results: eShopUpgrade

- Assessment: `assessment_01M8RQ2YHMW67G4EN5N20E4FBC` (scenario azure-migrate, status completed, repository done, progress 1.0)
- Target: `Any` (cross-target; not a service choice). Source: Solution, `projectPaths` (repo-relative; a first call with folder-prefixed paths failed `out_of_scope` and published nothing).
- Repository source revision: `40c861dd197a519ee777c4fb3de5a995e440128e` (HEAD = origin/main = branch base; working tree clean, no application edits).
- Publication key: `appcat-30690012A8FD0E59-114a602472e3490589721dd3fb25f3f1`. Publication revision number: not exported by the CLI/receipt, unknown. Graph evidence: assessment layer changesets `gcs_01M8RQ3QXK4A3BJEJCGRDY7432`, `gcs_01M8RQ3QXNW4Q6M6TW6MEAQG3K`, `gcs_01M8RQ3QXP9RMPYJ8W64GYD67W`, `gcs_01M8RQ3QXQBC3NF4JAXJTQ92QP`, `gcs_01M8RQ3QXQVRXMRZDP5S6H3Z1A`, `gcs_01M8RQ3QXRM5W341RS9K2FY4SK`, `gcs_01M8RQ3QXSJE6B6D36Y1KY26VF`, `gcs_01M8RQ3QXTVEHYC2W4WEBXG5F1`; live graph revision `4031:sha256:e8d236f1...`.

## Units

| Expected = observed | Findings | Coverage |
|---|---|---|
| eShopLegacyMVC/eShopLegacyMVC.csproj | 10 | partial |
| eShopLegacy.Common/eShopLegacy.Common.csproj | 1 | partial |
| eShopLegacy.Utilities/eShopLegacy.Utilities.csproj | 1 | partial |
| eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj | 0 | partial |

Missing units: none. Extra published units: none. Exclusions: none by scope; no other repository or folder scanned.

## Findings count

The publication receipt reported 24 findings; the live graph (assessor appcat, target Any) holds **12 distinct confirmed findings** (2 required, 3 potential, 7 optional; 10 places). The receipt does not explain the 24 vs 12 difference (likely overlapping incidents deduplicated on rule + project); the live 12 is authoritative.

| Rule | Category | Severity | Project | Places |
|---|---|---|---|---|
| Identity.0002 Windows authentication | identity | required | MVC | 0 (no navigable line) |
| Local.0004 Logging to local/network paths | storage | required | MVC | 0 (no navigable line) |
| Scale.0002 In-proc session state | hosting | potential | MVC | 0 |
| Connection.0001 Connection string detected | other | potential | MVC | 0 |
| Local.0006 Hardcoded URLs | storage | potential | MVC | 2 |
| Security.0003 Hardcoded sensitive data | identity | optional | MVC | 6 |
| Security.0002 Connection strings without config builders | identity | optional | MVC | 0 |
| Local.0009 Native API calls | storage | optional | MVC | 2 |
| Scale.0001 Static content | hosting | optional | MVC | 0 |
| Database.0003 System.Data.SqlClient | data | optional | MVC | 0 |
| Runtime.0002 Newer target framework | hosting | optional | Common | 0 |
| Runtime.0002 Newer target framework | hosting | optional | Utilities | 0 |

## Enrichment

Outcome `no_observations`: 5 files inspected under eShopLegacyMVC: `Web.config`, `Web.Debug.config`, `Web.Release.config`, `Views/Web.config`, `ApplicationInsights.config`. Not proof of no secrets. Live secrets and landing lenses are empty. Other projects: no config files submitted.

Landing proposal `AppService.Windows` for eShopLegacyMVC was **rejected** (`invalid_evidence`: legacy-style csproj not recognized as deployable). It is NOT a published result; recorded as a gap. Source corroborating the legacy ASP.NET shape: `eShopLegacyMVC.csproj` lines 14 (project type), 19 (.NET Framework 4.7.2), 433 (WebApplication targets); `Global.asax.cs:21` (HttpApplication). No proposals for Common, Utilities, Test (libraries/tests).

## Limitations

All four projects carry the analyzer's partial coverage warning; absence of findings is not resolution. No rescan performed.
