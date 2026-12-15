# eShopUpgrade: net10.0 upgrade summary

## Destination and scope

net10.0 (SDK 10.0.405), all 4 projects, no exclusions. No `global.json`, no `packages.config`, no `Web.config`.

| Project | SDK | Framework |
|---|---|---|
| eShopLegacy.Common | Microsoft.NET.Sdk | net10.0 |
| eShopLegacy.Utilities | Microsoft.NET.Sdk | net10.0 |
| eShopLegacyMVC | Microsoft.NET.Sdk.Web | net10.0 |
| eShopLegacyMVC.Test | Microsoft.NET.Sdk | net10.0 |

## Waves delivered

- W1: eShopLegacy.Common and eShopLegacy.Utilities (SDK-style, net10.0, BinaryFormatter use in Serializing.cs addressed).
- W2: eShopLegacyMVC (ASP.NET MVC 5/Web API/OWIN to ASP.NET Core MVC).
- W3: eShopLegacyMVC.Test (MSTest 4 stack).

## Packages (current versions)

Removed: Microsoft.AspNet.*, Microsoft.Owin*, Autofac.Mvc5/WebApi2, Microsoft.AspNet.Web.Optimization, Microsoft.ApplicationInsights.Web, System.Messaging.

Present in eShopLegacyMVC: Autofac.Extensions.DependencyInjection 10.0.0, EntityFramework 6.5.1, log4net 3.1.0, Microsoft.ApplicationInsights.AspNetCore 2.23.0, Newtonsoft.Json 13.0.3.
Test project: MSTest 4.5.3, Moq 4.21.0, Microsoft.NET.Test.Sdk 18.13.0.

## Decisions

The 12 interview decisions and the choices they recorded are in the planning spec (art_01M9W6TBBVKEGH2CDDCMQSQ3M0); per-task notes are under `by-task/`. Applied state: in-place port to ASP.NET Core MVC (`Program.cs`, `MapControllers` plus conventional route); Identity ported from OWIN; EF6 6.5.1 kept for data access; Application Insights via AspNetCore SDK; Web.Optimization bundling removed in favour of static assets; Autofac via `AutofacServiceProviderFactory`; ASP.NET Core session; log4net kept; legacy APIs (BinaryFormatter, MSMQ) replaced; MSTest/Moq on net10.0; single-target net10.0; plan checkpoint after the waves.

## Exceptions and advisories (non-blocking)

- log4net 3.1.0 raises NU1902 (moderate advisory GHSA-4f7c-pmjv-c25w); no patched version was adopted.
- CA1416 on `WindowsIdentity.RunImpersonated` in `FileService.cs` (Windows-only API).
- No `// STUB:` markers remain.

## Checks

- `dotnet restore eShopLegacyMVC.sln`: succeeds, no NU1202/NU1701.
- `dotnet build eShopLegacyMVC.sln -c Release`: 0 errors, 10 warnings.
- `dotnet test eShopLegacyMVC.sln -c Release`: 31 passed, 0 failed, 0 skipped.
- Grep for removed package families: no matches.
- App run (Development, `UseMockData=true`): `/`, `/Catalog`, `/Catalog/Details/1`, `/Catalog/Create`, `/Account/Login`, `/Account/Register`, `/Documents`, `/AspNetSession`, `/api/Brands`, `/api/Catalog` all 200; `/UserInfo` 302 to login.
- `/Pic/1` returns 404 as expected: `PicController` is attribute-routed at `items/{catalogItemId}/pic`, so `/Pic/1` matches no route (the conventional route would look for action `1`). `/items/1/pic` returns 200.
