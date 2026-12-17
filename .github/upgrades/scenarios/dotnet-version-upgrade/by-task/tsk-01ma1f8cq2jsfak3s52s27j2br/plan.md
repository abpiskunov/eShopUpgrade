# Plan: final validation of eShopUpgrade on net10.0 (tsk_01MA1F8CQ2JSFAK3S52S27J2BR)

## Evidence

The investigation (art_01MA1JZ830N70TH7R1XV0KZD1T) ran every final validation check on `e2e-graph2` after waves 0–2, using SDK 10.0.405.

Passed:
- All 4 csproj files are SDK-style and target net10.0 only.
- No `packages.config` remains.
- Build: 0 warnings, 0 errors.
- Tests: 31 passed, 0 failed, 0 skipped.
- No vulnerable packages: log4net is 3.6.0, Newtonsoft.Json is absent, and Microsoft.AspNet.Identity.Owin is absent.
- EntityFramework is 6.5.2 in both projects that use it.
- Served scripts: jQuery 3.7.1 and jquery.validate 1.21.0.
- Smoke test with mock data: `/` returned 200 and `/api/files` returned 200 JSON with the brands.
- `eShopLegacyMVC/Setup/IdentitySchemaUpgrade.sql` is present.
- All 26 required findings are resolved by structural and build evidence.

Failed:
- The source sweep found `using System.Web;` in `eShopLegacy.Common/Models/CatalogBrand.cs:4` and `CatalogType.cs:4`. This session re-confirmed it by grep: these are the only hits for System.Web, Owin, Autofac, System.Messaging and BinaryFormatter.

## Decisions (recorded earlier; not re-asked)

- target-framework: net10.0.
- Scope: all 4 projects.
- aspnet-port-strategy: full in-place ASP.NET Core MVC port.
- ef-strategy: EF6 6.5.
- identity-di-strategy: ASP.NET Core Identity + built-in DI.
- identity-store-strategy: EF Core Identity store over IdentityDb + schema-upgrade SQL.
- test-framework: MSTest + Moq.
- library-targets: net10.0 only.
- sdk-conversion: convert_project_to_sdk_style then review.
- messaging-strategy: MSMQ package for .NET.
- binaryformatter-strategy: System.Text.Json.
- plan-checkpoint: Proceed.

## Steps

1. **Remove leftover `using System.Web;` from the eShopLegacy.Common models.**
   - task, role delivery, modify, no dependencies.
   - Edits the 2 files, then rebuilds and retests.
2. **Final verification and completion document.**
   - task, role final-validation, modify.
   - suggestedPhasePlan: executing, validating, integrating.
   - Depends on step 1.
   - Re-runs all checks and commits `.github/upgrades/scenarios/dotnet-version-upgrade/completion.md`.

## Why this split

The scenario prescribes it: one targeted fix Task per failed check, then one verification Task that depends on every fix and commits the completion document. Only one check failed, so there is one fix Task.

## Unverified on this machine

- The real LocalDB data path.
- MSMQ queue send/receive.
- IIS hosting.

The completion document records these.
