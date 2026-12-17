# Wave 3 plan: eShopLegacyMVC and eShopLegacyMVC.Test on ASP.NET Core net10.0, libraries drop net461

Task `tsk_01MA1927YZCK6TJ3BDJDXJKT1E` (wave Stage, scenario `dotnet-version-upgrade`, target
`net10.0`).

## Evidence read

- Repository at `e5590e2` (`e2e-graph1`, waves 1 and 2 merged): `eShopLegacy.Common` and
  `eShopLegacy.Utilities` are SDK-style `net461;net10.0`; the only `NETFRAMEWORK` code is in
  `eShopLegacy.Common/Utilities/Serializing.cs` (BinaryFormatter branches) and the Common
  csproj has one net461-conditioned `ItemGroup`.
- `eShopLegacyMVC` (old-style net472 MVC5 + Web API 2 + OWIN + Autofac + ASP.NET Identity 2
  + EF6 + System.Messaging + System.Web.Optimization) and `eShopLegacyMVC.Test` (old-style
  net472 MSTest 2.2.10 + Moq, `ProjectReference` to `eShopLegacyMVC` and
  `eShopLegacy.Common`). Read: `Global.asax.cs`, `Startup.cs`, `App_Start/*`,
  `Modules/ApplicationModule.cs`, `Models/IdentityModels.cs`,
  `Controllers/WebApi/FilesController.cs`, `Web.config` keys, `packages.config` of both,
  the test csproj, and a grep of `HttpContext`, `Session`, `ConfigurationManager`,
  `Server.MapPath`, `Request.Files`, `Authorize`, `Styles/Scripts.Render`, `Newtonsoft`.
- Assessment: `places rule=NuGet.0004` (5 places, all in `eShopLegacyMVC.csproj`: jQuery
  3.3.1 -> 3.7.1, jQuery.Validation 1.17.0 -> 1.21.0, Newtonsoft.Json 12.0.1 -> 13.0.1
  lowest fixed, log4net 2.0.8 -> 3.3.0 lowest fixed, Microsoft.AspNet.Identity.Owin 2.2.3 no
  supported version); `issues project=eShopLegacyMVC.Test` (Api.0001 31, NuGet.0003 5,
  Binding.0006 1, Project.0001/0002 required).
- Package checks (`get_supported_package_version`, net10.0): `MSMQ.Messaging` 1.0.4,
  `log4net` 3.6.0, `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.16.

## Decisions relied on (recorded earlier, not asked again)

- `aspnet-port-strategy`: in-place rewrite to native ASP.NET Core; no adapters, no YARP.
- `data-access`: keep EF6 6.5.x for `CatalogDBContext`.
- `identity-auth`: ASP.NET Core Identity with EF Core stores.
- `messaging`: keep MSMQ via a Windows-only .NET package (`MSMQ.Messaging` 1.0.4 resolves).
- `test-coverage`: MSTest, port tests, all must pass.
- `binaryformatter-replacement`: System.Text.Json; `api/files` returns JSON.
- `wave-transition`: web and test move together in this wave, which also drops `net461` from
  the libraries.

## Split

Two delivery Tasks.

1. **Port eShopLegacyMVC and eShopLegacyMVC.Test** (brief: `port-web-and-tests.md`). One
   change because the web project cannot be half MVC5 and half ASP.NET Core and still
   compile, and the test project references the web project, so the solution only builds
   when both have moved. Identity stays inside it: it is small here (Login, Register,
   LogOff, `[Authorize]` on `AccountController` and `UserInfoController`, `_LoginPartial`)
   and splitting it out would need temporary auth stubs in the first change. MSMQ is no
   longer an open package question (1.0.4 resolves for net10.0), so it needs no research
   step. The investigation's six-part order is kept as the Task's internal order, not as
   separate pull requests, since only the whole leaves a green build.
2. **Drop net461 from eShopLegacy.Common and eShopLegacy.Utilities** (brief:
   `drop-net461-libraries.md`). Different ownership (library projects) and review; it
   depends on step 1 because the net472 web and test projects consume the `net461` assets
   until they move.

## Acceptance for the wave

- `eShopLegacyMVC.csproj` uses `Microsoft.NET.Sdk.Web` with `net10.0`;
  `eShopLegacyMVC.Test.csproj`, `eShopLegacy.Common.csproj` and `eShopLegacy.Utilities.csproj`
  each target only `net10.0`. No `packages.config`, `Global.asax`, OWIN `Startup` or
  `System.Web` reference remains.
- `dotnet build eShopLegacyMVC.sln` succeeds; `dotnet test eShopLegacyMVC.sln` runs at least
  31 tests, all passing, none deleted/skipped/ignored without a recorded reason.
- Security: log4net >= 3.3.0, Newtonsoft.Json 13.0.3 (never below 13.0.1) or removed,
  served jQuery >= 3.7.1, jQuery Validation >= 1.21.0, `Microsoft.AspNet.Identity.Owin` gone;
  `dotnet list eShopLegacyMVC.sln package --vulnerable --include-transitive` clean.
- No NuGet.0001/NuGet.0003 package remains at its incompatible version in the web or test
  project.
- No `BinaryFormatter` anywhere; `GET api/files` returns JSON.
- EF6 6.5.x for catalog data; ASP.NET Core Identity with EF Core stores; new-item MSMQ
  message to `NewItemQueuePath`.
- `dotnet run --project eShopLegacyMVC` serves the catalog home page given a database, or
  `notes` says it could not be verified.

## Risks

- No database may be reachable in the delivery environment: the app-start check falls back
  to `UseMockData=true` or a recorded limitation.
- Existing Identity 2 databases do not match the ASP.NET Core Identity schema: documented
  manual migration, not automated.
- `MSMQ.Messaging` is Windows-only: the app keeps the same platform requirement it had.
