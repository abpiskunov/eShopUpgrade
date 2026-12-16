# eShopLegacyMVC ported to ASP.NET Core net10.0

- `eShopLegacyMVC` is SDK-style `Microsoft.NET.Sdk.Web` on net10.0, and `eShopLegacyMVC.Test` is SDK-style net10.0 MSTest 4.5.3. All 31 tests pass.
- Host: `Program.cs` replaces Global.asax, Startup, App_Start and Autofac. Session start values (`MachineName`, `SessionStartTime`) and the log4net `activityid`/`requestinfo` context are set in middleware. `WebHelper.Configure` is called after `Build()`.
- Configuration lives in `appsettings.json`. `UseMockData=false` stays the committed default. Run smoke tests with the `UseMockData=true` environment variable.
- Connection strings gained `TrustServerCertificate=True`, which the current SQL client needs for LocalDB with encryption on by default.
- Application Insights (`Microsoft.ApplicationInsights.AspNetCore`) is registered only when `ApplicationInsights:ConnectionString` or `APPLICATIONINSIGHTS_CONNECTION_STRING` is set, because the SDK throws at startup without one.
- `GET api/files` returns the brand list as JSON. The MSMQ queue uses `MSMQ.Messaging` behind `INewItemQueue` with the same path, label and XML body.
- `FileService.Create()` was removed. The service is registered in DI and bound from the `Files` section.
- The error page is a new `ErrorController` (`/Error`).
- Newtonsoft.Json is no longer referenced. jQuery 3.7.1, jQuery.Validation 1.21.0 and the unobtrusive validation 4.0.0 files moved to `wwwroot/Scripts`.

## Identity database

Existing accounts keep their Identity v2 password hashes. Core Identity needs additive schema changes, which `Setup/IdentityCoreSchema.sql` applies. The script is idempotent and is never run at startup:

    sqlcmd -S "(localdb)\MSSQLLocalDB" -i Setup\IdentityCoreSchema.sql

Verified on LocalDB: after the script, an account with a v2 PBKDF2 hash signed in through `/Account/Login`, was redirected to `/`, and reached `/UserInfo` with 200.

## Not verified

- Real MSMQ send (no queue on this machine) and impersonation with service-account credentials.
- Catalog on SQL Server (`UseMockData=false`); the smoke runs used mock data.
- Registration flow and the WeatherService call.
