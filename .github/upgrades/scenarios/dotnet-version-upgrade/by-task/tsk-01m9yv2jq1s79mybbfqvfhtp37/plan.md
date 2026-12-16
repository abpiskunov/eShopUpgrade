# Wave 1 plan: eShopLegacy.Common and eShopLegacy.Utilities to SDK-style net472;net10.0

Task tsk_01M9YV2JQ1S79MYBBFQVFHTP37 (wave). Destination net10.0, all four projects, no exclusions (pinned note not_01M9YT2VH404ER4PP7CKNAFGQZ).

## Decisions relied on (answered by the user on tsk_01M9YT5ZF13WHFYYTXVEX9YDB5)

- `common-utilities-tfm`: multi-target `net472;net10.0`; a later consolidation wave drops net472.
- `binaryformatter-replacement`: System.Text.Json; GET `api/files` returns JSON.
- `catalog-data-access`: keep EF6, latest 6.5.x.

## Evidence

- Assessment: Common has 8 findings (required Api.0001, Project.0001, Project.0002; potential Api.0002 x2, Binding.0004, NuGet.0002, Pkg.0002; optional Pkg.0001). Utilities has 4 (required Project.0001, Project.0002; potential Api.0002 x3, Binding.0004). Security places (NuGet.0004) are all in eShopLegacyMVC.csproj, outside this wave.
- Code: `eShopLegacy.Common/Utilities/Serializing.cs` uses BinaryFormatter; sole caller `eShopLegacyMVC/Controllers/WebApi/FilesController.cs:32` (`SerializeBinary(brands)`, `List<BrandDTO>`). `eShopLegacy.Utilities/WebHelper.cs` uses `HttpContext.Current`; sole consumer `eShopLegacyMVC/Views/Shared/_Layout.cshtml:45`. Consumers reference both via ProjectReference (MVC csproj lines 463-469, Test csproj line 113).
- Environment (wave investigation art_01M9YV4BV143R29CVFSK11R0ZW): SDK 10.0.405; VS MSBuild with WebApplication targets present.

## Shape

One delivery Task (ordinal 0): the two libraries are small, tightly coupled (Utilities references Common), and must be proved together against the unchanged legacy consumers in one solution build. Splitting would leave a half-converted graph with no independent check. Binding.0004 is moot for SDK-style libraries (redirects are a consumer concern) and Pkg.0001 is optional; both fold into the conversion.

## Step 0: Convert eShopLegacy.Common and eShopLegacy.Utilities to SDK-style net472;net10.0 and remove BinaryFormatter

Role `delivery`, kind `task`, deliverable `modify`, no dependencies. Brief: session file `files/tasks/common-utilities-sdk-multitarget.md` (goal, references, scope, approach, acceptance as listed in the plan artifact).

## Acceptance criteria (this node)

1. Both library csproj files are SDK-style with `<TargetFrameworks>net472;net10.0</TargetFrameworks>`.
2. `eShopLegacy.Common/packages.config` is gone; EntityFramework is a PackageReference at the latest 6.5.x.
3. No `BinaryFormatter` in `eShopLegacy.Common`; `Serializing` uses System.Text.Json with unchanged public signatures.
4. Both libraries build with 0 errors for net472 and net10.0.
5. `eShopLegacyMVC.sln` builds with 0 errors via VS MSBuild -restore; eShopLegacyMVC.Test passes; no file under eShopLegacyMVC/ or eShopLegacyMVC.Test/ changed.
