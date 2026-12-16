# Plan: eShopUpgrade net10.0 delivery waves and final validation

Task `tsk_01M9ZQ7W5RT9Q23KG4KTYXZPWE` (upgrade planning Stage), repository `rep_01M9ZQ3ETRXKMHTF9Y0T6HYF0J`.

## Destination and scope

- Destination: `net10.0` (scenario configuration and request; pinned work-item note).
- Scope: all four projects of `eShopLegacyMVC.sln`: eShopLegacy.Common (net461), eShopLegacy.Utilities (net461), eShopLegacyMVC (net472, ASP.NET MVC5/WebApi2/OWIN/EF6), eShopLegacyMVC.Test (net472, MSTest 2.2.10). No exclusions.
- Assessment: completed, 4 of 4 projects, 39 findings (26 required), 432 places; accepted by synthesis `art_01M9ZQFT615A7P2FTTVX2YWWQP`. Planning is not blocked.

## Decisions (answered)

| Key | Evidence | Answer |
|---|---|---|
| aspnet-port-strategy | System.Web APIs 458 of 539 API issues; Feature.0002/0003/0007/1000 | Full ASP.NET Core rewrite, no System.Web adapters |
| identity-owin-replacement | NuGet.0004, Feature.0005, Feature.0007; Identity.Owin 2.2.3 vulnerable | ASP.NET Core Identity with cookie authentication |
| data-access | NuGet.0001/0002, Feature.0004; EF 6.5.2 supports net10.0 | Keep EF6, upgrade to 6.5.2 |
| autofac-di | Feature.0006 | Built-in ASP.NET Core DI |
| msmq-messaging | Feature.0008, CatalogController.cs | Interface with replaceable implementation |
| library-targeting | Common 3 / Utilities 6 API issues | net10.0 only |
| test-framework | Test uses System.Web.Mvc types | Current MSTest, port tests, keep count and intent |
| binaryformatter-replacement | Api.0001 Common `Utilities/Serializing.cs:21`; consumer `FilesController` (`api/files`) | System.Text.Json; `api/files` returns JSON |
| plan-checkpoint | 3 waves, .NET Framework + ASP.NET host | Proceed |

`binaryformatter-replacement` was asked in this Planning session (art_01M9ZQQ62C45CMH4BHBV6M07A7) because the earlier interview did not cover BinaryFormatter, removed in .NET 9+.

## Steps

0. **Wave 1 — Common + Utilities on net10.0** (stage, wave). SDK-style, net10.0 only, EF 6.5.2, Serializing on System.Text.Json. Deps: none. Brief: `files/tasks/wave1-libraries.md`.
1. **Wave 2 — eShopLegacyMVC ported to ASP.NET Core on net10.0** (stage, wave). All 16 required MVC rules and the NuGet.0004 security packages. Deps: 0 (compiles against the libraries; consumes the new Serializing). Brief: `files/tasks/wave2-mvc-port.md`.
2. **Wave 3 — eShopLegacyMVC.Test on net10.0, current MSTest** (stage, wave). Baseline test count first. Deps: 1 (tests compile against the ported ASP.NET Core types), 0 (references Common). Brief: `files/tasks/wave3-tests.md`.
3. **Final validation** (stage, final-validation). Deps: 0, 1, 2. Brief: `files/tasks/final-validation.md`.

## Why this split

- Reference chain Common <- Utilities <- MVC <- Test (Test also references Common). Each wave needs the previous wave's change to compile, so waves are serial; no parallel edges exist.
- Common and Utilities are tiny and change together (Utilities references Common), so one wave.
- MVC is the port: the bulk of the work, its own wave, which splits itself into delivery Tasks.
- Tests travel with the code they validate, but here they cannot be ported until the MVC port exists, and the `test-framework` decision is a distinct effort; separate wave matches the outline the user approved at the checkpoint.
- No shared build files (no Directory.Build.*, global.json, CI), so no preparation wave.

## Risks

- Interim breakage accepted by `library-targeting`: after Wave 1 the net472 MVC cannot reference the libraries; after Wave 2 the net472 tests cannot build. The solution is whole again after Wave 3.
- Baseline test count is unmeasured (synthesis open question); Wave 3 records it.
- `api/files` wire format changes from BinaryFormatter bytes to JSON, by decision.
