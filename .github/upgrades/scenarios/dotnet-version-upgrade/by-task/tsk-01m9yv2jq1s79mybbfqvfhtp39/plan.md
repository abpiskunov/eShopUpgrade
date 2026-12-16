# Wave 3 plan: eShopLegacy.Common and eShopLegacy.Utilities target net10.0 only

## Context

- Destination net10.0, all four projects, no exclusions (pinned note not_01M9YT2VH404ER4PP7CKNAFGQZ).
- Decision `common-utilities-tfm` (user, on tsk_01M9YT5ZF13WHFYYTXVEX9YDB5): multi-target net472;net10.0 during transition, drop net472 after the MVC app and tests are on net10.0.
- Waves 1 and 2 are merged (HEAD 0b4caa7, PR #35). eShopLegacyMVC and eShopLegacyMVC.Test declare `<TargetFramework>net10.0</TargetFramework>`, so nothing consumes net472.

## Evidence (read in this session)

- `eShopLegacy.Common/eShopLegacy.Common.csproj`: `TargetFrameworks net472;net10.0`; net472-only ItemGroup with `System.ComponentModel.DataAnnotations` and `System.Web.Extensions` references; EntityFramework 6.5.2 unconditional.
- `eShopLegacy.Utilities/eShopLegacy.Utilities.csproj`: `TargetFrameworks net472;net10.0`; net472-only `Reference System.Web`; `FrameworkReference Microsoft.AspNetCore.App` conditioned `!= net472`.
- `eShopLegacy.Common/Utilities/Serializing.cs`: `#if NET472` JavaScriptSerializer vs System.Text.Json in both methods.
- `eShopLegacy.Utilities/WebHelper.cs`: `#if NET472` System.Web `HttpContext.Current` vs `IHttpContextAccessor`.
- Grep of both libraries for `#if|NETFRAMEWORK|NET472|net472|System.Web` matches only these four files. No global.json, Directory.Build.*, Directory.Packages.props or App.config.

## Steps

0. **eShopLegacy.Common and eShopLegacy.Utilities target net10.0 only** (task, role delivery, modify, depends on none). Edits the two csproj files and the two conditional source files; builds and tests the solution.

## Why one step

The four edits must compile together (Utilities references Common; both are consumed by MVC and Test) and form one reviewable pull request. No shared build files, package decisions or research could block part of it independently.

## Acceptance criteria

- Both library csproj files declare `<TargetFramework>net10.0</TargetFramework>` with no net472 / .NET Framework TFM.
- No `System.Web`, `NET472`, `net472`, `NETFRAMEWORK` or `#if` remains in the two library folders.
- No project in `eShopLegacyMVC.sln` targets a .NET Framework TFM.
- `dotnet build eShopLegacyMVC.sln` 0 errors; `dotnet test eShopLegacyMVC.sln` 0 failures.
- eShopLegacyMVC and eShopLegacyMVC.Test files unchanged unless the build forced it.
