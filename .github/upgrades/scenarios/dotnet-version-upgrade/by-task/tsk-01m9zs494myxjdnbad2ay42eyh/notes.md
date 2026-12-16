# Task 1: eShopLegacyMVC on ASP.NET Core net10.0 (catalog slice)

## Temporary exclusions (STUB:port markers, in `eShopLegacyMVC.csproj`)

- `Task2-identity`: Startup.cs, App_Start/Startup.Auth.cs, IdentityConfig.cs, Models/IdentityModels.cs, AccountViewModels.cs, AccountController, UserInfoController, WeatherService, Views/Account, Views/UserInfo, `_LoginPartial`, `Lockout`. `_Layout.cshtml` has `@* STUB:port Task2-identity *@` where `_LoginPartial` was rendered.
- `Task3-api-documents-session`: Controllers/WebApi, Controllers/Api, DocumentsController, AspNetSessionController, FileService, FileServiceConfiguration, Views/Documents, Views/AspNetSession.

Mechanism: `<Compile Remove>` for code, `<Content Remove>` plus `<None Include>` for `.cshtml`. Verified by build (no errors although excluded views use System.Web) and by inspecting the `RazorCompiledItemAttribute` metadata of the built assembly: only the Catalog and Shared views are compiled in. (A 404 on `/Account/Login` alone would only prove the endpoint is absent.)

Known limitation: the three `dbo.*.Sequence.sql` scripts start with a fixed `USE` of the default catalog, so a connection string pointing at a different database cannot be seeded. This is unchanged from the original.

When porting, delete the matching `ItemGroup` entries and restore the layout call. Notes for later tasks:

- Session values `MachineName` and `SessionStartTime` are stored as strings (`SessionStartMiddleware`).
- `Account/Login`, `Account/Register` and `AspNetSession/Index` already use `<partial name="_ValidationScriptsPartial" />`.
- Queue: `ICatalogItemQueue` with `InMemoryCatalogItemQueue` (DI singleton); swap the implementation for a real broker.
- Config is in `appsettings.json` (same keys as the old appSettings; connection strings under `ConnectionStrings`). Run with `UseMockData=true` (environment variable) to skip the database.
- EF6 uses `CatalogDBConfiguration` (code-based provider registration); it runs against LocalDB with `UseMockData=false`.
