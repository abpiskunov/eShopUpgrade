# W2 T1: eShopLegacyMVC ported to ASP.NET Core (net10.0)

- `eShopLegacyMVC.csproj` is `Microsoft.NET.Sdk.Web`, net10.0. Packages: EntityFramework 6.5.1, Autofac.Extensions.DependencyInjection 10.0.0, log4net 3.1.0 (NU1902 advisory warning), Microsoft.ApplicationInsights.AspNetCore 2.23.0, Newtonsoft.Json 13.0.3.
- Config moved to `appsettings.json` (connection strings gained `TrustServerCertificate=True` for Microsoft.Data.SqlClient; `Files:*`, `Weather:ApiKey`, `NewItemQueuePath`, `UseMockData=false`). `appsettings.Development.json` points `Files:BasePath` at the local `Files` folder.
- Static files are under `wwwroot` (Content, Scripts, fonts, Images, Pics, favicon).
- MSMQ is behind `INewItemQueue` (`LoggingNewItemQueue` only logs).
- API JSON keeps PascalCase property names; `FilesController` returns JSON.
- Identity stubs for Task 2 to replace (grep `STUB:`): `Controllers/AccountController.cs`, `Models/IdentityModels.cs` (two markers), cookie-auth placeholder in `Program.cs`. Login/Register/LogOff POSTs return 501.
- `eShopLegacyMVC.Test` is untouched and no longer compiles against these types (W3). `CatalogController` now takes `(ICatalogService, INewItemQueue)`; `PicController` takes `(ICatalogService, IWebHostEnvironment)`.
