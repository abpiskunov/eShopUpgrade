# Final validation plan: eShopUpgrade on net10.0

## Evidence

Investigation report `art_01MA08SJM5NB0RGYD1CSQZHJNP` ran every final check on the default branch (W1–W4 merged, head `c3c1e25`):

- `dotnet build eShopLegacyMVC.sln`: 0 errors, 0 warnings.
- `dotnet test eShopLegacyMVC.sln`: 31 passed, 0 failed (base inventory: 31 MSTest methods).
- All 4 csproj SDK-style, `net10.0` only; no `packages.config`, `Global.asax`, `Web.config`.
- `global.json`: SDK 10.0.405, rollForward latestFeature.
- No vulnerable packages (NuGet.0004).
- No System.Web, OWIN, BinaryFormatter, `STUB:`, TODO. EF 6.5.2; MSMQ via Experimental.System.Messaging 1.2.0 in `CatalogController.Create`.
- `/` and `/Catalog` HTTP 200 with UseMockData=true.
- 16 required rules checked through file and package evidence.

## Decision

No check failed, so no targeted fix Task is planned. Per the scenario's final validation guidance, the plan has one verification Task (`role: final-validation`, phases executing, validating, integrating) that re-runs the checks and commits `.github/upgrades/scenarios/dotnet-version-upgrade/completion.md`.

Recorded decisions carried: target net10.0, whole repo, no exclusions; libs-transitional-target, aspnet-port-strategy (full ASP.NET Core MVC port), auth-strategy (ASP.NET Core Identity), data-access (EF6 6.5.2), test-framework (MSTest 3.x), global-json-and-baseline, binary-serialization (System.Text.Json), msmq-messaging (port package), plan-checkpoint (proceed).

Exceptions: base build not reproducible (MSB3644), test parity against the base inventory; MSMQ runtime unverified (no queue available).

## Steps

0. Verify the net10.0 upgrade and commit the completion document (task, modify, role final-validation). Brief: `verify-and-document.md` in the session folder.
