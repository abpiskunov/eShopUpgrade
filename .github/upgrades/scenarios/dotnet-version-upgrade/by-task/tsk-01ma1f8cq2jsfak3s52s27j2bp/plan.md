# Wave 1 plan: eShopLegacyMVC ported to ASP.NET Core MVC on net10.0

Task tsk_01MA1F8CQ2JSFAK3S52S27J2BP (wave stage). Repository eShopUpgrade, base `e2e-graph2` at e28d063, where wave 0 is merged.

## Decisions relied on (recorded earlier, not re-asked)

- The target is **net10.0** (pinned note "Decision: eShopUpgrade to net10.0; assessment list", key `target-framework`). All 4 projects are in scope, with no exclusions.
- These interview answers were recorded on the upgrade planning Stage tsk_01MA1ED1PK4CB9H4PR69KMF19K:

| Key | Answer |
| --- | --- |
| `aspnet-port-strategy` | full in-place port |
| `ef-strategy` | keep EF6, upgraded to 6.5 |
| `identity-di-strategy` | ASP.NET Core Identity and built-in DI |
| `identity-store-strategy` | Identity on the EF Core store over the existing IdentityDb, plus a schema-upgrade SQL script, with V2 hashes kept |
| `messaging-strategy` | an MSMQ package for .NET |
| `binaryformatter-strategy` | System.Text.Json |
| `sdk-conversion` | `convert_project_to_sdk_style`, then review |
| `test-framework` | MSTest + Moq; the test project is wave 2 |
| `plan-checkpoint` | Proceed |

## Evidence read

- The wave 0 code:
  - `eShopLegacy.Common` is net10.0 with EF 6.5.2.
  - `eShopLegacy.Utilities` is net10.0 with the `Microsoft.AspNetCore.App` framework reference.
  - `WebHelper.HttpContextAccessor` is a static property the host must set.
  - `Serializing.SerializeBinary` returns a System.Text.Json stream.
- eShopLegacyMVC sources:
  - Global.asax.cs: Autofac, filters, routes, bundles, EF initializer, Session_Start and log4net BeginRequest.
  - Startup.cs and App_Start/*.
  - ApplicationModule (Autofac).
  - IdentityModels, IdentityConfig, Startup.Auth and AccountController (Identity 2 / OWIN).
  - CatalogController: MSMQ through `System.Messaging`, `Bind(Exclude)` and `Request.Url`.
  - PicController (`Server.MapPath`).
  - DocumentsController (`OutputCache`, `MimeMapping`, `Request.Files`).
  - FileService (`ConfigurationManager`, `WindowsIdentity.Impersonate`).
  - CatalogDBInitializer (`ConfigurationManager`, `HostingEnvironment`).
  - The Web API controllers (`ApiController`, `HttpResponseMessage`).
  - WeatherService, which depends on `ApplicationUser` and has no callers.
  - Views: `Scripts/Styles.Render` in 6 views, `HttpContext.Current.Session` in `_Layout`, `GetUserName` in `_LoginPartial` and `HandleErrorInfo` in `Lockout`.
  - Web.config and packages.config (57 packages).
- Assessment `issues project=eShopLegacyMVC`: 20 rules, 16 required, 364 places. I also read `places` for NuGet.0001, NuGet.0002, Api.0003, Feature.* and `category=security`.
- `get_supported_package_version` for net10.0 returned these versions. MSMQ.Messaging restores for net10.0, so messaging does not need its own research step.

| Package | Version |
| --- | --- |
| MSMQ.Messaging | 1.0.4 |
| log4net | 3.6.0 |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.16 |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.16 |
| Microsoft.ApplicationInsights.AspNetCore | 3.2.0 |
| Microsoft.Extensions.Logging.Log4Net.AspNetCore | 10.0.0 |
| Newtonsoft.Json | 13.0.4 |

## Shape and why

This is an in-place port of one ASP.NET MVC 5 project. Nothing compiles on net10.0 until the project file, host, controllers and views have all moved together, because the Razor views are compiled at build time. That rules out a split by layer: the views, controllers and host cannot each be checked on their own.

The split I chose is the one boundary that is genuinely independent: **ASP.NET Identity**.

- It has its own packages (EF Core Identity) and its own database (IdentityDb).
- It carries its own risk: the schema-upgrade SQL and V2 hash compatibility, which need their own review and may need retries.
- Its files are self-contained: `IdentityConfig.cs`, `Startup.Auth.cs`, `IdentityModels.cs`, `AccountController.cs`, plus `WeatherService.cs`, which uses `ApplicationUser`.

Step 0 temporarily excludes those 5 files from compilation, behind a searchable `<!-- STUB:identity ... -->` marker in the csproj. Step 0 therefore builds and runs on its own, and step 1 removes the marker. This follows the scenario's stub rule: a temporary measure is searchable and has a planned follow-up that removes it.

I left the MSMQ replacement, EF6 configuration, views and wwwroot inside step 0:
- MSMQ.Messaging is confirmed for net10.0, so it cannot block independently.
- EF6 configuration and DI are small and coupled to Program.cs.
- The views have to compile with the controllers.

Rejected alternatives:
- One task for everything: a larger change to review, and the Identity schema risk would hold up the whole port on retry.
- Five tasks by area, as the investigation suggested: the intermediate states would not compile, and Program.cs and the csproj would be shared across tasks.

## Steps

| # | Title | Kind / role | Depends on | Brief |
| --- | --- | --- | --- | --- |
| 0 | eShopLegacyMVC runs as ASP.NET Core MVC on net10.0 (all but Identity) | task / delivery, modify | none | `core-port.md` |
| 1 | ASP.NET Core Identity on EF Core over the existing IdentityDb | task / delivery, modify | 0 | `identity.md` |

### Step 0: core port

- Converts the project to SDK-style `Microsoft.NET.Sdk.Web` on net10.0 and settles the final package set: EF 6.5.2, log4net 3.6.0, MSMQ.Messaging 1.0.4, and AI.AspNetCore. It removes all incompatible packages and the packages the framework now provides.
- Program.cs replaces Global.asax, Startup.cs and App_Start: configuration moves to appsettings.json, built-in DI replaces Autofac, and it adds the code-based EF6 `DbConfiguration`, the initializer, endpoint routing, error handling, session plus the Session_Start middleware, log4net with request context, the `WebHelper` accessor, Application Insights and output caching.
- Ports all non-Identity controllers, the Web API on `ControllerBase` (`api/files` returns JSON), FileService, PicController, CatalogDBInitializer and MSMQ.
- Ports all views and adds `_ViewImports`. Static assets move to wwwroot, with jQuery at 3.7.1 and jQuery Validation at 1.21.0 as committed files.
- Owns these findings: Project.0001, Project.0002, Api.0001, Api.0002, Api.0003 (review), NuGet.0001, NuGet.0002, NuGet.0003, NuGet.0004, Binding.0006, Binding.0007 (redirects removed), Feature.0001, Feature.0002, Feature.0003, Feature.0004, Feature.0006, Feature.0008 and Feature.1000.
- Proven by: a build of `eShopLegacyMVC.csproj` with 0 errors, a clean `--vulnerable` check, and a `dotnet run` with mock data in which `/`, `/items/1/pic`, `/AspNetSession`, `/api/brands`, `/api/files` (JSON) and `/api` return 200.

### Step 1: Identity

- Removes the STUB exclusion.
- Ports ApplicationUser and the context to the EF Core `IdentityDbContext`, and registers `AddIdentity` with the old password, lockout, cookie and security-stamp settings.
- Ports AccountController to `UserManager`/`SignInManager`, deletes IdentityConfig and Startup.Auth, and restores WeatherService.
- Adds `Setup/IdentitySchemaUpgrade.sql`: idempotent and additive. It adds the normalized columns, concurrency stamps, `ProviderDisplayName`, `AspNetRoleClaims` and `AspNetUserTokens`, plus the indexes and backfill. `LockoutEnd` is mapped to `LockoutEndDateUtc`, or added and copied.
- Adds a guarded `EnsureCreated` for fresh databases.
- Owns these findings: Feature.0005 and Feature.0007, plus the wave-wide final grep for forbidden references.
- Proven by: a build with 0 errors, the greps, a V2-hash verification check, a vulnerable-package check, `/Account/Login` returning 200, and `/UserInfo` returning 302 to login. The database paths run only if LocalDB is present.

## Finding ownership

Each required finding on eShopLegacyMVC belongs to exactly one step:

| Finding | Owning step |
| --- | --- |
| Project.0001, Project.0002 | 0 |
| Api.0001 | 0 |
| NuGet.0001, NuGet.0003, NuGet.0004 | 0 |
| Binding.0006 | 0 |
| Feature.0001, Feature.0002, Feature.0003, Feature.0004, Feature.0006, Feature.0008, Feature.1000 | 0 |
| Feature.0005, Feature.0007 | 1 |

The OWIN `Startup.cs` file is deleted in step 0 as part of the host replacement. Feature.0007 still belongs to step 1, which removes `Startup.Auth.cs` and verifies that no OWIN reference remains. The potential findings (Api.0002, Api.0003, NuGet.0002, Binding.0007) are handled in step 0. No finding is left out.

## Risks and what will not be proven

- LocalDB and the MSMQ queue may be absent on the build machine. The steps prove the build and startup with `UseMockData=true`. Queue sends, catalog DB seeding and Identity DB paths are exercised only if those services exist, and each step's report says what was not exercised.
- Between steps 0 and 1, login, registration and `/UserInfo` do not work. Both steps belong to the same wave, so they are reviewed as a pair.
- `eShopLegacyMVC.Test` stays on net472 and does not build against the ported app until wave 2. Neither step builds the solution.

## Acceptance for this wave

These match the wave intent:

- The csproj is `Microsoft.NET.Sdk.Web` on net10.0, and there is no `packages.config`.
- The build has 0 errors.
- There are no System.Web, Owin, Autofac or System.Messaging references.
- `Global.asax` is gone and `Program.cs` holds the startup.
- Identity runs on Core Identity with the EF Core store, and the schema SQL is committed.
- EF6 is 6.5.x with code-based configuration.
- No NuGet.0001 or NuGet.0003 package remains.
- The security minimums are met: log4net 3.3.0 or later, Newtonsoft.Json 13.0.1 or later if present, jQuery 3.7.1 or later, jQuery Validation 1.21.0 or later, and Identity.Owin removed.
- No vulnerable packages remain and no binding redirects remain.
- The app starts, and `/` and `api/files` return 200 with JSON brands.
- The libraries and the test project are untouched.
