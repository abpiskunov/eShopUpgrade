# W2 upgrade notes: eShopLegacy.Common / eShopLegacy.Utilities to net10.0

## Temporary net472 leg (W3 must remove it)
`eShopLegacy.Common`, `eShopLegacy.Utilities` and `eShopLegacy.Common.Test` now declare
`TargetFrameworks = net10.0;net472` (was net461 / net472). The net472 leg exists only so the
old-style `eShopLegacyMVC` and `eShopLegacyMVC.Test` still build via ProjectReference.
**W3: remove `net472` (and the net472-conditioned items and `#if NETFRAMEWORK` tests) once MVC is ported.**

## Packages
- EntityFramework 6.0.0 -> 6.5.1 (supports net10.0 and net472).
- `System.Text.Json` 10.0.16 added for the net472 leg only. 10.0.0-10.0.15 are flagged
  (GHSA-jhxf-6qff-p2jg, GHSA-mr7c-36pq-2g89), so 10.0.16 is the minimum.
- `dotnet list package --vulnerable --include-transitive` reports none for Common, Utilities and Common.Test.

## Serializing
BinaryFormatter is removed. `Serializing.SerializeBinary(object)` keeps its name and signature
(returns a MemoryStream at position 0) but now emits UTF-8 JSON. net10.0 uses System.Text.Json. The temporary net472 leg uses `JavaScriptSerializer` (System.Web.Extensions) because System.Text.Json needs binding redirects (System.Threading.Tasks.Extensions 4.2.4.0 vs the 4.2.0.0 the legacy MVC selects) that the unchanged MVC host lacks, which threw FileLoadException in `FilesController.Get()`. Both emit the same `{"Id":..,"Brand":..}` shape. W3 drops the net472 leg and with it JavaScriptSerializer. `DeserializeBinary(Stream): object`
is replaced by `Deserialize<T>(Stream)` (it rewinds first); nothing in MVC called it.

### api/files wire-format change
`GET api/files` (FilesController, unchanged in W2) now returns a JSON array
(`[{"Id":1,"Brand":"Acme"},...]`) instead of a BinaryFormatter stream. Clients must read JSON.
W3 may also set `Content-Type: application/json` on the response (StreamContent has no content type today).

## WebHelper choice
`WebHelper` (System.Web `HttpContext.Current`) is compiled only on net472
(`<Compile Remove="WebHelper.cs">` on other TFMs). The net10.0 leg has no equivalent until W3
decides on an `IHttpContextAccessor`-based replacement (FrameworkReference Microsoft.AspNetCore.App).
Its test is `#if NETFRAMEWORK`.

## Validation
- `dotnet test eShopLegacy.Common.Test`: net10.0 17 passed; net472 18 passed.
- `MSBuild eShopLegacyMVC.sln` (after `nuget restore`): succeeded, MVC unchanged.
