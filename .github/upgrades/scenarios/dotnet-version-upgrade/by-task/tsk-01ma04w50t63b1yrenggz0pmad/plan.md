# Plan: W3 eShopLegacyMVC.Test on net10.0 (tsk_01MA04W50T63B1YRENGGZ0PMAD)

## Decision

One delivery Task (`role: delivery`). Scope is atomic: one test project, ten files, depends only on W1/W2, which are merged in this checkout. Shape: SDK-style conversion plus retarget in one change, because the project cannot build on net472 against the net10.0-only ported web app, so a format-only conversion would not be independently verifiable.

## Recorded decisions (from the upgrade planning interview)

- `test-framework`: stay on MSTest, 2.2.10 -> 3.x; keep Moq 4.20.72; adapt tests to the ported controllers.
- `aspnet-port-strategy`: full port to ASP.NET Core MVC (W2).
- `data-access`: EF6 6.5.2 stays.
- `libs-transitional-target`: Common stays `net472;net10.0` until W4.

## Evidence

- Assessment `issues project=eShopLegacyMVC.Test`: required Api.0001 (31), NuGet.0003 (5), Binding.0006, Project.0001, Project.0002; potential Api.0002 (13), Binding.0003, Binding.0007, NuGet.0002. No security places.
- 31 `[TestMethod]`s: CatalogControllerTest 9, CatalogItemTest 9, CatalogDBContextTest 5, FileServiceTest 5, PicControllerTest 3.
- Ported signatures: `CatalogController(ICatalogService, IConfiguration)`; `PicController(ICatalogService, IWebHostEnvironment)` reading `ContentRootPath/Pics`; `FileService.UploadFile(IFormFileCollection)`; `CatalogDBContext(IConfiguration)` (needs a non-empty `ConnectionStrings:CatalogDBContext`).

## Step

0. eShopLegacyMVC.Test on net10.0 with MSTest 3.x, solution tests pass — brief in the step's intent file (session `files/tasks/mvc-test-net10.md`).

## Acceptance

See the plan artifact: SDK-style net10.0 csproj, no packages.config, no framework-provided packages or binding redirects, no `System.Web` in the test project, MSTest 3.x and Moq >= 4.20.72, solution builds with 0 errors, `dotnet test` 0 failed and >= 31 passed (or each missing test accounted for), no production changes except a named defect.
