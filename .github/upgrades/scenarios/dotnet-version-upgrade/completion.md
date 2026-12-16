# eShopUpgrade: .NET 10 upgrade completion

## Destination and scope

- Destination: **net10.0**.
- In scope, no exclusions: `eShopLegacy.Common`, `eShopLegacy.Utilities`, `eShopLegacyMVC`, `eShopLegacyMVC.Test`.

## Interview decisions

- aspnet-port-strategy: in-place ASP.NET Core MVC port
- common-utilities-tfm: multi-target, then consolidate
- binaryformatter-replacement: System.Text.Json
- msmq-replacement: MSMQ.Messaging behind an interface
- auth-identity-migration: ASP.NET Core Identity on EF Core over the existing IdentityDb tables
- catalog-data-access: EF6 6.5.x
- mstest-upgrade: latest MSTest + Microsoft.NET.Test.Sdk
- telemetry: Microsoft.ApplicationInsights.AspNetCore

## Waves delivered

1. Wave 1 (PR #34): Common and Utilities to SDK-style, multi-targeting `net472;net10.0`; BinaryFormatter replaced by JSON.
2. Wave 2 (PR #35): `eShopLegacyMVC` ported to ASP.NET Core (`Microsoft.NET.Sdk.Web`) and `eShopLegacyMVC.Test` moved to net10.0 with MSTest.
3. Wave 3 (PR #36): Common and Utilities consolidated to `net10.0` only.

## Exception

- **Feature.0004** (classic EF initialization) remains by design: the interview chose EF6 6.5.x (catalog-data-access), so `CatalogDbConfiguration` and `Database.SetInitializer` stay (`eShopLegacyMVC/Program.cs`, `Models/Infrastructure/CatalogDbConfiguration.cs`). It builds and its tests pass on net10.0.

## Checks (HEAD 6ddefbe of `e2e-assess1`)

- Target conformance: all four csproj are SDK-style (MVC uses `Microsoft.NET.Sdk.Web`) with `TargetFramework` `net10.0`; `git ls-files` shows no `packages.config`, `Global.asax`, `App_Start` or `Web.config`.
- `dotnet build eShopLegacyMVC.sln`: 0 errors, 0 warnings.
- `dotnet test eShopLegacyMVC.sln`: 31 passed, 0 failed, 0 skipped (baseline 40c861dd has 31 tests).
- Residual sweep of tracked `*.cs`, `*.cshtml`, `*.csproj`, `*.json`, `*.config`: no `BinaryFormatter`, `System.Web`, `System.Messaging`, `Microsoft.Owin`, `Autofac.Mvc`, `Newtonsoft`, `Identity.Owin`, `// STUB:` or TODO.
- Security: log4net 3.6.0; Newtonsoft.Json absent; jQuery 3.7.1 and jQuery Validation 1.21.0 under `wwwroot/Scripts`.
- Runtime with `UseMockData=true` (`dotnet eShopLegacyMVC.dll`): `/`, `/Catalog/Create`, `/Catalog/Details/1`, `/Catalog/Edit/1`, `/Catalog/Delete/1`, `/api/brands`, `/api/files`, `/Account/Login`, `/Account/Register` all return 200.

## Not verified by any wave

- Real MSMQ send
- Catalog against SQL Server (`UseMockData=false`)
- Registration submit flow
- WeatherService call
