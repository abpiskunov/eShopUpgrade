# eShopUpgrade: retarget to .NET 10 (LTS) — specification

Decision: `target-framework: .NET 10 (LTS)` (`net10.0`), user-stated at work-item level (ask_user key `target-framework`). Scope: every .NET project in this repository; no exclusions.

## Current state (evidence: csproj files on `main`)

| Project | Current TFM | Format | Notes |
|---|---|---|---|
| eShopLegacy.Common | v4.6.1 | legacy, packages.config | referenced by all others |
| eShopLegacy.Utilities | v4.6.1 | legacy | refs Common |
| eShopLegacyMVC | v4.7.2 | legacy, packages.config, Web.config | ASP.NET MVC (System.Web) host; refs Common, Utilities |
| eShopLegacyMVC.Test | v4.7.2 | legacy, packages.config, app.config | refs Common, MVC |

No global.json, Directory.Build.*, Directory.Packages.props, CI YAML or Dockerfile exists.

## Required outcome

All four projects are SDK-style, use PackageReference, target `net10.0`, restore/build with the .NET 10 SDK via `dotnet`, and the test suite runs under `dotnet test`. The MVC host runs on ASP.NET Core on .NET 10 (System.Web cannot run on .NET 10). Port strategy and test-framework choices are decided in the upgrade planning Stage interview.

## Delivery order (scenario-mandated)

1. Assessment: one scan Task covering all 4 projects (also performs synthesis).
2. Upgrade planning Stage (depends on 1): interview incl. soft checkpoint (.NET Framework + ASP.NET host in scope), spikes, waves (leaf libraries before MVC host and tests), final validation Stage.

See the `spec` artifact on task tsk_01M8RJQCMHT3B064XGD9GKDBEF for the acceptance criteria.
