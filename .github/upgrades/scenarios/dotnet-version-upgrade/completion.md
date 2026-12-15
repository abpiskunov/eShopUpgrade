# net10.0 upgrade: completion

## Destination and scope
- Target: net10.0 (user-specified). All 4 projects, no exclusions: eShopLegacy.Common, eShopLegacy.Utilities, eShopLegacyMVC, eShopLegacyMVC.Test.
- Re-verified at commit d9a451d on branch `studio/5xc0pdyj/g3r0r9sk-1` (default branch: `e2e-final2`).

## Waves delivered
- W0: Common + Utilities (SDK-style, net10.0).
- W1: web port including Identity (ASP.NET Core MVC/API, replaces System.Web/MVC5/WebApi2/OWIN).
- W2: Test project.

## Exceptions
None. Windows-only guarded parts (FileService impersonation, MSMQ, LocalDB) are listed in the wave handoffs under `by-task/`.

## Checks
| Check | Command | Result |
|---|---|---|
| Build | `dotnet build eShopLegacyMVC.sln` | 0 errors, 4 warnings (all NU1904) |
| Tests | `dotnet test eShopLegacyMVC.sln --no-build` | 31 passed, 0 failed |
| Target conformance | inspect each csproj | all 4 SDK-style, `<TargetFramework>net10.0</TargetFramework>` |
| Legacy files | `git ls-files` filtered for packages.config, Web.config, Global.asax, App_Start | none tracked |
| Legacy references | `git grep -n -E "System\.Web|Microsoft\.Owin|STUB:|TODO" -- "*.cs" "*.csproj" "*.cshtml"` | no matches |
| Routes | `pwsh -NoProfile -File .github/upgrades/scenarios/dotnet-version-upgrade/by-task/tsk-01m9vyth4tqbmx3y9wyrtekzs3/smoke-routes.ps1 -NoBuild` | all smoke checks passed (catalog, api, session, documents, account) |

## Open follow-up
- NU1904: transitive System.Drawing.Common 4.7.0 (via MSMQ.Messaging) has a critical advisory. Advisory warning only; replace or bump the MSMQ dependency separately.
