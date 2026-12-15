# Wave 1 plan: eShopLegacy.Common and eShopLegacy.Utilities to SDK-style net472;net10.0

Task tsk_01M9XSTDP8NVZ8MVGVYM8MMJ06 (role `wave`). Target net10.0, whole repository, no exclusions (pinned work-item note "Agreed scope: upgrade eShopUpgrade to net10.0").

## Decisions relied on (made by the user in the upgrade-planning interview)

- `interim-targets`: multi-target `net472;net10.0` now; Wave 2 drops net472.
- `binaryformatter-wire-format`: replace BinaryFormatter with System.Text.Json; GET `api/files` returning JSON is an accepted contract change.
- `baseline-environment`: legacy baseline waived; net472 builds use `Microsoft.NETFramework.ReferenceAssemblies`.
- net461 -> net472 for the libraries is accepted (matches MVC/Test).

## Evidence read in this session (repo rev 40c861d)

- `eShopLegacy.Common/eShopLegacy.Common.csproj`: old-style, v4.6.1, ProjectGuid C06AFEF4, HintPath refs to EntityFramework 6.0.0 (+SqlServer), explicit Compile items, `App.config` and `packages.config` (EntityFramework 6.0.0 only).
- `eShopLegacy.Common/Utilities/Serializing.cs`: namespace `eShopLegacy.Utilities`, `SerializeBinary(object)` and `DeserializeBinary(Stream)` using BinaryFormatter / `UnsafeDeserialize`. Only BinaryFormatter use in the repo.
- `eShopLegacy.Utilities/eShopLegacy.Utilities.csproj`: old-style, v4.6.1, references `System.Web`, ProjectReference to Common; no packages.config.
- `eShopLegacy.Utilities/WebHelper.cs`: `HttpContext.Current.Request.UserAgent`. Only consumer: `eShopLegacyMVC/Views/Shared/_Layout.cshtml:45`.
- `eShopLegacyMVC/Controllers/WebApi/FilesController.cs`: only consumer of `Serializing` (`SerializeBinary(brands)` into `StreamContent`), `[Serializable] BrandDTO`.
- `eShopLegacyMVC/eShopLegacyMVC.csproj:463-470`: ProjectReferences to Common and Utilities. MVC packages.config already has System.Memory 4.5.4, System.Buffers 4.5.1, Microsoft.Bcl.AsyncInterfaces 1.1.0, System.Runtime.CompilerServices.Unsafe 4.5.3, System.Threading.Tasks.Extensions 4.5.2; no System.Text.Json / System.Text.Encodings.Web. Web.config has binding redirects for System.Memory (4.0.1.1) and System.Buffers (4.0.3.0).
- `eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj:113-120`: ProjectReferences to Common and MVC; Test does not use Serializing or WebHelper.
- No Directory.Build.*, global.json or central package file.

## Split rationale

The wave's scope is about 10 files in two small libraries plus a few MVC touch-ups that must change together with the Serializing signature and the System.Text.Json dependency. It is one reviewable, independently verifiable change, so it is one delivery Task. Splitting Common from Utilities would leave Utilities (which references Common) and MVC unbuildable between PRs for no review gain.

## Risks for the delivery Task

- MVC is packages.config, so System.Text.Json (net472 only) does not flow transitively. System.Text.Json 10.0.x for net462+ pulls newer System.Memory, System.Buffers, Microsoft.Bcl.AsyncInterfaces, System.Runtime.CompilerServices.Unsafe, System.Text.Encodings.Web, System.Threading.Tasks.Extensions and System.ValueTuple; MVC's packages.config, HintPaths and Web.config binding redirects must be raised to match. 8.x/9.x are out of support at this date.
- Old-style ProjectReference to a multi-targeted SDK project relies on nearest-TFM selection; verify MVC picks net472.
- Common's EF 6.0.0 refs appear unused by source; drop them unless a build shows a need.
- AssemblyInfo.cs duplicates SDK-generated attributes: remove or set `GenerateAssemblyInfo=false`.

## Step

0. Delivery Task (role `delivery`, modify): convert both libraries, multi-target, System.Text.Json Serializing, minimal MVC updates. Intent in the plan artifact.

## Acceptance (this node)

See the plan artifact's acceptanceCriteria: SDK-style, `net472;net10.0`, both TFMs build, no BinaryFormatter, FilesController JSON, MVC package/redirect consistency, Test project untouched, MVC net472 build attempted and recorded.
