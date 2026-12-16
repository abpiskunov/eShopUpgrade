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
- Required assessment findings (`assessment_query issues severity=required`: 16 rules, 26 findings; `places` for Api.0001, NuGet.0004 and Binding.0006), cross-checked on HEAD by searching tracked `*.cs`, `*.cshtml`, `*.csproj`, `*.json`, `*.config` for each rule's pattern: 25 resolved, 1 exception (Feature.0004).
  - Api.0001: no `System.Web`, `HttpStatusCodeResult` or `HttpNotFoundResult` (0 matches).
  - Project.0001/0002: four SDK-style `net10.0` csproj. NuGet.0001/0003: no `packages.config`; no `Microsoft.AspNet.*`, WebGrease, Antlr3 or `Microsoft.Web.Infrastructure` references (0 matches).
  - NuGet.0004: no `Microsoft.AspNet.Identity.Owin`, no Newtonsoft.Json, log4net 3.6.0, jQuery 3.7.1, jQuery Validation 1.21.0.
  - Binding.0006: no `bindingRedirect`, and no `Web.config` or `app.config` tracked.
  - Feature.0001: no `System.Web.Optimization` or `BundleConfig`. Feature.0002/0003: no `RouteCollection`, `GlobalFilterCollection`, `RouteConfig` or `FilterConfig`.
  - Feature.0005: no `Microsoft.AspNet.Identity`; ASP.NET Core Identity packages are used instead. Feature.0006/0007: no Autofac or Owin usage (the only text hits were the words "following" and "Showing"). Feature.0008: no `System.Messaging`; `MSMQ.Messaging` is used. Feature.1000: no `Global.asax` or `HttpApplication`.
  - Feature.0004: `Database.SetInitializer` and `CatalogDbConfiguration` remain; see Exception.
- Runtime with `UseMockData=true` (`dotnet eShopLegacyMVC.dll`): `/`, `/Catalog/Create`, `/Catalog/Details/1`, `/Catalog/Edit/1`, `/Catalog/Delete/1`, `/api/brands`, `/api/files`, `/Account/Login`, `/Account/Register` all return 200.

## Not verified by any wave

- Real MSMQ send
- Catalog against SQL Server (`UseMockData=false`)
- Registration submit flow
- WeatherService call
