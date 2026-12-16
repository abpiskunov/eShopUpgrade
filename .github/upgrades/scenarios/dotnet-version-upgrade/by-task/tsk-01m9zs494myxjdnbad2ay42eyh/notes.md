# Task 1: eShopLegacyMVC on ASP.NET Core net10.0 (catalog slice)

## Temporary exclusions (STUB:port markers, in `eShopLegacyMVC.csproj`)

- `Task2-identity`: Startup.cs, App_Start/Startup.Auth.cs, IdentityConfig.cs, Models/IdentityModels.cs, AccountViewModels.cs, AccountController, UserInfoController, WeatherService, Views/Account, Views/UserInfo, `_LoginPartial`, `Lockout`. `_Layout.cshtml` has `@* STUB:port Task2-identity *@` where `_LoginPartial` was rendered.
- `Task3-api-documents-session`: Controllers/WebApi, Controllers/Api, DocumentsController, AspNetSessionController, FileService, FileServiceConfiguration, Views/Documents, Views/AspNetSession.

Mechanism: `<Compile Remove>` for code, `<Content Remove>` plus `<None Include>` for `.cshtml`. Verified: the build has no errors, and `GET /Account/Login` returns 404 at runtime (the views are not compiled in).

When porting, delete the matching `ItemGroup` entries and restore the layout call. Notes for later tasks:

- Session values `MachineName` and `SessionStartTime` are stored as strings (`SessionStartMiddleware`).
- `Account/Login`, `Account/Register` and `AspNetSession/Index` already use `<partial name="_ValidationScriptsPartial" />`.
- Queue: `ICatalogItemQueue` with `InMemoryCatalogItemQueue` (DI singleton); swap the implementation for a real broker.
- Config is in `appsettings.json` (same keys as the old appSettings; connection strings under `ConnectionStrings`). Run with `UseMockData=true` (environment variable) to skip the database.
- EF6 uses `CatalogDBConfiguration` (code-based provider registration); it runs against LocalDB with `UseMockData=false`.
