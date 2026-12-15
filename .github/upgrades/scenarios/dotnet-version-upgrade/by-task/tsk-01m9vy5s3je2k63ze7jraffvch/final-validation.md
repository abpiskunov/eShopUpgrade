# Final validation: eShopUpgrade net10.0

Validated on the default-branch state at 04b6db1.

- Destination: net10.0, all 4 projects (eShopLegacy.Common, eShopLegacy.Utilities, eShopLegacyMVC, eShopLegacyMVC.Test). No exclusions.
- Build: `dotnet build eShopLegacyMVC.sln` succeeded, 0 errors, 4 warnings (all NU1904, transitive `System.Drawing.Common` 4.7.0 via `MSMQ.Messaging`; predates the final wave).
- Tests: `dotnet test eShopLegacyMVC.sln --no-build` passed 31/31.
- Conformance: all four csproj are SDK-style and `net10.0` (the web project uses `Microsoft.NET.Sdk.Web`). No `packages.config`, `Web.config`, `Global.asax` or `App_Start` tracked.
- Residual sweep: `git grep` for `System.Web`, `Microsoft.Owin`, `STUB:` and `TODO` in cs/csproj/cshtml found nothing.
- Routes: `by-task/tsk-01m9vyth4tqbmx3y9wyrtekzs3/smoke-routes.ps1 -NoBuild` reported "All smoke checks passed" (catalog, api, session, documents, account/identity flows).
- Exceptions: none. Open follow-up (not a gate): NU1904 `System.Drawing.Common` advisory; Windows-only parts (FileService impersonation, MSMQ, LocalDB) are guarded as documented in the wave 2 handoff.
