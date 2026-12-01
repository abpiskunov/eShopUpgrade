# eShopUpgrade .NET 10 upgrade: decisions

Destination: .NET 10 (LTS), `net10.0` (ask_user key `target-framework`).
Answered in the planning interview on 2026-12-01. Spec: art_01M8S2EZCHQG58591Z0BPQ1KTD. Evidence references the assessment document (`../../assessment.md`).

| Key | Answer | Evidence |
|---|---|---|
| `aspnet-port-strategy` | In-place port of `eShopLegacyMVC` | Small app (2.9k LOC); acceptance requires no System.Web or MVC 5 references (D1). |
| `ef-strategy` | EF Core 10 | Supported path for ASP.NET Core and Identity (D2). The EF Core port is wave 2; Common keeps only a net472 EF6 reference if needed. |
| `identity-strategy` | ASP.NET Core Identity, recreate dev schema | Owin/Identity v2 in `AccountController`, `Startup.Auth.cs`; schemas differ (D3). |
| `messaging-strategy` | `MSMQ.Messaging` | `CatalogController` uses `System.Messaging` with `NewItemQueuePath` (D4). |
| `telemetry-strategy` | `Microsoft.ApplicationInsights.AspNetCore` | `ApplicationInsights.Web` has no net10.0 build (D5). |
| `utilities-system-web` | Keep Utilities as a library using `IHttpContextAccessor` and FrameworkReference `Microsoft.AspNetCore.App` | `WebHelper` uses `System.Web.HttpContext.Current` (D6). |
| `baseline-acceptance` | Port all 31 tests; list any exception with its reason | Baseline measured: 31 passed, 0 failed, 0 skipped (D7). |
| `dependency-versions` | Latest stable supporting net10.0: log4net 3.x, Newtonsoft.Json 13.x, MSTest latest, Moq 4.20.x | log4net 2.0.8 and Newtonsoft.Json 12.0.1 carry security findings (D8). |
| `binary-serialization` | JSON via `System.Text.Json` | `Serializing.cs` fails on net10.0 (CS1061 line 21, SYSLIB0011 lines 11/19); `FilesController.cs:32` is the only caller (D9). |
| `library-bridge` | Temporary `net472;net10.0` bridge for Common and Utilities | net472 host and tests cannot consume a net10.0-only library (D10). Wave 3 removes net472. |
| `plan-checkpoint` | Proceed | ASP.NET host in scope, multiple waves. |

## Waves

1. Libraries bridge (this wave): Common and Utilities SDK-style on `net472;net10.0`, `global.json`, docs.
2. Web host and tests port to net10.0 (includes the `FilesController` JSON switch and the EF Core port).
3. Retire the bridge: drop net472 and the `#if NETFRAMEWORK` code.
4. Final validation.
