# eShopUpgrade: upgrade to net10.0 — completion

## Destination and scope

- Destination: **net10.0** (SDK 10.0.405).
- Scope: all 4 projects of `eShopLegacyMVC.sln`, no exclusions: `eShopLegacy.Common`, `eShopLegacy.Utilities`, `eShopLegacyMVC`, `eShopLegacyMVC.Test`.

## Waves delivered

- Wave 0: Common and Utilities on net10.0 (SDK-style, packages.config removed).
- Wave 1: eShopLegacyMVC ported in place to ASP.NET Core MVC.
- Wave 2: eShopLegacyMVC.Test on net10.0 with MSTest + Moq.
- Final validation fix: removed the two unused `using System.Web;` lines from Common models.

## Decisions

- aspnet-port-strategy: full in-place ASP.NET Core MVC port.
- ef-strategy: EF6 6.5.
- identity-di-strategy: ASP.NET Core Identity + built-in DI.
- identity-store-strategy: EF Core Identity store over the existing IdentityDb, plus `eShopLegacyMVC/Setup/IdentitySchemaUpgrade.sql`.
- test-framework: MSTest + Moq.
- library-targets: net10.0 only.
- sdk-conversion: convert_project_to_sdk_style, then review.
- messaging-strategy: MSMQ package for .NET.
- binaryformatter-strategy: System.Text.Json.
- plan-checkpoint: Proceed.
- Agreed behavior change: `GET api/files` now returns JSON.

## Exceptions

- EntityFramework 6.5.2 is retained (Common and eShopLegacyMVC) with its classic `DbConfiguration`, per ef-strategy.

## Checks (run on the code after the System.Web fix)

| Check | Command | Result |
|---|---|---|
| Project format and target | read each `*.csproj` | All 4 SDK-style, `<TargetFramework>net10.0</TargetFramework>` only |
| No packages.config | file search | None |
| Build | `dotnet build eShopLegacyMVC.sln` | 0 warnings, 0 errors |
| Tests | `dotnet test eShopLegacyMVC.sln --no-build` | 31 passed, 0 failed, 0 skipped |
| Vulnerabilities | `dotnet list eShopLegacyMVC.sln package --vulnerable --include-transitive` | No vulnerable packages in any project |
| Package versions | `dotnet list eShopLegacyMVC.sln package` | log4net 3.6.0; EntityFramework 6.5.2 in both projects; no Newtonsoft.Json; no Microsoft.AspNet.Identity.Owin |
| Client libraries | file headers | jQuery 3.7.1; jQuery Validation 1.21.0 |
| Legacy references | search of `.cs`, `.cshtml`, `.csproj` for `System.Web`, `Microsoft.Owin`, `Autofac`, `System.Messaging`, `BinaryFormatter` | None |
| Stubs and TODOs | search for `STUB:` and `TODO` | None |
| Identity schema script | file exists | `eShopLegacyMVC/Setup/IdentitySchemaUpgrade.sql` present |
| Smoke test | built `eShopLegacyMVC.dll` with `UseMockData=true` on `http://localhost:5187` | `/` 200, `/Catalog` 200, `/api/files` 200 `application/json` listing the brands; process stopped by PID |

Required assessment findings (26: Common 3, Utilities 2, eShopLegacyMVC 16, Test 5) are resolved by the state above: SDK-style net10.0 projects, packages upgraded, no legacy API references, clean build, passing tests. No required finding was left open.

## Unverified

- LocalDB data path (smoke test used mock data).
- MSMQ queue send/receive.
- IIS hosting.
