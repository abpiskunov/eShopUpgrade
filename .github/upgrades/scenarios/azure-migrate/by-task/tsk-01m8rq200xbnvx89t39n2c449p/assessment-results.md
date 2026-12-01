# Azure migration assessment results: eShopUpgrade

- Assessment: `assessment_01M8RQ2YHMW67G4EN5N20E4FBC` (scenario azure-migrate, status completed, repository done, progress 1.0)
- Target: `Any` (cross-target; not a service choice). Source: Solution, `projectPaths` (repo-relative; a first call with folder-prefixed paths failed `out_of_scope` and published nothing).
- Scan-time source snapshot: `40c861dd197a519ee777c4fb3de5a995e440128e` (at scan time HEAD = origin/main = branch base, clean tree). The current branch head differs only by documentation commits under `.github/upgrades/`; no application files changed.
- Publication key: `appcat-30690012A8FD0E59-114a602472e3490589721dd3fb25f3f1`. Publication revision number: not exported by the CLI/receipt, unknown. Graph evidence: assessment layer changesets `gcs_01M8RQ3QXK4A3BJEJCGRDY7432`, `gcs_01M8RQ3QXNW4Q6M6TW6MEAQG3K`, `gcs_01M8RQ3QXP9RMPYJ8W64GYD67W`, `gcs_01M8RQ3QXQBC3NF4JAXJTQ92QP`, `gcs_01M8RQ3QXQVRXMRZDP5S6H3Z1A`, `gcs_01M8RQ3QXRM5W341RS9K2FY4SK`, `gcs_01M8RQ3QXSJE6B6D36Y1KY26VF`, `gcs_01M8RQ3QXTVEHYC2W4WEBXG5F1`; graph revision at publication `4031`; locations below re-read at graph revision `4047`.

## Units

| Expected = observed | Findings | Coverage |
|---|---|---|
| eShopLegacyMVC/eShopLegacyMVC.csproj | 10 | partial |
| eShopLegacy.Common/eShopLegacy.Common.csproj | 1 | partial |
| eShopLegacy.Utilities/eShopLegacy.Utilities.csproj | 1 | partial |
| eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj | 0 | partial |

Missing units: none. Extra published units: none. Exclusions: none by scope; no other repository or folder scanned.

Host warning preserved: "Invocation project enumeration is incomplete; absent projects were not withdrawn" - the host did not withdraw any previously recorded project that this invocation did not enumerate.

## Findings count

The publication receipt reported 24 findings; the live graph (assessor appcat, target Any) holds **12 distinct confirmed findings** (2 required, 3 potential, 7 optional; 10 places). The available evidence does not explain the difference between 24 and 12; both numbers are recorded as observed, and the per-finding detail below is taken from the live graph.

| Rule | Category | Severity | Project | Places |
|---|---|---|---|---|
| Identity.0002 Windows authentication | identity | required | MVC | 0 (no navigable line) |
| Local.0004 Logging to local/network paths | storage | required | MVC | 0 (no navigable line) |
| Scale.0002 In-proc session state | hosting | potential | MVC | 0 |
| Connection.0001 Connection string detected | other | potential | MVC | 0 |
| Local.0006 Hardcoded URLs | storage | potential | MVC | 2 (see locations) |
| Security.0003 Hardcoded sensitive data | identity | optional | MVC | 6 (see locations) |
| Security.0002 Connection strings without config builders | identity | optional | MVC | 0 |
| Local.0009 Native API calls | storage | optional | MVC | 2 (see locations) |
| Scale.0001 Static content | hosting | optional | MVC | 0 |
| Database.0003 System.Data.SqlClient | data | optional | MVC | 0 |
| Runtime.0002 Newer target framework | hosting | optional | Common | 0 |
| Runtime.0002 Newer target framework | hosting | optional | Utilities | 0 |

The two required findings (Identity.0002, Local.0004) are file/project-level incidents with **no navigable source line** in the graph; the other zero-place findings likewise carry no line.

### Source locations (live graph `finding.at`, line:column; snippets omitted)

- Local.0006 Hardcoded URLs: `eShopLegacyMVC/Models/IdentityModels.cs:28:45`, `eShopLegacyMVC/Services/WeatherService.cs:12:44`
- Security.0003 Hardcoded sensitive data: `eShopLegacyMVC/Models/AccountViewModels.cs` lines 14:25, 31:25, 35:25, 36:18, 36:45; `eShopLegacyMVC/Services/FileService.cs:33:75`
- Local.0009 Native API calls: `eShopLegacyMVC/Services/FileService.cs:19:9`, `eShopLegacyMVC/Services/FileService.cs:87:18`

## Enrichment

Outcome `no_observations`: 5 files inspected under eShopLegacyMVC: `Web.config`, `Web.Debug.config`, `Web.Release.config`, `Views/Web.config`, `ApplicationInsights.config`. `no_observations` produced **no enrichment write**: there is no enrichment publication key or revision. It is not proof of no secrets. Live secrets and landing sections are empty.

Tracked config files **outside** the bounded read (not inspected by enrichment): `eShopLegacyMVC/packages.config`, `eShopLegacy.Common/App.config`, `eShopLegacy.Common/packages.config`, `eShopLegacyMVC.Test/app.config`, `eShopLegacyMVC.Test/packages.config`. eShopLegacy.Utilities has no tracked config files. No config files were submitted for Common, Utilities or Test.

Landing proposal `AppService.Windows` for eShopLegacyMVC was **rejected** (`invalid_evidence`: legacy-style csproj not recognized as deployable). It is NOT a published result; recorded as a gap. Source corroborating the legacy ASP.NET shape: `eShopLegacyMVC.csproj` lines 14 (project type), 19 (.NET Framework 4.7.2), 433 (WebApplication targets); `Global.asax.cs:21` (HttpApplication). No proposals for Common, Utilities, Test (libraries/tests).

## Limitations

All four projects carry the analyzer's partial coverage warning; absence of findings is not resolution. Project enumeration by the invocation was incomplete (see host warning above). File-level incidents without a source line remain findings but claim no navigable place. No rescan performed.
