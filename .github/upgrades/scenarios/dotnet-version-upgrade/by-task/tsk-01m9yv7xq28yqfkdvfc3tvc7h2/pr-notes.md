# Wave 1: Common and Utilities to SDK-style net472;net10.0

- Common and Utilities are SDK-style, `TargetFrameworks=net472;net10.0`. EntityFramework 6.5.2; System.Text.Json 10.0.16 for net472 only (inbox on net10.0).
- `Serializing.SerializeBinary` now writes JSON with System.Text.Json (runtime type, stream at position 0). **GET `api/files` now returns JSON** instead of BinaryFormatter output. `DeserializeBinary` returns a `JsonElement`.
- `WebHelper.UserAgent`:
  - net472: unchanged, `HttpContext.Current.Request.UserAgent`.
  - net10.0: `FrameworkReference Microsoft.AspNetCore.App`; reads `IHttpContextAccessor.HttpContext.Request.Headers["User-Agent"]`.
  - **Wave 2 must** call `builder.Services.AddHttpContextAccessor()` and, after `Build()`, `WebHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>())`. Until then `UserAgent` returns null.
- Removed: `packages.config`, `App.config` (unused EF section), both `AssemblyInfo.cs` (SDK generates attributes), unused `using System.Web;` in Common models.
- eShopLegacyMVC and eShopLegacyMVC.Test are untouched.
