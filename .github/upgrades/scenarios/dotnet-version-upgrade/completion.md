# eShopUpgrade: .NET 10 upgrade completion

## Destination and scope

- Destination: `net10.0` (explicit in the request), SDK 10.0.405.
- Scope: the whole repository, four projects, no exclusions: `eShopLegacy.Common`, `eShopLegacy.Utilities`, `eShopLegacyMVC` and `eShopLegacyMVC.Test`.

## Waves delivered

- Wave 1: Common and Utilities moved to SDK-style `net10.0` (PR #32).
- Wave 2: in-place ASP.NET Core port of eShopLegacyMVC, plus tests (PR #31).

Decisions applied:

- In-place ASP.NET Core rewrite.
- JSON for `GET api/files`.
- EF6 6.5.x kept.
- ASP.NET Core Identity with V2 password hashes.
- `CatalogController` publishes through `INewItemPublisher`, backed by `MsmqNewItemPublisher`, which still uses the `Experimental.System.Messaging` package (MSMQ queue).
- MSTest 3.x with Moq.
- Baseline build waived: the net461 targeting pack is not available.

## Exceptions

- `using System.Web;` remains, unused, in `eShopLegacy.Common/Models/CatalogBrand.cs` and `CatalogType.cs`. It is advisory and compiles; left as is.
- No `// STUB:` markers and no open delivery TODOs.

## Checks

| Check | Result |
|---|---|
| `dotnet restore eShopLegacyMVC.sln` | passed |
| `dotnet build eShopLegacyMVC.sln -c Release` | 0 errors, 0 warnings |
| `dotnet test eShopLegacyMVC.sln -c Release` | 34 passed, 0 failed, 0 skipped |
| Base tests preserved | all 31 `[TestMethod]` names from base 40c861dd still exist |
| Target conformance | all four csproj are SDK-style, `net10.0` only |
| `packages.config` | none |
| Source sweep (csproj, cs, config, cshtml) | no BinaryFormatter, Owin, Microsoft.AspNet.*, Autofac.Mvc5/WebApi2, `System.Web` assembly reference or `// STUB:`; only the advisory `using` above |

New tests in `eShopLegacyMVC.Test/Controllers/UpgradeBehaviourTest.cs`:

- `FilesGet_ReturnsApplicationJson`: `GET api/files` returns `application/json`.
- `IdentityV2Hash_VerifiesInV2CompatibilityMode`: a known Identity 2 hash verifies with `PasswordHasher` in `IdentityV2` mode, as configured in `Program.cs`.
- `CreatePost_PublishesThroughINewItemPublisher`: `CatalogController.Create` calls `INewItemPublisher.Publish` once (call site: `CatalogController.cs` line 68).
