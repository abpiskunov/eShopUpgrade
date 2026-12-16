# Wave 3 plan: eShopLegacyMVC.Test on net10.0 with current MSTest

Task `tsk_01M9ZQVA3PEBP7AHSDYGSE6KX2`. Destination `net10.0` (pinned workitem decision). Boundary: `eShopLegacyMVC.Test/` and its `eShopLegacyMVC.sln` entry.

## Evidence

- Waves 1 and 2 are merged on `e2e-accept1` (head `b842266`, PR #42): `eShopLegacyMVC/eShopLegacyMVC.csproj` is `Microsoft.NET.Sdk.Web`, `net10.0`, `EntityFramework` 6.5.2.
- `eShopLegacyMVC.Test.csproj` is still legacy `v4.7.2` with `packages.config`, `app.config` binding redirects, MSTest 2.2.10, System.Web.* HintPaths, Moq 4.20.72, Castle.Core 5.1.1, EF 6.2.0; ProjectReferences to Common and MVC.
- Assessment for the project: required Api.0001 (31), NuGet.0003 (5), Binding.0006, Project.0001, Project.0002; potential Api.0002 (13), Binding.0003, Binding.0007, NuGet.0002 (Unsafe). No security places.
- Baseline: 31 `[TestMethod]`, 0 data rows (investigation report `art_01M9ZVPAHFTZCE8H90GCS1J801`).
- Wave 2 signature changes the tests must follow: `CatalogController(ICatalogService, ICatalogItemQueue)`; `PicController(ICatalogService, IWebHostEnvironment)` reading `ContentRootPath/Pics`; `FileService(IOptions<FileServiceConfiguration>)` with `UploadFileAsync(IFormFileCollection)`; `CatalogDBContext(IConfiguration)` (the test's `InMemoryCatalogDBContext : base()` breaks).
- Pre-existing defect: `Edit_Get_WithInvalidId_ReturnsNotFound` has its assertion swallowed by a comment; the step restores it.
- No `Directory.Build.*`, `Directory.Packages.props`, `global.json` or CI files.

## Decisions relied on

- `test-framework`: current MSTest, port tests to ASP.NET Core types, keep count and intent.
- `data-access`: EF6 6.5.2 kept.
- `aspnet-port-strategy`: full ASP.NET Core rewrite (Wave 2, merged).

## Shape

One delivery Task (`role: delivery`, `modify`, no dependencies since Waves 1–2 are merged). One project, one PR; the SDK-style conversion and retarget are not split because the legacy test project cannot build against the net10.0 app on its current target, so a format-only conversion would not be independently verifiable.

## Step 0: Port eShopLegacyMVC.Test to SDK-style net10.0 with current MSTest, 31+ tests passing

Brief: session file `files/tasks/port-test-project-net10.md`. Acceptance: `dotnet test` on the project passes with ≥31 tests; solution builds; SDK-style `net10.0`; no packages.config, binding redirects or System.Web/AspNet/Infrastructure/Tasks.Extensions/Unsafe references; current stable MSTest; no test or assertion removed; nothing outside the boundary changed.
