# Plan: eShopUpgrade net10.0 delivery waves and final validation

Node: tsk_01M9XRZ05YDF9JJ3C7YSYR658E (upgrade planning Stage). Repository: rep_01M9XRVAJT2241PTRD101C8B9E (eShopUpgrade, base `e2e-prompts`).

## Inputs

- Agreed scope (work-item note "Agreed scope: upgrade eShopUpgrade to net10.0", report art_01M9XRWK8QPF9170Y7HAKA9ZT9): target **net10.0**, explicit in the request. The whole repository is in scope with no exclusions. Not re-asked.
- Assessment Stage tsk_01M9XRZ05XV8DHD5HYP93D7WYN, assessment_01M9XS5R8KPWNNFYK3QKPBXMX4 (a clean scan at 40c861dd covering 4/4 units), synthesis report art_01M9XSF48CKT16B2HB7MFW7KNP. It found 635 incidents, 499 of them mandatory. Findings coverage is partial, so the lists are a floor and each wave must build and test.
- This node's investigation: art_01M9XSJ0T60QYHKBX73EDNSRD4.

## Repository facts (read in this session)

- Projects: `eShopLegacy.Common` (net461, packages.config; holds `Utilities/Serializing.cs` with BinaryFormatter, plus Models and ViewModel) and `eShopLegacy.Utilities` (net461, no packages.config; `WebHelper.cs` uses System.Web). `eShopLegacyMVC` is ASP.NET MVC 5 + Web API 2 + OWIN + Identity 2 + Autofac on net472. `eShopLegacyMVC.Test` is MSTest 2.2.10 + Moq 4.20.72 on net472. All four are non-SDK csproj. The solution is `eShopLegacyMVC.sln`.
- References: MVC → Common, Utilities (eShopLegacyMVC.csproj:463-470). Test → Common, MVC (eShopLegacyMVC.Test.csproj:113-120).
- There is no global.json, Directory.Build.* or Directory.Packages.props, and no CI pipeline files.
- MSMQ: `eShopLegacyMVC/Controllers/CatalogController.cs:79-84` `QueueItemCreatedMessage` sends to the `NewItemQueuePath` appSetting (`Web.config:27`). Nothing in the repository consumes the queue.
- BinaryFormatter: `FilesController.cs:18-35` returns `Serializing.SerializeBinary(List<BrandDTO>)` as GET api/files.
- Baseline: restore passed, but MSBuild failed with MSB3644 (.NET 4.6.1 Developer Pack missing). LocalDB may be needed.

## Decisions (interview, all answered by the user)

| Key | Answer |
|---|---|
| aspnet-port-strategy | In-place rewrite to ASP.NET Core MVC |
| binaryformatter-wire-format | Switch Serializing and GET api/files to JSON (System.Text.Json) |
| data-access | Keep EF6, upgraded to 6.5.x |
| identity-migration | ASP.NET Core Identity, preserving existing users and password hashes |
| msmq-replacement | INewItemPublisher abstraction; keep sending to MSMQ on Windows via the community Experimental.System.Messaging package |
| interim-targets | Multi-target net472;net10.0 in Wave 1, then drop net472 when the web app and tests are on net10.0 |
| baseline-environment | Waive the full legacy baseline. SDK-style projects build net472 via Microsoft.NETFramework.ReferenceAssemblies, and the existing tests must pass on net10.0 |
| test-framework | MSTest 3.x with Moq, keeping every existing test case |
| plan-checkpoint | Proceed (outline as proposed) |

## Why the work splits this way

- **Wave 1, the libraries**, has its own scope and review. It is the prerequisite the web app compiles against, and multi-targeting lets it merge while MVC is still on net472.
- **Wave 2, the web app and its test project**, is one wave. The port cannot build half-done. The test project references MVC, so a net10.0 MVC with a net472 test project would not build. The checkpoint agreed this pairing. The same wave drops net472 from the libraries, because MVC and Test are the last net472 consumers. That stays a small, final delivery task in the wave, not a separate stage.
- **Final validation** depends on both code-changing waves.
- No repo-wide preparation wave: there are no shared build files, and the decisions added none.

## Steps

### 0. Wave 1: Common and Utilities are SDK-style and multi-target net472;net10.0, with JSON serialization

- Convert both csproj files to SDK-style with `<TargetFrameworks>net472;net10.0</TargetFrameworks>` and PackageReference. Delete packages.config and HintPaths. Handle AssemblyInfo (GenerateAssemblyInfo=false or remove the duplicates). Add `Microsoft.NETFramework.ReferenceAssemblies` so net472 builds without a Developer Pack. Moving net461 to net472 is accepted: every consumer is net472.
- Rewrite `Serializing` to System.Text.Json; BinaryFormatter is removed. On net472 that needs the System.Text.Json package. The MVC project uses packages.config, so transitive packages do not flow to it: add what MVC needs to its packages.config, or verify it, so the net472 app still runs. `FilesController` then returns JSON (a documented contract change).
- `WebHelper.cs` (System.Web) compiles for net472 only (conditional compile), or gets a net10.0 equivalent. MVC's usage is ported in Wave 2.
- Acceptance: `dotnet build` of both projects succeeds for both TFMs, `grep BinaryFormatter` finds nothing, and the MVC project's references still resolve. Building MVC on net472 is best-effort in this environment (waived baseline); record what ran.

### 1. Wave 2: eShopLegacyMVC and eShopLegacyMVC.Test run on net10.0 ASP.NET Core; libraries drop net472 (depends on 0)

- MVC: an SDK-style `Microsoft.NET.Sdk.Web` project on net10.0 with an in-place port. Program.cs replaces Global.asax and Startup. Built-in DI replaces Autofac (ApplicationModule). Web API controllers (Controllers/Api, Controllers/WebApi) fold into MVC controllers with the same routes. Bundles become static files. Web.config appSettings and connection strings move to appsettings.json. log4net is upgraded (or moves to the logging providers with the same output). Application Insights moves to the AspNetCore SDK.
- EF6 6.5.x is kept: CatalogDBContext, the initializer and the HiLo generator keep the same schema.
- ASP.NET Core Identity maps to the existing AspNetUsers tables, with the V2-compatible password hasher. AccountController, Login/Register and _LoginPartial keep working.
- MSMQ: an `INewItemPublisher` with an Experimental.System.Messaging implementation sends the same message to the configured `NewItemQueuePath`. CatalogController depends on the interface.
- Remove the NuGet.0003 framework-included packages, upgrade jQuery, jQuery.Validation, Newtonsoft.Json and log4net, and clear the vulnerabilities.
- Test: SDK-style on net10.0 with MSTest 3.x and Moq. Every existing test case in CatalogControllerTest, PicControllerTest, CatalogDBContextTest, CatalogItemTest and FileServiceTest is kept, adapted to the ported APIs.
- Finally, set Common and Utilities to `net10.0` only and remove the net472-only code and packages.
- Acceptance: `dotnet build eShopLegacyMVC.sln` has 0 errors, `dotnet test` passes, and no System.Web, OWIN, Microsoft.AspNet.*, Autofac.Mvc5/WebApi2 or BinaryFormatter references remain.

### 2. Final validation Stage (depends on 0 and 1)

Proves the whole upgrade on net10.0: a clean restore and build of the solution, all tests passing with every original test case present, no legacy frameworks or packages remaining, and spot-checks of the decided behaviours (JSON api/files, Identity login with the existing hash, MSMQ publisher wiring, EF6 6.5.x). It does not re-run the assessment.

## Out of plan

- No re-run of the assessment scans. No EF Core migration. No Azure Service Bus.
- Cross-repository order: none.
