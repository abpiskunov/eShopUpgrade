# Plan: final validation of the eShopUpgrade net10.0 upgrade

Stage tsk_01M9YV2JQ1S79MYBBFQVFHTP3A (role `final-validation`), repository rep_01M9YT1QH5V740919AQDJAEXT1, default branch `e2e-assess1`.

## Evidence

The investigation report art_01M9YYSMWHQE38X8S2GNJCFXC2 ran every check from the scenario's final validation Stage on HEAD 6ddefbe:

1. Restore, build, test: `dotnet build eShopLegacyMVC.sln` 0 errors/0 warnings; `dotnet test eShopLegacyMVC.sln` 31 passed, 0 failed, 0 skipped (baseline 40c861dd: 31 `[TestMethod]`).
2. Target conformance: all four csproj SDK-style, `TargetFramework` exactly `net10.0`; no packages.config or .NET Framework TFM tracked.
3. Residual sweep: no STUB markers or delivery TODOs; no BinaryFormatter, System.Web, System.Messaging, Owin, Autofac.Mvc/WebApi, Identity.Owin or Newtonsoft.
4. Assessment check: every required rule resolved except Feature.0004 (classic EF initialization), an intentional exception from interview decision catalog-data-access = EF6 6.5.x.
5. Security: log4net 3.6.0, Newtonsoft.Json absent, jQuery 3.7.1, no Identity.Owin. jQuery Validation was taken from wave notes in the report; this planning session read the header of `eShopLegacyMVC/wwwroot/Scripts/jquery.validate.js`: "jQuery Validation Plugin v1.21.0" (also in the .min.js).
6. Runtime with UseMockData=true: `/`, catalog CRUD pages, `/api/brands`, `/api/files`, login and register all 200.

## Decisions

- No failed check, so no targeted fix Task.
- One verification Task (`role: final-validation`, `suggestedPhasePlan: [executing, validating, integrating]`) re-runs the checks and commits `.github/upgrades/scenarios/dotnet-version-upgrade/completion.md`; its integrating phase merges it.
- Feature.0004 is recorded as an intentional exception (interview decision catalog-data-access, upgrade planning Stage tsk_01M9YT5ZF13WHFYYTXVEX9YDB5).
- Recorded interview decisions (from the upgrade planning Stage): aspnet-port-strategy = in-place ASP.NET Core MVC port; common-utilities-tfm = multi-target then consolidate; binaryformatter-replacement = System.Text.Json; msmq-replacement = MSMQ.Messaging behind an interface; auth-identity-migration = ASP.NET Core Identity on EF Core over existing IdentityDb tables; catalog-data-access = EF6 6.5.x; mstest-upgrade = latest MSTest + Microsoft.NET.Test.Sdk; telemetry = Microsoft.ApplicationInsights.AspNetCore.
- Known limits for the completion document: real MSMQ send, SQL Server catalog (UseMockData=false), registration submit, WeatherService call are unverified.

## Steps

0. **Verify the net10.0 upgrade and commit its completion document** — task, role final-validation, deliverable modify, depends on nothing. Brief: session `files/tasks/verify-and-document.md`.
