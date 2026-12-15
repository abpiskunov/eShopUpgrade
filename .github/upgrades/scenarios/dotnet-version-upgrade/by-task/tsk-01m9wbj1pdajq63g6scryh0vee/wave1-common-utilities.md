# Wave 1: Common and Utilities on net10.0

Both projects are SDK-style, `net10.0`, with AssemblyName/RootNamespace unchanged and `GenerateAssemblyInfo=false` (existing AssemblyInfo.cs kept).

## Contract for Wave 2 (eShopLegacyMVC)
- `eShopLegacy.Common` has one package, EntityFramework 6.5.2. Its App.config and packages.config are removed. EF config (connection factory/provider) must move to the web app.
- `eShopLegacy.Utilities` uses `FrameworkReference Microsoft.AspNetCore.App`. `WebHelper.UserAgent` reads the static `WebHelper.HttpContextAccessor`. Wave 2 must call `AddHttpContextAccessor()` and assign it at startup, otherwise `UserAgent` returns null.
- `Serializing.SerializeBinary`/`DeserializeBinary` keep their signatures but use System.Text.Json. Wire-format change: GET api/files returns JSON bytes. `DeserializeBinary` returns a boxed `JsonElement`, not the original type; callers that cast must deserialize to a concrete type.
- `using System.Web;` was removed from the Models files.

## Evidence
`dotnet build` of each project: 0 warnings, 0 errors (no NU1701).
