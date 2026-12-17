# Plan: final validation of the eShopUpgrade net10.0 upgrade

Task `tsk_01MA1927YZCK6TJ3BDJDXJKT1F` (role `final-validation`), repository
`rep_01MA1857TYSKMJEW9DDMV9BMHG`.

## Evidence

The investigation report `art_01MA1CW9C7RVQQ713FPX8E54M4` ran every check on the default
branch (f66c7e7):

- Target conformance: all 4 csproj SDK-style, `net10.0`; no `net461`/`net472`,
  `TargetFrameworkVersion` or `packages.config`. Pass.
- `dotnet build eShopLegacyMVC.sln`: 0 warnings, 0 errors. Pass.
- `dotnet test eShopLegacyMVC.sln`: 33 passed (>= 31). Pass.
- Vulnerable packages: none; log4net 3.6.0, Newtonsoft.Json 13.0.3, jQuery 3.7.1, jQuery
  Validation 1.21.0, no Microsoft.AspNet.Identity.Owin. Pass.
- Source sweep: **fail** - `using System.Web;` at line 4 of
  `eShopLegacy.Common/Models/CatalogBrand.cs` and `CatalogType.cs`. Re-confirmed in this
  session: both are POCOs with no web type in use.
- Startup: home page HTTP 200 with a reachable LocalDB. Pass.
- Decisions honored in code (EF6 6.5.2, ASP.NET Core Identity + EF Core stores,
  MSMQ.Messaging 1.0.4, MSTest, single-target net10.0 libraries).

Open: the Identity table migration outcome and runtime MSMQ / file-share behaviour were not
exercised; the verification Task records them.

## Steps

0. **Remove the residual `using System.Web;` directives from eShopLegacy.Common**
   (`task`, `role: delivery`, `modify`, depends on none). Scope: the two model files. One
   failed check, one targeted fix Task, per the scenario's final-validation rule.
1. **Verify the whole solution on net10.0 and commit the completion document**
   (`task`, `role: final-validation`, `modify`, depends on 0,
   `suggestedPhasePlan: [executing, validating, integrating]`). Re-runs every check,
   maps each required assessment rule to final-code evidence, closes the open questions,
   and commits `.github/upgrades/scenarios/dotnet-version-upgrade/completion.md`.

## Why this split

The scenario requires one fix Task per failed check and a separate verification Task that
depends on all of them. Only one check failed, so there is one fix Task. No person
decisions were needed; the target, scope and all design decisions were recorded earlier.
