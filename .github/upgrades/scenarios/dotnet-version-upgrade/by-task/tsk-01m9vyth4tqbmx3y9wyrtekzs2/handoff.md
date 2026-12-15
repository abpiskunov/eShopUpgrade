# Handoff: Wave 2 step 1 -> Identity task and Wave 3

## Public signatures the tests rely on
- `CatalogController(ICatalogService, INewItemQueue = null)`; `PicController(ICatalogService, IWebHostEnvironment = null)`; `FileService(FileServiceConfiguration)` (still throws `ArgumentNullException` on null). The one-argument constructors still compile.
- Controller actions return `ActionResult`; `[Bind(Exclude=...)]` became an include list on Create/Edit (no `PictureUri`, `CatalogType`, `CatalogBrand`).
- `FileService.UploadFile(IFormFileCollection)` replaces `HttpFileCollectionBase`; `FileService.Create()` was removed.
- `PicController` reads `wwwroot/Pics` through `IWebHostEnvironment` (no `Server.MapPath`); route `items/{catalogItemId:int}/pic` and name `GetPicRouteTemplate` are unchanged.
- `WeatherService.GetUserCurrentTemperature(int? zipCode, bool celsius)` replaces the `ApplicationUser` parameter.
- `ApplicationModule(bool useMockData, string catalogConnectionString = null)`.
- `CatalogDBContext()` uses connection name `CatalogDBContext`; `CatalogDBContext(string nameOrConnectionString)` added. EF6 is configured in code by `CatalogDbConfiguration` (App.config is not read).
- `CatalogDBInitializer(CatalogItemHiLoGenerator, IWebHostEnvironment, IConfiguration)`.
- New: `INewItemQueue` (`MsmqNewItemQueue` on Windows, `NullNewItemQueue` elsewhere).

## Config
`appsettings.json` holds the connection strings, `UseMockData`, `UseCustomizationData`, `NewItemQueuePath`, `Weather:ApiKey` and the `Files` section (`BasePath`, `ServiceAccountUsername` — legacy key was `ServiceAccountId`, `ServiceAccountDomain`, `ServiceAccountPassword`). Application Insights is enabled only when `ApplicationInsights:ConnectionString` (or `APPLICATIONINSIGHTS_CONNECTION_STRING`) is set, because it throws at startup otherwise. Static assets live in `wwwroot` (`Content`, `Scripts`, `fonts`, `Pics`, `images` — lowercase to match CSS).

## Stubs (all owned by step 2, the Identity task)
- `eShopLegacyMVC.csproj`: `Compile Remove` for `Controllers/AccountController.cs`, `App_Start/IdentityConfig.cs`, `App_Start/Startup.Auth.cs`, `Models/IdentityModels.cs`, `Models/AccountViewModels.cs`; `Views/Account/**` and `Views/Shared/Lockout.cshtml` are `None`.
- `Views/Shared/_LoginPartial.cshtml`: uses `User.Identity`; its Account links render empty until the actions exist.
- `Program.cs`: placeholder cookie auth with `LoginPath=/Account/Login`; replace with ASP.NET Core Identity. The smoke script should be extended with Account routes.

## Windows-only APIs
`FileService` impersonation (`WindowsIdentity.RunImpersonated`, `LogonUser`; guarded with `OperatingSystem.IsWindows()`), `MsmqNewItemQueue` (MSMQ.Messaging, `[SupportedOSPlatform("windows")]`), EF6 LocalDB default connection.

## Running
See `README.md` in this folder for `smoke-routes.ps1`.
