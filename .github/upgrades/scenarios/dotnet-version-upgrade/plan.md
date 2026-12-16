# eShopUpgrade: upgrade to .NET 10 — WorkItem plan

## Decision

- Destination: `net10.0`, explicit in the scenario configuration (`target-framework: net10.0`) and the request. No `ask_user` was needed.
- Scope: all four projects in `eShopLegacyMVC.sln` — `eShopLegacy.Common`, `eShopLegacy.Utilities`, `eShopLegacyMVC`, `eShopLegacyMVC.Test`. No exclusions.
- Source: request intent, scenario configuration, pinned work-item note "Upgrade decision: net10.0, whole eShopLegacyMVC.sln", investigation report `art_01M9ZQ51636B17DWMYBV700FAQ`.

## Evidence

- All four projects are non-SDK-style csproj on .NET Framework (Common and Utilities v4.6.1; MVC and Test v4.7.2) with packages.config.
- eShopLegacyMVC is an ASP.NET MVC5 / WebApi2 / OWIN / EF6 / Autofac web app, so net10.0 requires SDK-style conversion and an ASP.NET Core port.
- References: Common <- Utilities <- MVC <- Test; Test also references Common.
- No shared build files (`Directory.Build.*`, `Directory.Packages.props`, `global.json`) and no CI pipelines.

## Shape

Per the `dotnet-version-upgrade` scenario, the WorkItem plans exactly two steps; no assessment exists yet, so no delivery step may be planned here.

| # | Step | Kind / role | Depends on |
|---|---|---|---|
| 0 | Assess eShopUpgrade for net10.0 | stage / assessment-stage, binding role `report` | — |
| 1 | Plan delivery waves and final validation | stage / upgrade-planning | 0 |

Split reason: the delivery outline depends on the assessment's package and API findings, so planning waits on assessment.

## Acceptance (whole work item)

- Every project in `eShopLegacyMVC.sln` targets `net10.0` in an SDK-style project file.
- `dotnet build eShopLegacyMVC.sln` succeeds with no errors.
- `dotnet test` on `eShopLegacyMVC.Test` passes.
- Application behavior is preserved (no removed features or endpoints).
- Delivery pull requests are open for review and not merged.
