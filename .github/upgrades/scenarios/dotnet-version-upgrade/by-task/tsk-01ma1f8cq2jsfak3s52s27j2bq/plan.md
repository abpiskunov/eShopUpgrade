# Plan: Wave 2 — eShopLegacyMVC.Test on net10.0 (MSTest + Moq)

Task tsk_01MA1F8CQ2JSFAK3S52S27J2BQ (wave Stage). Repository rep_01MA1E9PP90XAXAD0AF7ASNSC3 (eShopUpgrade), base `e2e-graph2`.

## Decisions relied on (already recorded; not re-asked)

- `target-framework`: net10.0 (work-item config, pinned note "Decision: eShopUpgrade to net10.0; assessment list").
- From the upgrade planning Stage tsk_01MA1ED1PK4CB9H4PR69KMF19K interview: `test-framework` = keep MSTest (3.x/4.x) + Moq; `sdk-conversion` = `convert_project_to_sdk_style` then review; `ef-strategy` = keep EF6 6.5; `aspnet-port-strategy` = full ASP.NET Core MVC port.

## Evidence

- Assessment `issues project=eShopLegacyMVC.Test`: required Api.0001 (31), NuGet.0003 (5), Binding.0006, Project.0001, Project.0002; potential Api.0002 (13), Binding.0003, Binding.0007, NuGet.0002 (System.Runtime.CompilerServices.Unsafe 4.5.3: remove). All belong to the single step below.
- Test project: non-SDK net472, packages.config, MSTest 2.2.10, Moq 4.20.72, System.Web.Mvc 5.2.7, EF 6.2.0 HintPaths, System.Messaging; 31 `[TestMethod]`s across 5 files.
- Ported app (merged): `Microsoft.NET.Sdk.Web` net10.0, EF 6.5.2. Signature changes that break tests:
  - `CatalogController(ICatalogService, IConfiguration)`; results now `BadRequest()`/`NotFound()`/`RedirectToAction`.
  - `PicController(ICatalogService, IWebHostEnvironment)`; image path is `ContentRootPath/Pics/<file>`.
  - `FileService.UploadFile(IFormFileCollection)`.
  - `CatalogDBContext(string connectionString)` only (no parameterless ctor).
- No global.json, Directory.Build.*, or NuGet.config at repo root. Solution line 12 uses the legacy C# project type GUID, which is fine for SDK-style.

## Why one step

The wave investigation (art_01MA1J797Z7JRZW60Y1N9ZV3TR) found the scope atomic: one small test project whose conversion, retarget, package swap and test port must compile together to be verifiable; no shared build files and no independent blocker. A wave's plan ends at planning, so the single step becomes one delivery child Task (`role: delivery`, `deliverable: modify`).

## Steps

0. **eShopLegacyMVC.Test is SDK-style net10.0 on MSTest + Moq and its tests pass against the ported app** — brief: `files/tasks/port-test-project.md` (session folder). Depends on nothing within this wave (waves 0/1 already merged).

## Acceptance (this node)

- `eShopLegacyMVC.Test.csproj` is SDK-style, `<TargetFramework>net10.0</TargetFramework>`; no `packages.config`.
- MSTest 3.x/4.x latest stable that restores, Microsoft.NET.Test.Sdk, Moq ≥ 4.20.72.
- No System.Web*/Microsoft.AspNet.*/Microsoft.Web.Infrastructure/System.Messaging/System.Threading.Tasks.Extensions/System.Runtime.CompilerServices.Unsafe references; no binding redirects.
- `dotnet build` and `dotnet test` on the test project succeed with 0 errors / 0 failures; all 31 tests ported or named as removed/ignored with reason.
- Only files under `eShopLegacyMVC.Test/` (and optionally its `.sln` entry) change.
