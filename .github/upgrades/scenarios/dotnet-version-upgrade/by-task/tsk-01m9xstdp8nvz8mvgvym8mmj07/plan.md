# Wave 2 plan: eShopLegacyMVC + Test on net10.0 ASP.NET Core, libraries drop net472

Task tsk_01M9XSTDP8NVZ8MVGVYM8MMJ07 (role: wave). Repository rep_01M9XRVAJT2241PTRD101C8B9E (eShopUpgrade), planned at HEAD 9738089 (Wave 1 merged).

## Outcome

- eShopLegacyMVC is an SDK-style `Microsoft.NET.Sdk.Web` app on net10.0, ported in place to ASP.NET Core MVC with the same URLs and behaviour.
- eShopLegacyMVC.Test is SDK-style on net10.0 (MSTest 3.x + Moq) and every one of the 31 original test methods is present and passing.
- eShopLegacy.Common and eShopLegacy.Utilities target net10.0 only.

## Decisions this wave relies on (made by a person upstream; not re-asked)

- target-framework: net10.0 (work-item note "Agreed scope", explicit in request).
- aspnet-port-strategy: in-place rewrite of eShopLegacyMVC (no System.Web.Adapters, no side-by-side host).
- data-access: keep EF6, upgrade to EntityFramework 6.5.x (6.5.2 supports net10.0). EF Core is out of scope.
- identity-migration: ASP.NET Core Identity over the existing AspNetUsers schema with `PasswordHasherCompatibilityMode.IdentityV2`.
- msmq-replacement: `INewItemPublisher` backed by Experimental.System.Messaging (1.2.0 supports net10.0), sending to the `NewItemQueuePath` setting (Web.config line 27; CatalogController.cs lines 79-91).
  Note: the `migrating-to-msmq-messaging` skill recommends MSMQ.Messaging; the recorded decision names Experimental.System.Messaging, so the decision wins.
- test-framework: MSTest 3.x + Moq, keep every test case.
- baseline: waived (legacy net472 build not reproducible here: MSB3644).
- Out of scope: EF Core, Azure Service Bus.

## Evidence read in this session

- Common csproj: SDK-style, `net472;net10.0`, net472-only ItemGroup with System.ComponentModel.DataAnnotations, System.Text.Json 10.0.16 and Microsoft.NETFramework.ReferenceAssemblies 1.0.3. `Utilities/Serializing.cs` is already System.Text.Json (Wave 1).
- Utilities csproj: SDK-style, `net472;net10.0`; `WebHelper.cs` (static `UserAgent => HttpContext.Current.Request.UserAgent`) compiled only on net472 via `Compile Remove`; it is the only source file. Its one consumer is `eShopLegacyMVC/Views/Shared/_Layout.cshtml` lines 1 and 45.
- eShopLegacyMVC (legacy csproj + packages.config, 59 packages): Global.asax.cs (Autofac container, Session_Start writes MachineName/SessionStartTime, BeginRequest sets log4net LogicalThreadContext `activityid`/`requestinfo`, EF initializer when `UseMockData=false`); Startup.cs + App_Start/Startup.Auth.cs (OWIN cookie auth, LoginPath /Account/Login, SecurityStampValidator 30 min); App_Start/IdentityConfig.cs (user validator: non-alphanumeric names, unique email; password: length 6, non-letter-or-digit, digit, lower, upper; lockout 5 attempts / 5 min); BundleConfig, RouteConfig (attribute routes + `{controller=Catalog}/{action=Index}/{id?}`), WebApiConfig (`api/{controller}/{id}`), FilterConfig (HandleErrorAttribute); Modules/ApplicationModule.cs (ICatalogService mock singleton or CatalogService scoped, CatalogDBContext, CatalogDBInitializer scoped, CatalogItemHiLoGenerator singleton).
- Controllers: CatalogController (MSMQ send on Create, `Url.RouteUrl(GetPicRouteName, ..., Request.Url.Scheme)`), PicController (`[Route("items/{catalogItemId:int}/pic", Name="GetPicRouteTemplate")]`, `Server.MapPath("~/Pics")`), Api/CatalogController2 (`[Route("api")]` Json hello), WebApi/BrandsController (GET list, GET id, DELETE id), WebApi/FilesController (GET api/files streams `Serializing.SerializeJson`), AccountController (Login/Register/LogOff via OWIN managers), AspNetSessionController (session object `DemoItem`), DocumentsController (`OutputCache VaryByParam=filename`, `MimeMapping`, `Request.Files`), UserInfoController (`[Authorize]`).
- Services: FileService (`ConfigurationManager` `Files:*`, `WindowsIdentity.Impersonate`, `HttpFileCollectionBase`), WeatherService (Newtonsoft.Json, WebClient), CatalogService (EF6).
- Models: CatalogDBContext (`base("name=CatalogDBContext")`), CatalogDBInitializer (`ConfigurationManager`, `HostingEnvironment`, Setup/*.csv and CatalogItems.zip), IdentityModels (ApplicationUser : IdentityUser with ZipCode HTTP lookup, ApplicationDbContext : IdentityDbContext on `IdentityDBContext`).
- Config: Web.config (two connection strings, appSettings incl. UseMockData, UseCustomizationData, files:*, weather:ApiKey, NewItemQueuePath), ApplicationInsights.config (no key), log4Net.xml loaded by `[assembly: XmlConfigurator(ConfigFile="log4net.xml")]` in Properties/AssemblyInfo.cs.
- Views: 18 .cshtml using `@Styles.Render`/`@Scripts.Render` bundles, `HttpContext.Current.Session` and `WebHelper.UserAgent` in _Layout, Views/Web.config namespaces.
- Test (legacy csproj, MSTest 2.2.10, Moq 4.20.72, Microsoft.AspNet.Mvc 5.2.7): 31 test methods: CatalogControllerTest 9, PicControllerTest 3 (mocks HttpContextBase/HttpServerUtilityBase), CatalogDBContextTest 5 (InMemoryCatalogDBContext subclass), CatalogItemTest 9, FileServiceTest 5 (mocks HttpFileCollectionBase/HttpPostedFileBase); plus DbSetExtensions.cs.
- Package availability for net10.0 (get_dotnet_package_version): EntityFramework 6.5.2, Experimental.System.Messaging 1.2.0, log4net 3.6.0, Microsoft.ApplicationInsights.AspNetCore 3.2.0, MSTest.TestFramework latest 4.5.3 (decision pins 3.x). ASP.NET Core Identity types come from the Microsoft.AspNetCore.App shared framework; no EF Core package is needed.
- search_memory: no exclusion recorded (pinned note says no exclusions).

## Why the wave splits where it does

- The MVC port is one step. Every MVC source file and view depends on System.Web, OWIN, Identity 2, Web API 2 or Autofac.Mvc5, none of which compile on net10.0. A net10.0 project cannot hold an unported file, so a partial port either does not build or ships with features cut out (for example login) behind stubs on the default branch. Neither is acceptable for a wave whose outcome is "same behaviour".
- The Test project goes with the MVC port (scenario rule: tests travel with the code they validate). Its tests consume MVC surface that the port changes (HttpStatusCodeResult, HttpNotFoundResult, RedirectToRouteResult, HttpServerUtilityBase via PicController, HttpFileCollectionBase via FileService.UploadFile, CatalogDBContext constructor), so they must compile together, and `dotnet build eShopLegacyMVC.sln` would fail between two separate merges.
- A net472 SDK-style conversion of the web project before the port is not planned: the decision is an in-place rewrite to Microsoft.NET.Sdk.Web, an SDK-style net472 web project needs a third-party SDK, and net472 builds cannot be verified here (baseline waived).
- Dropping net472 from Common and Utilities is a separate, small, independently reviewable change. It must follow the port: until MVC and Test are on net10.0 they consume the net472 builds, and `WebHelper` is used by _Layout until the port replaces it.
- Final validation of the whole upgrade is owned by the parent's final validation Stage, not this wave.

## Steps

### Step 0: eShopLegacyMVC and eShopLegacyMVC.Test run on net10.0 ASP.NET Core with all tests passing (delivery, modify)

Owns eShopLegacyMVC/** (all files), eShopLegacyMVC.Test/** and eShopLegacyMVC.sln. Does not touch eShopLegacy.Common or eShopLegacy.Utilities.

Approach:
- Verify SDK 10 (validate_dotnet_sdk). Replace eShopLegacyMVC.csproj with `<Project Sdk="Microsoft.NET.Sdk.Web">` net10.0; delete packages.config, Global.asax(.cs), Startup.cs, App_Start/*, Web.config, Web.Debug/Release.config, Views/Web.config, ApplicationInsights.config, Properties/AssemblyInfo.cs (or keep with GenerateAssemblyInfo=false). Packages only as needed: EntityFramework 6.5.x, Experimental.System.Messaging, log4net 3.x, Microsoft.ApplicationInsights.AspNetCore, Newtonsoft.Json 13.x (WeatherService). Drop Autofac*, Microsoft.AspNet.*, Owin*, WebGrease, Antlr, bundling, System.* polyfills (NuGet.0003), Microsoft.Net.Compilers, CodeDom.
- Program.cs: built-in DI mirroring ApplicationModule lifetimes (mock: singleton; real: scoped CatalogService, scoped CatalogDBContext and CatalogDBInitializer, singleton HiLo generator); EF6 initializer when UseMockData=false; distributed memory cache + session with middleware that sets MachineName/SessionStartTime on first use; log4net configured from log4Net.xml plus middleware setting `activityid`/`requestinfo`; exception handler to Views/Shared/Error; static files; routes as before.
- appsettings.json holds connection strings and appSettings keys; replace every ConfigurationManager read with IConfiguration/options. CatalogDBContext and ApplicationDbContext take the connection string explicitly; EF6 provider registered in code (DbConfiguration) since there is no app.config section.
- Static assets (Content, Scripts, fonts, Pics, favicon.ico) move to wwwroot; _Layout uses explicit link/script tags for the old bundles; PicController reads Pics via IWebHostEnvironment; _Layout reads session values via Context.Session and the user agent from the request header (no WebHelper).
- Web API controllers become ASP.NET Core controllers on the same routes (api/brands, api/brands/{id}, DELETE api/brands/{id}, api/files, api). Keep PascalCase JSON (Web API 2 used Newtonsoft default naming): set PropertyNamingPolicy = null.
- Identity: ASP.NET Core Identity with a custom EF6-backed user store (IUserPasswordStore, IUserEmailStore, IUserSecurityStampStore, IUserLockoutStore at least) mapped to the existing Identity 2 tables (AspNetUsers etc.), V2 hasher compatibility, same password/user/lockout rules, cookie LoginPath /Account/Login, security stamp validation 30 min. Never alter existing tables. Existing auth cookies are invalidated by the host change (accepted).
- MSMQ: INewItemPublisher + implementation over Experimental.System.Messaging, XmlMessageFormatter of CatalogItem, label "New catalog item", path from NewItemQueuePath; CatalogController depends on the interface.
- FileService: WindowsIdentity.RunImpersonated, IFormFileCollection; Documents: FileExtensionContentTypeProvider, output caching vary by filename.
- Tests: SDK-style net10.0, MSTest 3.x (highest 3.x), Microsoft.NET.Test.Sdk, Moq 4.20.72; rewrite assertions to ASP.NET Core result types and mocks (IWebHostEnvironment, IFormFile, INewItemPublisher) keeping every test method name and intent.

### Step 1: eShopLegacy.Common and eShopLegacy.Utilities target net10.0 only (delivery, modify; depends on step 0)

Owns eShopLegacy.Common/eShopLegacy.Common.csproj, eShopLegacy.Utilities/eShopLegacy.Utilities.csproj and eShopLegacy.Utilities/WebHelper.cs.

Approach: set `<TargetFramework>net10.0</TargetFramework>` in both; remove the net472 ItemGroups (DataAnnotations reference, System.Text.Json, Microsoft.NETFramework.ReferenceAssemblies, System.Web) and the `Compile Remove` condition; delete WebHelper.cs (net472-only, no consumer after step 0). Keep the Utilities project and its references. Build and test the solution.

## Acceptance for this wave

See the plan artifact's acceptanceCriteria; they are restated in each step intent.
