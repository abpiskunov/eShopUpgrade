# Spec: Upgrade eShopUpgrade to .NET 10 (LTS)

Task: tsk_01M8RQ06REEXB7JQHQ808Q0PKB (repository `abpiskunov/eShopUpgrade`)

## Decisions

- target-framework: **.NET 10 (LTS)**, TFM `net10.0` (user-confirmed, key `target-framework`).
- Scope: all 4 projects in `eShopLegacyMVC.sln`; no exclusions.

## Starting point (evidence)

| Project | Current TFM | Format |
|---|---|---|
| eShopLegacy.Common | net461 | legacy csproj + packages.config |
| eShopLegacy.Utilities | net461 | legacy csproj |
| eShopLegacyMVC (ASP.NET MVC 5 web host, Web.config) | net472 | legacy csproj + packages.config |
| eShopLegacyMVC.Test | net472 | legacy csproj + packages.config |

No `global.json`, `Directory.Build.*`, CI pipeline or Dockerfile exists in the repository today.

## Outcome

Every project builds and its tests run on `net10.0`. Legacy project files become SDK-style
with PackageReference. The ASP.NET MVC 5 host is ported to ASP.NET Core on .NET 10, with
the port strategy settled in the upgrade planning interview. Packages without .NET 10
support are replaced or removed.

## Order of work

1. An assessment node (one scan Task that also synthesizes, since the scope is 4 projects)
   produces the assessment document with its findings before any delivery work.
2. An upgrade planning Stage reads that assessment, runs the interview (ASP.NET Core port
   strategy, soft checkpoint), then plans waves and a final validation Stage.

## Acceptance criteria

See the `spec` artifact on the task; the list is mirrored here.

1. Each of the 4 project files declares `<TargetFramework>net10.0</TargetFramework>` (the web host may use `net10.0` with the Web SDK). No project file declares `TargetFrameworkVersion`, a `net4x` TFM or any TFM other than net10.0.
2. Each project file is SDK-style (`<Project Sdk="...">`), and no `packages.config` remains in the repository.
3. Running `dotnet restore eShopLegacyMVC.sln` then `dotnet build eShopLegacyMVC.sln -c Release` with the .NET 10 SDK succeeds with 0 errors.
4. `dotnet test eShopLegacyMVC.sln` runs the eShopLegacyMVC.Test suite on net10.0. The baseline recorded before changes is documented, and no test that passed at baseline fails afterwards.
5. No restore or build output reports NU1202/NU1701 (package incompatible with or fallback from net10.0) or NETSDK1138 (out-of-support TFM).
6. eShopLegacyMVC starts with `dotnet run` and serves the catalog home page and catalog item create/edit/details/delete pages with HTTP 200 locally (mock data mode).
7. If a `global.json`, CI pipeline or container file is added, it pins a .NET 10 SDK or runtime. No file in the repository pins an older .NET SDK or runtime.
8. An assessment document for all 4 projects exists under `.github/upgrades/scenarios/dotnet-version-upgrade/` before the first code-changing commit. The ASP.NET Core port decision is recorded with its answer.
