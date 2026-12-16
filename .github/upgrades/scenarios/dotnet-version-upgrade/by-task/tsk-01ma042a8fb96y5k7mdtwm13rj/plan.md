# Upgrade plan: eShopUpgrade to net10.0 (waves and final validation)

Planner record for Stage `tsk_01MA042A8FB96Y5K7MDTWM13RJ` (role `upgrade-planning`), repository `rep_01MA03YZNJ9AY7KTWGNABB0XM7`, base `e2e-accept2`.

## Inputs

- Agreed target `net10.0` (explicit scenario parameter `target-framework`), whole repository, no exclusions (pinned note "eShopUpgrade upgrade decision").
- Assessment `assessment_01MA045TMNMA2D2N7V5ETNYJGX`: 4/4 projects, 39 findings (26 required), 432 places. There is 1 security rule (NuGet.0004, 5 packages, all in eShopLegacyMVC). Coverage is not exhaustive and not commit-qualified (synthesis `art_01MA04G3JA6SYTEV7CBSR1NAF2`).
- This Stage's investigation report `art_01MA04K68P0WNYNXVCJBWCCPGP`.

## Decisions (person's answers)

| Key | Evidence | Answer |
|---|---|---|
| libs-transitional-target | Common/Utilities (net461) referenced by net472 MVC and Test | Multi-target net472;net10.0 in W1, drop net472 in last wave |
| aspnet-port-strategy | MVC: 385 System.Web issues, 16 required findings, ~2.8k LOC | Full port to ASP.NET Core MVC |
| auth-strategy | Identity.Owin 2.2.3 vulnerable, no supported version; Feature.0005/0007 | ASP.NET Core Identity |
| data-access | Feature.0004; EF 6.5.2 supports net10.0 | Keep EF6 6.5.2 |
| test-framework | MSTest 2.2.10 + Moq 4.20.72; 67 System.Web issues in Test | MSTest 3.x, adapt tests to ported controllers |
| global-json-and-baseline | No global.json; SDK 10.0.405; base build MSB3644 | Add global.json (SDK 10.0.x) in W1; legacy baseline is an environment prerequisite |
| plan-checkpoint | W1–W4 outline | Proceed |
| binary-serialization | `Serializing.cs` BinaryFormatter (Api.0001/0002), live via `FilesController` | Replace with System.Text.Json |
| msmq-messaging | `CatalogController.Create` sends to MSMQ (Feature.0008) | Keep MSMQ via a System.Messaging port package |

This session asked the last two. The earlier investigation had left them to the wave investigators, but reading the code showed both are live paths (`FilesController` → `Serializing.SerializeBinary`; `CatalogController.Create` → `QueueItemCreatedMessage`). BinaryFormatter also affects W1, so it had to be settled before W1.

## Waves

| # | Step | Role | Depends on | Projects |
|---|---|---|---|---|
| 0 | W1 prep and libraries: global.json, SDK-style, PackageReference, `net472;net10.0` Common and Utilities, System.Text.Json Serializing | wave | – | eShopLegacy.Common, eShopLegacy.Utilities |
| 1 | W2 port eShopLegacyMVC to ASP.NET Core MVC on net10.0 | wave | 0 | eShopLegacyMVC |
| 2 | W3 eShopLegacyMVC.Test to net10.0, MSTest 3.x | wave | 1 | eShopLegacyMVC.Test |
| 3 | W4 drop net472 from libraries | wave | 2 | eShopLegacy.Common, eShopLegacy.Utilities |
| 4 | Final validation | final-validation | 0,1,2,3 | all |

Why it splits this way: the reference chain Common <- Utilities <- MVC <- MVC.Test is linear, so each wave needs the previous wave's merged change. The libraries are low difficulty and shared, so they go first and multi-target so that the net472 consumers keep building. The MVC port is the dominant blocker and gets its own review. The test project follows the port it compiles against. Consolidation can only happen once no net472 consumer remains.

Known risk: between W2 and W3, the legacy net472 `eShopLegacyMVC.Test` cannot compile against the ported net10.0 `eShopLegacyMVC`. W2 validates by building and smoke-running the web project. W3 brings back the solution-wide `dotnet test`. The person approved this outline at the checkpoint.

## Acceptance (this node)

See the plan artifact. In short: all csproj files are SDK-style on net10.0 with no packages.config, global.json pins 10.0.x, solution build and test pass (at least 31 tests), there are no vulnerable packages, and every required finding is resolved per the decisions.

## Step briefs

Each step's full brief is its intent file (W1, W2, W3, W4, final validation) in the planner's session folder. Each brief names net10.0, its project scope, the `assessment_query issues project=<project>` references, the decisions it relies on, and its required and security findings as acceptance lines.
