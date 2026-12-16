# W1 plan: global.json and SDK-style net472;net10.0 Common and Utilities

Task `tsk_01MA04W50T63B1YRENGGZ0PMAB` (wave), repository `rep_01MA03YZNJ9AY7KTWGNABB0XM7`, base branch `e2e-accept2`, target `net10.0`.

## Decision: one delivery Task

The scope is two small old-format libraries (7 + 1 source files, plus AssemblyInfo files) and a new `global.json`. There are no shared build files. Under the scenario's shape table, this is one small project group that can be delivered as one change that builds or fails as a unit. Splitting it would add nothing for review or retries: Utilities references Common, and both must convert and multi-target together for the net472 consumers to keep building. The wave's investigation (`art_01MA04XY645WWX9CJ0MNSHJY5P`) came to the same conclusion.

## Recorded decisions this wave relies on (from the upgrade planning interview)

- `libs-transitional-target`: multi-target `net472;net10.0` now. W4 drops net472.
- `global-json-and-baseline`: add `global.json` pinning SDK 10.0.x. The legacy MSB3644 baseline failure is an environment prerequisite.
- `data-access`: keep EF6 and upgrade it to 6.5.2. No EF Core.
- `binary-serialization`: replace BinaryFormatter with System.Text.Json.
- `aspnet-port-strategy`: full ASP.NET Core MVC port in W2, without SystemWebAdapters.

## Assessment findings covered

- eShopLegacy.Common: Project.0001, Project.0002 and Api.0001 (`UnsafeDeserialize`, Serializing.cs:21) are required. Api.0002 (BinaryFormatter, Serializing.cs:11,19), Binding.0004 and NuGet.0002 (EF6 to EF Core; overridden by `data-access`, so EF 6.5.2 instead) are potential.
- eShopLegacy.Utilities: Project.0001 and Project.0002 are required. Api.0002 (`HttpContext.Current.Request.UserAgent`, WebHelper.cs:7) and Binding.0004 are potential.
- Binding.0004 is resolved by the SDK-style conversion, which generates binding redirects by default for consumers. It needs no separate acceptance line.
- Security: the assessment has no findings in these two projects. All NuGet.0004 findings are in eShopLegacyMVC (W2).

## Facts found in the code (commit 40c861d)

- No `global.json` and no `.github/upgrades` content existed before this plan.
- `Serializing.SerializeBinary` is called only by `eShopLegacyMVC/Controllers/WebApi/FilesController.cs:32`. `DeserializeBinary` has no callers.
- `WebHelper.UserAgent` is used only by `eShopLegacyMVC/Views/Shared/_Layout.cshtml:45`.
- `Models/CatalogBrand.cs` and `Models/CatalogType.cs` have `using System.Web;`, which blocks the net10.0 build.
- The consumers hint-path EF 6.2.0, while Common moves to 6.5.2. The assembly version is 6.0.0.0 on both, so this needs to be verified under Visual Studio MSBuild.

## Step

0. **Add global.json and convert Common and Utilities to SDK-style net472;net10.0** (`task`, `role: delivery`, `modify`, depends on nothing). The brief covers the full approach and its acceptance checks.

## Acceptance (this node)

- `global.json` at the repository root pins SDK 10.0.x.
- Both csproj files are SDK-style with `<TargetFrameworks>net472;net10.0</TargetFrameworks>`, and Common has no `packages.config`.
- `dotnet build` of each library succeeds with 0 errors for both target frameworks.
- No BinaryFormatter or UnsafeDeserialize remains, and Serializing uses System.Text.Json.
- WebHelper compiles on net10.0 without System.Web and keeps its net472 behavior.
- EntityFramework is at 6.5.2, with no EF Core package.
- eShopLegacyMVC and eShopLegacyMVC.Test are not retargeted. They build and pass their tests on net472 where the prerequisites exist; otherwise the missing prerequisites are reported.
