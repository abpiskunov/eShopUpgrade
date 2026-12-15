# W3: eShopLegacyMVC.Test ported to net10.0

- Project is SDK-style (`Microsoft.NET.Sdk`), `net10.0`. app.config and Properties/AssemblyInfo.cs removed; packages.config is removed from git (an earlier commit had accidentally kept it; the removal is now committed).
- Packages: Microsoft.NET.Test.Sdk 18.13.0, MSTest 4.5.3, Moq 4.21.0. ProjectReferences to eShopLegacyMVC and eShopLegacy.Common. EF6 and ASP.NET Core types flow through the eShopLegacyMVC reference.
- eShopLegacyMVC.sln: test project type GUID changed to {9A19103F-16F7-4668-BE54-9A1E7A4F7556}.

## Type mappings
- HttpStatusCodeResult -> BadRequestResult; HttpNotFoundResult -> NotFoundResult
- RedirectToRouteResult.RouteValues["action"] -> RedirectToActionResult.ActionName
- ViewResult.ViewBag -> ViewResult.ViewData[...]
- CatalogController ctor: added Mock<INewItemQueue>
- PicController: Mock<IWebHostEnvironment> with temp WebRootPath (Pics subfolder), ControllerContext + DefaultHttpContext; asserts FileContentResult
- FileServiceTest: HttpFileCollectionBase mock -> FormFileCollection/FormFile; Assert.ThrowsException -> Assert.ThrowsExactly (MSTest 4)
- InMemoryCatalogDBContext: CatalogDBContext has no parameterless ctor now, so it passes a dummy connection string (never connected).

## Results
`dotnet test -c Release`: 31 passed, 0 failed, 0 skipped (CatalogController 9, Pic 3, CatalogDBContext 5, CatalogItem 9, FileService 5). `dotnet build eShopLegacyMVC.sln -c Release` succeeds. No `// STUB:` markers.

## Production seam
None needed; no production code changed.

## Known issue
A process-locked copy of the old packages.config remains in the sandbox working directory only. It is not tracked (removed from the index and excluded locally) and not referenced by the project.
