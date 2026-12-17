# Plan: eShopUpgrade to net10.0 — delivery waves and final validation

Task tsk_01MA1ED1PK4CB9H4PR69KMF19K (upgrade planning Stage). Repository rep_01MA1E9PP90XAXAD0AF7ASNSC3, base `e2e-graph2`.

## Inputs

- **Destination:** net10.0. The request supplied it, and the work item approved it (`target-framework`).
- **Scope:** all 4 projects of `eShopLegacyMVC.sln`, with no exclusions.
- **SDK:** 10.0.405 is installed at `Q:\.copilot_work\dotnet-10.0.405\sdk`.
- **Assessment:** `assessment_01MA1EGPA82YN2CV2QRMJD1GSZ`, completed on 4/4 projects. It has 39 findings (26 required) across 432 places. Synthesis art_01MA1EKKGTGVN7ZFCERNFWB747 accepts the coverage, with these caveats:
  - Inventory is partial for the non-SDK projects.
  - The scan ran on a dirty checkout, so there is no revision stamp.
- **Investigation report:** art_01MA1F0AZE6C75C23BDH82FVYS.

## Decisions (interview answers)

| Key | Evidence | Answer |
|---|---|---|
| aspnet-port-strategy | MVC 5 / System.Web; Api.0001 254 places, Feature.0001-0008, 1000 | Full in-place port to ASP.NET Core MVC |
| ef-strategy | EF 6.0.0 (Common), 6.2.0 (MVC); Feature.0004 | Keep EF6, 6.5 |
| identity-di-strategy | Feature.0005/0006/0007; Identity.Owin has no supported version | ASP.NET Core Identity, built-in middleware and DI (drop OWIN, Autofac) |
| identity-store-strategy (asked this session) | IdentityModels.cs: Identity 2 IdentityDbContext on EF6 over the IdentityDBContext connection; Core Identity's store is EF Core | EF Core Identity store over the existing IdentityDb + schema-upgrade SQL script |
| test-framework | MSTest 2.2.10 + Moq on net472; Api.0001 31 places | MSTest 3/4 + Moq |
| library-targets | Common, Utilities net461 | net10.0 only |
| sdk-conversion | Project.0001 on all 4 | `convert_project_to_sdk_style`, then review |
| messaging-strategy | Feature.0008 System.Messaging | MSMQ package for .NET, keeping behavior |
| binaryformatter-strategy (asked this session) | Common `Serializing.cs` Api.0001 `UnsafeDeserialize`; used only by FilesController `GET api/files` | System.Text.Json; the endpoint returns JSON |
| plan-checkpoint | .NET Framework + ASP.NET host, several majors up, >1 wave | Proceed |

## Steps

| # | Step | Kind/role | Depends on | Brief |
|---|---|---|---|---|
| 0 | Wave 0: eShopLegacy.Common and eShopLegacy.Utilities on net10.0 | stage / wave | — | files/tasks/wave-libraries.md |
| 1 | Wave 1: eShopLegacyMVC ported to ASP.NET Core MVC on net10.0 | stage / wave | 0 | files/tasks/wave-mvc-port.md |
| 2 | Wave 2: eShopLegacyMVC.Test on net10.0 with MSTest + Moq | stage / wave | 0, 1 | files/tasks/wave-tests.md |
| 3 | Final validation of the whole solution on net10.0 | stage / final-validation | 0, 1, 2 | files/tasks/final-validation.md |

### Why this split

The dependency layers are Common ← Utilities ← MVC ← Test.

- **Wave 0** groups the two small libraries. Utilities references Common, both are consumed by MVC, and together they have 5 required findings.
- **Wave 1** is the large port (16 required findings, 364 places). Its own planning splits it into delivery tasks.
- **Wave 2** gets its own wave because the test rewrite needs the ported MVC API.

Only real compile-time prerequisites become edges, so there is no parallelism here. No repo-wide preparation wave is planned: there is no `global.json`, `Directory.Build.props` or CPM today, and the SDK is installed.

Interim state: because the libraries are net10.0-only, MVC and the tests do not compile between wave merges. Each wave verifies its own projects.

### Finding ownership (required)

- **Wave 0:**
  - Common: Project.0001, Project.0002, Api.0001 (BinaryFormatter)
  - Utilities: Project.0001, Project.0002
  - Potential findings also handled: Api.0002 (Common, Utilities), Binding.0004 and NuGet.0002 (EF 6.5).
- **Wave 1:** all 16 MVC required findings:
  - Project.0001, Project.0002
  - Api.0001
  - NuGet.0001, NuGet.0003
  - Feature.0001–0008, Feature.1000
  - Binding.0006
  - NuGet.0004 security: log4net ≥3.3.0, Newtonsoft.Json ≥13.0.1, jQuery ≥3.7.1, jQuery.Validation ≥1.21.0, Identity.Owin removed
- **Wave 2:** Test Project.0001, Project.0002, Api.0001, NuGet.0003, Binding.0006.
- **Final validation:** re-checks all 26 required findings against the final code, without a rescan.

None is left out.

## Acceptance (this node)

See the plan artifact's `acceptanceCriteria`. They are: all 4 projects SDK-style net10.0, the solution build and tests pass, no vulnerable packages, the decisions are visible in the code, and the app starts.
