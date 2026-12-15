# Wave 1: Common and Utilities on net10.0

Both projects are SDK-style, `net10.0`, with AssemblyName/RootNamespace unchanged and `GenerateAssemblyInfo=false` (existing AssemblyInfo.cs kept).

## Contract for Wave 2 (eShopLegacyMVC)
- `eShopLegacy.Common` has one package, EntityFramework 6.5.2. Its App.config and packages.config are removed. EF config (connection factory/provider) must move to the web app.
- `eShopLegacy.Utilities` uses `FrameworkReference Microsoft.AspNetCore.App`. `WebHelper.UserAgent` reads the request header through `HttpContextAccessor`. Wave 2 only needs `builder.Services.AddHttpContextAccessor()`; no manual assignment. Outside a request `UserAgent` returns null.
- `Serializing.SerializeBinary`/`DeserializeBinary` keep their signatures but use System.Text.Json. Wire-format change: GET api/files returns JSON bytes. `DeserializeBinary` always returns a boxed `JsonElement` (JSON null gives a `JsonElement` of kind Null), not the original type; callers that cast must deserialize to a concrete type.
- `using System.Web;` was removed from the Models files.

## Expected build break

eShopLegacyMVC (and its Test project) cannot build against these net10.0 libraries until Wave 2 migrates them; solution-level builds fail until then.

## Evidence
`dotnet build` of each project: 0 warnings, 0 errors (no NU1701).

Scratch net10.0 console check (outside repo, deleted): SerializeBinary position 0 and bytes `[{"Id":1,"Brand":"Azure"}]`; DeserializeBinary from end of stream gives JsonElement Array, and `null` gives JsonElement Null; UserAgent is null without a context and `Wave1Smoke/1.0` with AddHttpContextAccessor and a populated context.
