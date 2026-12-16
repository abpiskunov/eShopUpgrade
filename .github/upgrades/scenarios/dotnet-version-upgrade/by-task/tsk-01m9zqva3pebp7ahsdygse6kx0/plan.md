# Plan: Wave 1 — eShopLegacy.Common and eShopLegacy.Utilities on net10.0

Task `tsk_01M9ZQVA3PEBP7AHSDYGSE6KX0` (role `wave`). Repository `rep_01M9ZQ3ETRXKMHTF9Y0T6HYF0J` (eShopUpgrade), base `e2e-accept1` at `40c861d`.

## Decisions relied on

- Destination `net10.0`, whole `eShopLegacyMVC.sln`, no exclusions (pinned note "Upgrade decision: net10.0, whole eShopLegacyMVC.sln").
- From upgrade planning Stage `tsk_01M9ZQ7W5RT9Q23KG4KTYXZPWE`: `library-targeting` = net10.0 only; `data-access` = keep EF6 at 6.5.2; `binaryformatter-replacement` = System.Text.Json, `api/files` returns JSON.
- `WebHelper` (left open by the wave investigation, owner: delivery): use `Microsoft.AspNetCore.SystemWebAdapters` 2.3.0, which keeps the `HttpContext.Current` surface; fallback `IHttpContextAccessor` rewrite with the same public property. Not deleted: removal is a Wave 2 owner's call. No person decision needed: neither option changes behaviour for a consumer (none found).

## Evidence read

- `eShopLegacy.Common/eShopLegacy.Common.csproj`, `eShopLegacy.Utilities/eShopLegacy.Utilities.csproj`: legacy ToolsVersion 15, `v4.6.1`, explicit Compile items; Common HintPath EntityFramework/EntityFramework.SqlServer 6.0.0 + `packages.config`; Utilities refs `System.Web` and ProjectReference to Common.
- `eShopLegacy.Common/Utilities/Serializing.cs`: `BinaryFormatter` Serialize / `UnsafeDeserialize`. Only consumer `eShopLegacyMVC/Controllers/WebApi/FilesController.cs` (Wave 2), serializing `List<BrandDTO>`.
- `eShopLegacy.Utilities/WebHelper.cs`: `HttpContext.Current.Request.UserAgent`; no consumer found by text search.
- Assessment: Common required Api.0001 (Serializing.cs:21), Project.0001, Project.0002; potential Api.0002 (Serializing.cs:11,19), Binding.0004, NuGet.0002 (EF). Utilities required Project.0001, Project.0002; potential Api.0002 (WebHelper.cs:7, SystemWebAdapters 1.4.0 suggested), Binding.0004. No security findings in either project (all five NuGet.0004 are in `eShopLegacyMVC`).
- `get_dotnet_package_version`: EntityFramework 6.5.2 supports net10.0; Microsoft.AspNetCore.SystemWebAdapters 2.3.0 supports net10.0.
- `search_memory`: no exclusion affecting these projects.

## Split

Two delivery tasks, dependency-first per `execution.md` ("Convert old project format separately from retargeting; conversion should preserve the current target"). The wave intent also asks for the retarget as a separate, reviewable change. The Serializing and WebHelper changes stay with the retarget, because the retarget forces them and they are small.

0. **SDK-style conversion on net461** — both csproj to SDK-style, EF 6.0.0 to PackageReference, `packages.config` removed, target unchanged. Brief: `files/tasks/sdk-style-conversion.md`.
1. **Retarget to net10.0** (depends on 0) — net10.0 only, EF 6.5.2, System.Text.Json `Serializing`, `WebHelper` via SystemWebAdapters 2.3.0. Brief: `files/tasks/retarget-net10.md`.

## Wave acceptance

- Both library builds succeed with no errors on net10.0.
- Both csproj are SDK-style with `net10.0` as the only target.
- Common has EntityFramework 6.5.2 as a PackageReference; no `packages.config`.
- No `BinaryFormatter`/`UnsafeDeserialize`; serialization via System.Text.Json.
- No `// STUB:` markers; no change under `eShopLegacyMVC/` or `eShopLegacyMVC.Test/`.

Interim state: `eShopLegacyMVC` (net472) cannot consume the libraries until Wave 2; accepted by `library-targeting`.
