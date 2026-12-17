# Plan: Wave 0, eShopLegacy.Common and eShopLegacy.Utilities on net10.0

## Decisions it relies on

These are already recorded, so nothing is re-asked:
- Destination net10.0 (`target-framework`).
- `library-targets`: net10.0 only.
- `sdk-conversion`: use the conversion tool, then review by hand.
- `ef-strategy`: EF6 6.5.
- `binaryformatter-strategy`: System.Text.Json.
- `aspnet-port-strategy`: full ASP.NET Core port, no System.Web adapters.

## Evidence

- Both projects are old-format net461 csproj. Common uses packages.config with EntityFramework 6.0.0 and HintPaths. Utilities has a ProjectReference to Common.
- No root build files exist (global.json, Directory.Build.*, Directory.Packages.props, NuGet.config).
- Sources:
  - `Serializing.cs` uses BinaryFormatter (Serialize and UnsafeDeserialize).
  - `WebHelper.cs` uses `HttpContext.Current`.
- Assessment findings:
  - Common: Project.0001 and Project.0002 (required), Api.0001 (required, Serializing.cs:21), Api.0002 (Serializing.cs:11 and :19), Binding.0004, NuGet.0002 (EF 6.0.0 → 6.5.x).
  - Utilities: Project.0001 and Project.0002 (required), Api.0002 (3 places in WebHelper.cs), Binding.0004.
  - No security finding falls in scope.
- `get_supported_package_version` reports that EntityFramework 6.5.2 supports net10.0. Source: investigation art_01MA1F9C85QVP4WJYNY94222XZ.

## Why there is one step

The wave is atomic: two small libraries with about 10 source files in total, and they must build together because Utilities references Common. They form one reviewable PR. Splitting them would only add an intermediate state in which Utilities cannot build against a converted Common.

Binding.0004 is resolved by the SDK-style conversion itself, because binding redirects do not apply on net10.0.

## Step 0: delivery (task, modify)

**Owns:** Common and Utilities, plus optional root build files.

**Changes:**
- Convert both projects to SDK style with the tool and retarget them to net10.0.
- Move EF to a PackageReference at 6.5.2 and drop packages.config and the HintPaths.
- Rewrite Serializing with System.Text.Json and keep its signatures.
- Port WebHelper.UserAgent to an `IHttpContextAccessor` through a FrameworkReference to Microsoft.AspNetCore.App.
- Clean up AssemblyInfo and App.config.

**Verify:** build each of the two projects. eShopLegacyMVC and eShopLegacyMVC.Test cannot build against the converted libraries until waves 1 and 2, so state that interim break in the PR.

## Node acceptance

- Both csproj files are SDK-style and target only `net10.0`.
- No packages.config remains, and no HintPath points into `..\packages`.
- EntityFramework is a PackageReference at 6.5.x, never below 6.5.0.
- `Serializing.cs` contains neither BinaryFormatter nor UnsafeDeserialize, and it uses System.Text.Json.
- `WebHelper.cs` has no System.Web usage, and `UserAgent` still exists.
- `dotnet build` succeeds with 0 errors for each library on SDK 10.0.405.
- No changes are made under `eShopLegacyMVC/` or `eShopLegacyMVC.Test/`.
