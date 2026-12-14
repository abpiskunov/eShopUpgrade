# Wave 2: library retarget

## Changes
- `eShopLegacy.Common` and `eShopLegacy.Utilities`: `<TargetFrameworks>net461;net10.0</TargetFrameworks>`.
  .NET Framework `<Reference>` items are now conditioned on `'$(TargetFramework)' == 'net461'`.
- EntityFramework: 6.0.0 -> **6.5.2** in Common. Forced alignment (version only) in
  `eShopLegacyMVC.csproj` and `eShopLegacyMVC.Test.csproj` (both were 6.2.0). No other change to MVC/Test; no config changes were needed.

## EF 6.5.2 assets
- net461 consumers use `lib/net45` (System.Data.SqlClient provider).
- net10.0 uses `lib/netstandard2.1`. On .NET the SQL Server provider is Microsoft.Data.SqlClient
  (via Microsoft.EntityFramework.SqlServer, which wave 3 must adopt when the host moves).
  Common's models use only annotations; no code change was required.

## Guards
- `WebHelper.UserAgent` (System.Web `HttpContext.Current`) is under `#if NETFRAMEWORK`; the member is **omitted on net10.0**. net472 consumer API is unchanged.
- `Serializing` (BinaryFormatter) is under `#if NETFRAMEWORK`; the type is **omitted on net10.0** rather than compiling and throwing at runtime.

## Forced behavioral differences (net10.0)
- Provider moves to Microsoft.Data.SqlClient: `Encrypt=true` by default (trusted cert or `TrustServerCertificate=true` needed), and LocalDB is Windows-only.
- BinaryFormatter removed (SYSLIB0011; unsupported at runtime).

## Wave 3 follow-ups
- Replace `WebHelper` with an `IHttpContextAccessor`-based version (consumer: `_Layout.cshtml`).
- Replace `Serializing` (sole consumer: `FilesController`) with System.Text.Json/DataContract on net10.0.
- Adopt Microsoft.EntityFramework.SqlServer / connection-string and provider config in the ported host.
- Drop net461 once nothing needs it.

## Validation
- `dotnet build` of each library: both TFMs succeed, 0 warnings.
- `dotnet build eShopLegacyMVC.sln -c Release`: 0 errors.
- `dotnet test eShopLegacyMVC.sln -c Release`: 31 passed.
