# Final validation plan: eShopUpgrade on net10.0

Task: tsk_01M9XSTDP8NVZ8MVGVYM8MMJ08 (final validation Stage). Repository: rep_01M9XRVAJT2241PTRD101C8B9E, base branch `e2e-prompts`.

## Inputs

- Agreed scope (pinned work-item note): target net10.0, whole repository (eShopLegacy.Common, eShopLegacy.Utilities, eShopLegacyMVC, eShopLegacyMVC.Test), no exclusions.
- Decisions recorded by the upgrade planning Stage (tsk_01M9XRZ05YDF9JJ3C7YSYR658E, plan document art_01M9XSP0E7SZTEVBCJFEPSYNKR): in-place ASP.NET Core rewrite; GET api/files moves from BinaryFormatter to JSON; EF6 6.5.x kept; ASP.NET Core Identity preserving existing users and Identity V2 hashes; `INewItemPublisher` abstraction over Experimental.System.Messaging; MSTest 3.x + Moq keeping every test; legacy baseline waived.
- Waves delivered: Wave 1 (Common + Utilities, merged as PR #32, commit 363815f) and Wave 2 (eShopLegacyMVC ASP.NET Core port + Test, PR #31, commit 0be022e). Checkout tip 2b879ad.
- This node's investigation report art_01M9XX6RT1FQB4JF8TTVRM0R46.

## Investigation results (checks on the merged state)

| Check | Result |
|---|---|
| `dotnet restore`, `dotnet build eShopLegacyMVC.sln -c Release` (SDK 10.0.405) | 0 errors, 0 warnings |
| `dotnet test eShopLegacyMVC.sln -c Release` | 31 passed, 0 failed, 0 skipped |
| Target conformance | All four csproj are SDK-style, `TargetFramework` net10.0 only (MVC uses Microsoft.NET.Sdk.Web); no packages.config |
| Test preservation | 31 `[TestMethod]` names per file match base 40c861dd |
| Residual sweep | No BinaryFormatter, Owin, Microsoft.AspNet.*, Autofac.Mvc5/WebApi2; no `STUB`/TODO markers |
| Decided behaviours (code reading) | FilesController GET returns `application/json` via `Serializing.SerializeJson`; `CatalogController.Create` calls `INewItemPublisher.Publish`; Program.cs sets `PasswordHasherCompatibilityMode.IdentityV2` |

Advisories (not defects): unused `using System.Web;` in Common `Models/CatalogBrand.cs` and `CatalogType.cs` (compiles on net10.0; System.Web namespace types like HttpUtility exist in .NET); Experimental.System.Messaging 1.2.0 stays as the decided MSMQ implementation behind `INewItemPublisher`.

Unproven at runtime: the Identity V2 hash verification and the live JSON response of GET api/files. No existing test exercises them.

## Decisions

- No fix Tasks: no check failed, so the scenario's "one fix Task per failed check" yields none.
- One verification Task (role `final-validation`, phases executing → validating → integrating) re-runs the checks on the default branch, closes the runtime gap for the two acceptance behaviours that are only read from code, and commits the completion document.
- The runtime proof is added as tests in eShopLegacyMVC.Test (a PasswordHasher V2 round-trip on a known Identity 2 hash, and a FilesController GET result check). This is how the parent's acceptance "The Identity V2 hash verifies" and "GET api/files returns JSON" become observable facts rather than reading. They add tests; they remove or change none of the 31.
- The unused `using System.Web;` lines are left alone: removing them is cleanup, not a defect fix, and the "no System.Web references" criterion targets assembly/package references.

## Steps

### 0. eShopUpgrade is proven on net10.0 and its completion document is committed

- kind task, role final-validation, deliverable modify, depends on nothing, suggestedPhasePlan [executing, validating, integrating].
- Intent: as in the plan artifact.

## Acceptance criteria for this node

1. `dotnet build eShopLegacyMVC.sln -c Release` reports 0 errors.
2. `dotnet test eShopLegacyMVC.sln -c Release` reports 0 failed, and passed ≥ 31 including every test method of base 40c861dd by name.
3. All four csproj are SDK-style with `<TargetFramework>net10.0</TargetFramework>` and no `TargetFrameworks`; no packages.config in the repository.
4. A search of *.csproj, *.cs, *.config and *.cshtml finds no BinaryFormatter, Owin, Microsoft.AspNet.*, Autofac.Mvc5 or Autofac.WebApi2 reference, and no System.Web assembly or package reference.
5. A test proves GET api/files returns JSON content (`application/json`).
6. A test proves an Identity 2 (V2-format) password hash verifies with the application's configured PasswordHasher.
7. `CatalogController.Create` publishes through `INewItemPublisher` (covered by an existing or new test, or verified in the completion document).
8. No `// STUB:` markers remain.
9. `.github/upgrades/scenarios/dotnet-version-upgrade/completion.md` exists and states destination, scope, waves delivered, exceptions and how the checks passed.
