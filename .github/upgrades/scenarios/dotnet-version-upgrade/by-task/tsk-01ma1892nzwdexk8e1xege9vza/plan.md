# Plan: eShopUpgrade net10.0 delivery waves and final validation

Task `tsk_01MA1892NZWDEXK8E1XEGE9VZA` (upgrade planning Stage), repository
`rep_01MA1857TYSKMJEW9DDMV9BMHG` (eShopUpgrade, base `e2e-graph1`).

## Destination and scope

- Target `net10.0`, explicit in the scenario configuration and the work-item intent
  ("Upgrade eShopUpgrade to .NET 10"). Recorded in the pinned note "Work-item decision:
  eShopUpgrade -> net10.0".
- Scope: all 4 projects, with no exclusions. `eShopLegacy.Common` (v4.6.1),
  `eShopLegacy.Utilities` (v4.6.1), `eShopLegacyMVC` (v4.7.2, ASP.NET MVC5/OWIN/Web API 2)
  and `eShopLegacyMVC.Test` (v4.7.2, MSTest). All are old-style csproj with
  packages.config.
- SDK 10.0.405 is installed, so no SDK install wave is needed.

## Evidence read

- Assessment `assessment_01MA18CNG500Y2SYAPGMYNTMJ6`: 4 of 4 projects, 39 findings (26
  required), 432 places. Its synthesis report is `art_01MA18PBYABC7B3NKPSVXWAM8X` (task
  `tsk_01MA1892NZWDEXK8E1XEGE9VZ9`), and it accepts the coverage. Caveat: the inventory is
  "incomplete; absence is not resolution".
- Required findings per project:
  - Common: Api.0001 at `Utilities/Serializing.cs:21` (BinaryFormatter), Project.0001 and
    Project.0002.
  - Utilities: Project.0001 and Project.0002. Also Api.0002 (potential) for
    `HttpContext.Current` in `WebHelper.cs:7`.
  - MVC: Api.0001, NuGet.0001 (20), NuGet.0003 (13), NuGet.0004 (5), Binding.0006 (5),
    Project.0001, Project.0002, Feature.0001-0008 and Feature.1000.
  - Test: Api.0001 (31), NuGet.0003 (5), Binding.0006, Project.0001 and Project.0002.
- Security findings (NuGet.0004, MVC only): jQuery 3.3.1 -> 3.7.1, jQuery.Validation
  1.17.0 -> 1.21.0, Newtonsoft.Json 12.0.1 -> 13.0.1 or later, log4net 2.0.8 -> 3.3.0, and
  Microsoft.AspNet.Identity.Owin 2.2.3 has no supported version (replace it).
- Project references, read from the csproj files: Utilities -> Common
  (`eShopLegacy.Utilities.csproj:49`), MVC -> Common and Utilities
  (`eShopLegacyMVC.csproj:463,467`), and Test -> Common and MVC
  (`eShopLegacyMVC.Test.csproj:113,117`).
- Code reads:
  - `Serializing` has one caller, `Controllers/WebApi/FilesController.cs` (GET api/files
    returns brands as a BinaryFormatter stream), and `DeserializeBinary` has none.
    BinaryFormatter throws on .NET 9 and later.
  - `WebHelper.UserAgent` has no caller.
  - Identity: `Models/IdentityModels.cs` (`ApplicationDbContext : IdentityDbContext`),
    `App_Start/IdentityConfig.cs`, `App_Start/Startup.Auth.cs` and
    `Controllers/AccountController.cs`.
  - MSMQ is used at `CatalogController.cs:3` and `:81`.
  - Test baseline: 31 `[TestMethod]`s (CatalogControllerTest 9, CatalogDBContextTest 5,
    PicControllerTest 3, CatalogItemTest 9, FileServiceTest 5).

## Decisions (interview answers, all from the user)

| Key | Answer | Evidence |
|---|---|---|
| aspnet-port-strategy | In-place rewrite to native ASP.NET Core | 20 NuGet.0001, Feature.0001-0008/1000, 286 Api.0001 places |
| data-access | Keep EF6 (6.5.x) now, EF Core later | Feature.0004; AspNet.Identity.EntityFramework has no supported version |
| identity-auth | ASP.NET Core Identity with EF Core stores | NuGet.0004 Identity.Owin, Feature.0005/0007 |
| utilities-system-web | Refactor WebHelper so callers pass values in; library stays framework-neutral | Api.0002 at WebHelper.cs:7 |
| messaging | Keep MSMQ via a Windows-only .NET MSMQ package | Feature.0008, CatalogController.cs |
| test-coverage | Stay on MSTest, port the tests, all must pass | 31 Api.0001 places in Test |
| plan-checkpoint | Proceed | Outline from synthesis: Common -> Utilities -> MVC -> Test |
| binaryformatter-replacement (asked this session) | Replace with System.Text.Json; api/files returns JSON | Api.0001 at Serializing.cs:21; caller FilesController |
| wave-transition (asked this session) | Libraries multi-target net461;net10.0 during the transition; MVC and Test move together in one wave that drops net461 | A .NET Framework project cannot reference a net10.0-only project |

The `wave-transition` answer revises the approved four-wave outline: W3 and W4 merge, so
there are 3 waves plus final validation. The user chose this. It keeps every PR's solution
build and tests green.

## Waves

| # | Step | Depends on | Outcome |
|---|---|---|---|
| 0 | Wave: eShopLegacy.Common | - | SDK-style, `net461;net10.0`, System.Text.Json on net10.0, EF6 6.5.x |
| 1 | Wave: eShopLegacy.Utilities | 0 | SDK-style, `net461;net10.0`, System.Web-free WebHelper |
| 2 | Wave: eShopLegacyMVC + eShopLegacyMVC.Test | 0, 1 | ASP.NET Core on net10.0, MSTest on net10.0, all security and package findings fixed, libraries drop net461 |
| 3 | Final validation | 0, 1, 2 | Whole upgrade proven against the required findings and decisions |

Why the split falls here:

- Each library wave is one independently reviewable, buildable change.
- Utilities' net10.0 target needs Common's net10.0 build (a real edge).
- MVC and Test must move together because Test compiles against the MVC controllers
  (decision `wave-transition`).
- MVC needs both libraries' net10.0 builds.
- There is no parallelism, because each edge is a project reference.

Briefs: `files/tasks/wave1-common.md`, `wave2-utilities.md`, `wave3-mvc-and-tests.md` and
`final-validation.md` in the planning session folder. Each brief carries its own decisions,
acceptance and references.

## Open questions handed to waves

- Which Windows-only MSMQ package to use on net10.0 (MVC+Test wave investigation).
- How the existing ASP.NET Identity 2 tables map to the ASP.NET Core Identity schema (wave
  2 investigation).
- Whether the app can start without a reachable SQL database in the validation
  environment (MVC+Test wave and final validation record it).

## Node acceptance

- All four projects are SDK-style with `<TargetFramework>net10.0</TargetFramework>`, and no
  packages.config remains.
- `dotnet build eShopLegacyMVC.sln` succeeds, and `dotnet test eShopLegacyMVC.sln` passes
  at least 31 tests.
- No vulnerable packages (`dotnet list package --vulnerable --include-transitive`), with the
  security versions above met.
- No System.Web, OWIN, BinaryFormatter or Global.asax remains, and the decisions are
  honored.
