# eShopUpgrade: .NET upgrade completion

## Destination and scope
- Target: `net10.0` (explicit scenario parameter). Scope: whole repository, 4 projects (eShopLegacy.Common, eShopLegacy.Utilities, eShopLegacyMVC, eShopLegacyMVC.Test). No exclusions.

## Waves delivered
- W1: prep and libraries (global.json, SDK-style conversion, libraries multi-targeted).
- W2: eShopLegacyMVC ported to ASP.NET Core MVC (Identity auth, System.Text.Json, EF6 6.5.2 kept, MSMQ via Experimental.System.Messaging).
- W3: eShopLegacyMVC.Test on MSTest 3.x (PR #47).
- W4: consolidation, Common/Utilities net10.0 only (PR #48).

## Checks (default branch head c3c1e25)
| Check | Result |
|---|---|
| `dotnet build eShopLegacyMVC.sln` | Passed, 0 errors, 0 warnings |
| `dotnet test eShopLegacyMVC.sln` | Passed, 31 passed, 0 failed, 0 skipped |
| Target conformance | All 4 csproj are SDK-style with `<TargetFramework>net10.0</TargetFramework>`; no packages.config |
| global.json | SDK 10.0.405, rollForward latestFeature |
| `dotnet list ... package --vulnerable --include-transitive` | No vulnerable packages in any project |
| Residual sweep | No `System.Web`, OWIN, `BinaryFormatter`, `// STUB:`, TODO, Global.asax or Web.config |
| EF / messaging | EntityFramework 6.5.2; `CatalogController.Create` uses `Experimental.System.Messaging` 1.2.0 |
| Smoke run (`UseMockData=true`) | `/` and `/Catalog` returned HTTP 200 |

## Required assessment rules
- Api.0001, Binding.0006, Feature.0001-0008, Feature.1000 (System.Web, OWIN, serialization, messaging APIs): resolved by the W2 port; clean build and the residual sweep show no remaining usages.
- NuGet.0001, NuGet.0003, NuGet.0004: packages replaced or updated; no packages.config, no vulnerable packages.
- Project.0001, Project.0002: all projects SDK-style on net10.0.

## Exceptions
- The base build was not reproducible (MSB3644, missing .NET Framework 4.6.1 targeting pack), so test parity is against the 31-method base inventory.
- The MSMQ send path is verified statically only (no real queue available).
