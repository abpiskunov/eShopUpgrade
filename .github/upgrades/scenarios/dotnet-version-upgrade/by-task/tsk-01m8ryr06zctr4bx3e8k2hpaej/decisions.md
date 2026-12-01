# eShopUpgrade .NET 10 upgrade: planning interview decisions

- Destination: .NET 10 (LTS), confirmed by the user earlier (ask_user key `target-framework`). It was not asked again.
- Scope: all 4 projects in `eShopLegacyMVC.sln`. No project is excluded.
- Assessment: `assessment_01M8RZ9Z1R1TSJWNSPSBHMSR0K`, completed, covers 4 of 4 projects.
- Synthesis task: `tsk_01M8RYR06ZCTR4BX3E8K2HPAEH`. It holds the assessment document as its `investigation_report`.
- Baseline, measured at the pre-upgrade commit: the solution builds with VS 18 MSBuild, and tests show 31 passed, 0 failed, 0 skipped.
- Decisions answered: 2026-12-01T15:07:28Z.

| Key | Answer | Evidence |
|---|---|---|
| `aspnet-port-strategy` | In-place port | 2,853 LOC, 9 controllers, 17 views. Mandatory findings: NuGet.0001 (20 incompatible packages), Feature.0001 (bundling), Feature.1000 (Global.asax). |
| `ef-strategy` | EF Core 10 | EF 6.0.0/6.2.0 has no net10.0 build in the versions used. The code also has CatalogDBInitializer, CatalogItemHiLoGenerator and EF6 DbSet mocks in tests. |
| `identity-strategy` | ASP.NET Core Identity, recreate dev schema | OWIN and Identity v2 are used in Startup.Auth.cs, IdentityConfig.cs, IdentityModels.cs and AccountController. The identity store is a LocalDB IdentityDb. |
| `messaging-strategy` | MSMQ.Messaging package (Windows only) | CatalogController sends to the MessageQueue at `NewItemQueuePath`. System.Messaging has no .NET Core build. |
| `telemetry-strategy` | Microsoft.ApplicationInsights.AspNetCore | The current packages are AppInsights Web/WindowsServer/PerfCounter/TelemetryCorrelation, plus ApplicationInsights.config and httpModules. |
| `utilities-system-web` | Keep as a net10.0 library using IHttpContextAccessor | WebHelper (45 LOC) uses `HttpContext.Current` (analyzer finding Api.0002). |
| `baseline-acceptance` | Port all 31 tests; list any that cannot be ported, with a reason | Baseline: 31 passed, 0 failed, 0 skipped. |
| `dependency-versions` | Latest stable that supports net10.0 (log4net 3.x, Newtonsoft.Json 13.x, MSTest latest stable, Moq 4.20.x) | log4net 2.0.8 has a critical vulnerability. Newtonsoft.Json 12.0.1 has a security finding. |
| `binary-serialization` | JSON via System.Text.Json | `Serializing.cs:21` uses BinaryFormatter (CS1061, SYSLIB0011). Its only caller is `FilesController.cs:32`. |
| `library-bridge` | Temporary net472;net10.0 multi-targeting bridge | The net472 MVC and Test projects reference Common and Utilities. |
| `plan-checkpoint` | Proceed | Checkpoint signals: a .NET Framework ASP.NET host is in scope, the plan has several waves, and the move is net472 to net10.0. |

## Waves agreed at the checkpoint

1. **Libraries bridge.**
   - Commit the assessment document and this decisions record.
   - Add a `global.json` for SDK 10.0.x.
   - Convert Common and Utilities to SDK-style projects with PackageReference, targeting `net472;net10.0`.
   - Replace BinaryFormatter with System.Text.Json.
2. **Web host and tests port.**
   - Port eShopLegacyMVC in place to ASP.NET Core on net10.0.
   - Move eShopLegacyMVC.Test to net10.0.
   - The work is done in slices:
     - the project file, Program.cs, configuration and DI
     - controllers, views and bundling (including the brands download)
     - Identity
     - EF Core
     - telemetry and messaging
     - tests
3. **Retire the bridge.** Make the libraries target net10.0 only.
4. **Final validation.**
   - Clean build.
   - `dotnet test` compared with the 31-test baseline.
   - The app serves the catalog home page with HTTP 200.
   - No old TFMs, no packages.config files and no old SDK pins remain.
