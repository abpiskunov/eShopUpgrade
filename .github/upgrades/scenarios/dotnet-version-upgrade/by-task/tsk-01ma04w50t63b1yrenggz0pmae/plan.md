# W4 plan: Common and Utilities target net10.0 only

## Decision

One delivery Task (`role: delivery`). The change is atomic: two csproj files and two source files, one pull request, verified by one solution build and test run. No split is warranted.

## Evidence (HEAD 6643fe0, W3 merged)

- `eShopLegacy.Common.csproj` and `eShopLegacy.Utilities.csproj`: SDK-style, `TargetFrameworks net472;net10.0`, net472-only ItemGroups (ReferenceAssemblies 1.0.3, System.Net.Http, DataAnnotations / System.Web, Newtonsoft.Json 12.0.1 in Common).
- `eShopLegacyMVC` and `eShopLegacyMVC.Test` already declare `net10.0`; no other project file mentions net472/net461/v4.x.
- Only `#if NETFRAMEWORK` code: `eShopLegacy.Common/Utilities/Serializing.cs` (Newtonsoft branch; else System.Text.Json) and `eShopLegacy.Utilities/WebHelper.cs` (System.Web branch; else IHttpContextAccessor).
- Assessment: Project.0002 (required) in both projects is completed by this step; Api.0001 (BinaryFormatter) already replaced in W1, its net472 remnant goes here.
- `eShopLegacy.Common/App.config` holds EF6 config only; keep by default.

## Recorded decisions relied on

- `libs-transitional-target`: drop net472 in this last wave.
- `binary-serialization`: System.Text.Json.
- `data-access`: keep EF6 6.5.2.

## Step

0. Drop net472 from Common and Utilities (task, delivery, modify). Brief: `drop-net472-libs.md` in the session folder.

## Acceptance

See the plan artifact's acceptanceCriteria: both csproj `TargetFramework net10.0`; no net472/net461/v4.6.1/v4.7.2 in any project file; no NETFRAMEWORK/NET472/System.Web/Newtonsoft in the two libraries; solution builds with 0 errors; tests 0 failed with the baseline passed count; no change under eShopLegacyMVC/ or eShopLegacyMVC.Test/.
