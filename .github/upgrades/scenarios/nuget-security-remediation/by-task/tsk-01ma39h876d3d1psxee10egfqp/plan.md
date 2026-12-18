# Plan: eShopUpgrade security scan and fixes (tsk_01MA39H876D3D1PSXEE10EGFQP)

## Request

"scan code for security vulnerabilities - scan everything code and packages". The scenario is `nuget-security-remediation`. This node covers the `eShopUpgrade` repository only; `NuGetGallery` has its own task.

## Evidence

**Packages.** Investigation report `art_01MA39JD8ZSG0RCJGC17S0VV3Q` ran `dotnet list package --vulnerable --include-transitive` over all 4 projects:

- `eShopLegacy.Common`
- `eShopLegacy.Utilities`
- `eShopLegacyMVC`
- `eShopLegacyMVC.Test`

All four target net10.0 and use SDK-style `PackageReference`, with no `packages.config` and no central package management. The audit reported **no vulnerable packages**. It used the configured feed proxy's advisory data. No NuGet change is planned; the step re-runs the audit to confirm.

**Code.** The repository is small: 40 `.cs` files (about 2.4k lines) and 18 views. Planning reviewed the risky surfaces directly: file I/O, SQL, serialization, forms, authorization, configuration and the pipeline.

Findings to fix, each a behavior-preserving change:

1. **Path traversal (read any file).** `FileService.DownloadFile(filename)` does `Path.Combine(BasePath, filename)` and then `ReadAllBytes`. The `filename` comes straight from the query string of `DocumentsController.Download`, which allows anonymous access.
2. **Stored path traversal.** `PicController.Index` combines `ContentRoot/Pics` with `item.PictureFileName`. That field can be set by anyone through `CatalogController.Create` and `Edit`, which bind `PictureFileName` and allow anonymous access.
3. **CSRF.** `DocumentsController.UploadDocument` has no `[ValidateAntiForgeryToken]`. Its view uses `Html.BeginForm`, which already emits the token, so legitimate uploads keep working.

Reviewed and found not vulnerable:

- `Serializing.SerializeBinary` uses `System.Text.Json`; `BinaryFormatter` is gone.
- The `SqlQuery` and `ExecuteSqlCommand` calls in `CatalogDBInitializer` and `CatalogItemHiLoGenerator` use constant SQL or seed-script SQL, with no user input.
- `UploadFile` already uses `Path.GetFileName`.
- `AspNetSessionController` uses JSON plus antiforgery.
- The connection strings use Integrated Security and contain no secrets.

Advisory findings, reported but not fixed because fixing them changes behavior:

- Anonymous access to catalog CRUD, documents and the Web API (no `[Authorize]`).
- No HSTS or HTTPS redirection in `Program.cs`.
- An internal UNC path in `appsettings.json`.

## Decisions

- **One step, done by this node.** The scope is one small repository, and all fixes plus their tests form one reviewable change. Splitting it would add nothing.
- **Code-level fixes are in scope.** The original request explicitly asks to scan code as well as packages, and the parent intent lists code-level remediation (steps 1 and 5) with the constraint "minimal, targeted changes that preserve existing behavior". So authorization and pipeline hardening are reported, not applied.
- No person was asked: no decision needed a preference that the request does not already settle.

## Step

### 0. Fix path traversal and CSRF findings; re-verify the NuGet audit is clean

- Kind: task
- Deliverable: modify
- Repository: `rep_01MA1E9PP90XAXAD0AF7ASNSC3`

The step owns:

- `eShopLegacyMVC/Services/FileService.cs`
- `eShopLegacyMVC/Controllers/PicController.cs`
- `eShopLegacyMVC/Controllers/DocumentsController.cs`
- New tests in `eShopLegacyMVC.Test/Services/FileServiceTest.cs` and `eShopLegacyMVC.Test/Controllers/PicControllerTest.cs`

It applies a full-path containment check (`GetFullPath` plus a prefix check with a trailing separator), adds `[ValidateAntiForgeryToken]` to `UploadDocument`, re-runs `dotnet list eShopLegacyMVC.sln package --vulnerable --include-transitive`, and runs `dotnet build eShopLegacyMVC.sln` and `dotnet test eShopLegacyMVC.sln`.

## Acceptance criteria

- The NuGet vulnerability audit reports no vulnerable direct or transitive packages in any of the 4 projects after the change.
- A traversal `filename` in `FileService.DownloadFile` is rejected, and a test proves it.
- A `PictureFileName` that escapes `Pics` returns no file content from `PicController.Index`, and a test proves it.
- `UploadDocument` has `[ValidateAntiForgeryToken]`.
- Build succeeds and all tests pass. Existing tests are unchanged.
- No target framework, authorization, pipeline or configuration changes.

## Cross-repository notes

None. The project graph shows no dependencies between eShopUpgrade and NuGetGallery.
