# Wave 1: Common and Utilities to SDK-style net472;net10.0

- Common and Utilities are SDK-style, `TargetFrameworks=net472;net10.0`. EntityFramework 6.5.2. The ComVisible(false) and Guid assembly attributes are preserved via AssemblyAttribute items.
- `Serializing.SerializeBinary` now writes JSON: System.Text.Json on net10.0; on net472 the inbox JavaScriptSerializer, because every System.Text.Json package version tried (4.7.2, 6.0.0, 8.0.5, 10.0.16) fails to load in the unchanged MVC app (its packages.config assembly versions and Web.config redirects do not cover the dependencies). Verified by calling the built FilesController.Get() against the MVC bin output: it returns `[{"Id":1,"Brand":"Azure"},...]`. GET `api/files` now returns JSON. `DeserializeBinary` returns a `JsonElement` (net10.0) or dictionaries/lists (net472).
- `WebHelper.UserAgent`:
  - net472: unchanged, `HttpContext.Current.Request.UserAgent`.
  - net10.0: `FrameworkReference Microsoft.AspNetCore.App`; reads `IHttpContextAccessor.HttpContext.Request.Headers["User-Agent"]`.
  - **Wave 2 must** call `builder.Services.AddHttpContextAccessor()` and, after `Build()`, `WebHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>())`. Until then `UserAgent` returns null.
- Removed: `packages.config`, `App.config` (unused EF section), both `AssemblyInfo.cs` (SDK generates attributes), unused `using System.Web;` in Common models.
- eShopLegacyMVC and eShopLegacyMVC.Test are untouched.
