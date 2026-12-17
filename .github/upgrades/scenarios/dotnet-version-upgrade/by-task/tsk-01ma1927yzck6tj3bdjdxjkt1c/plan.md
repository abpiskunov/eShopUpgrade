# Wave 1 plan: eShopLegacy.Common -> SDK-style, net461;net10.0

Task `tsk_01MA1927YZCK6TJ3BDJDXJKT1C` (role: wave). Destination `net10.0` (pinned work-item
decision; all 4 projects, no exclusions).

## Decisions relied on

- `wave-transition`: libraries multi-target `net461;net10.0`; the MVC + Test wave later drops `net461`.
- `binaryformatter-replacement`: System.Text.Json (`api/files` returns JSON).
- `data-access`: keep EF6 6.5.x now, EF Core later.

## Evidence

- `eShopLegacy.Common.csproj`: old-style, v4.6.1, 7 explicit Compile items, EF 6.0.0 hint paths,
  `packages.config` (EntityFramework 6.0.0), `App.config` (EF section).
- Assessment `issues project=eShopLegacy.Common`: required Project.0001, Project.0002, Api.0001
  (`Serializing.cs:21`); potential Api.0002 (`Serializing.cs:11,19`), Binding.0004, NuGet.0002
  (EntityFramework 6.0.0). Security places: none.
- `Serializing` has one caller, `eShopLegacyMVC/Controllers/WebApi/FilesController.cs`
  (`SerializeBinary(brands)`); `DeserializeBinary` has no caller.
- eShopLegacyMVC uses EF 6.2.0 (its own packages.config); EF6 assembly version is 6.0.0.0 across
  6.x, so Common on 6.5.2 should not need new redirects.
- `get_supported_package_version EntityFramework net461;net10.0` -> 6.5.2.
- Unused `using System.Web;` in `Models/CatalogBrand.cs` and `Models/CatalogType.cs`.

## Shape

One delivery Task. The scope is one small project (7 source files, one package) whose conversion,
retarget, package move and Serializing change must compile and be validated together (the
consumers' net461 build is the regression check). Splitting conversion from retarget would add a
PR without independent value: conversion preserving net461 and adding net10.0 are validated by the
same solution build. No stubs, no decision spike needed.

## Step 0: eShopLegacy.Common is SDK-style, targets net461;net10.0, System.Text.Json on net10.0

Brief: session file `files/tasks/common-sdk-net10.md` (delivered as the child's description).
Acceptance: SDK-style csproj with `net461;net10.0`; no packages.config / hint paths; EntityFramework
PackageReference 6.5.2 (floor 6.5.0); Common builds both targets; solution builds and existing
tests pass; BinaryFormatter only under `#if NETFRAMEWORK`; no NU1901-NU1904; nothing outside
`eShopLegacy.Common/` changes except the sln if needed.
