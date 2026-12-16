# Wave 2 plan: eShopLegacyMVC on ASP.NET Core net10.0, eShopLegacyMVC.Test on net10.0

Task tsk_01M9YV2JQ1S79MYBBFQVFHTP38 (wave Stage). Repository rep_01M9YT1QH5V740919AQDJAEXT1 (eShopUpgrade), base `e2e-assess1` at 22e1d2e (Wave 1 merged).

## Decision: one delivery Task

The wave is planned as **one delivery Task** covering both projects. The reasons:

- **One compile unit.** eShopLegacyMVC.Test project-references eShopLegacyMVC. An old-style net472 test project with packages.config and System.Web.Mvc references cannot build against an Sdk.Web net10.0 project. Moving the web app without its tests would leave `dotnet build eShopLegacyMVC.sln` failing on the default branch until a follow-up merged.
- **Tests travel with code.** The scenario says tests travel with the project they validate, and that a generic test step is planned only on a recorded decision. No such decision exists.
- **No buildable split inside the app.** Inside eShopLegacyMVC, the investigation's suggested split (host/project, then controllers/views, then Identity+MSMQ) has no buildable midpoint. Once the csproj is Sdk.Web/net10.0, every System.Web, OWIN, Identity 2 and System.Messaging use must compile at the same moment. A split would need `// STUB:` placeholders plus a removal step, or sign-in and queueing broken on the default branch between merges. That is worse for reviewers and for the next task's investigation than one larger PR.
- **One session can do it.** It is about 48 source/view files in eShopLegacyMVC (most under 5 KB; the largest are the csproj at 35 KB and `CatalogDBInitializer.cs` at 15 KB) and 6 test files. Static assets are moved, not read. All design decisions were made in the planning interview, so nothing blocks independently and no research step is needed.

The parent's example split was optional ("as its own planning sees fit, ... sequenced so each delivery is verifiable"). A single PR is the only shape where every delivery is verifiable at solution level (build plus all tests).

## Decisions relied on (user answers, upgrade planning Stage tsk_01M9YT5ZF13WHFYYTXVEX9YDB5)

- `aspnet-port-strategy`: in-place port of eShopLegacyMVC to ASP.NET Core MVC on net10.0.
- `msmq-replacement`: MSMQ.Messaging behind a small interface; same queue path, label and XML body.
- `auth-identity-migration`: ASP.NET Core Identity on EF Core, mapped to the existing IdentityDb tables; v2 hashes keep working.
- `catalog-data-access`: keep EF6 (6.5.x); configuration in code.
- `binaryformatter-replacement`: `api/files` returns JSON.
- `mstest-upgrade`: latest stable MSTest with Microsoft.NET.Test.Sdk.
- `telemetry`: Microsoft.ApplicationInsights.AspNetCore.
- Destination net10.0, all four projects, no exclusions (pinned note not_01M9YT2VH404ER4PP7CKNAFGQZ). `search_memory` shows no exclusion note.

## Evidence read (22e1d2e)

- **Host and auth:** `Global.asax.cs` (Autofac, SetInitializer, Session_Start MachineName/SessionStartTime, BeginRequest log4net context), `Startup.cs`, `App_Start/Startup.Auth.cs` (cookie auth, security stamp 30 min), `App_Start/IdentityConfig.cs` (password/lockout/user policies), `Models/IdentityModels.cs`, `Modules/ApplicationModule.cs` (lifetimes).
- **Controllers:** all controllers. Catalog uses MSMQ with XmlMessageFormatter and label "New catalog item". Pic uses Server.MapPath and the named attribute route. Documents uses OutputCache, MimeMapping and Request.Files. AspNetSession stores SessionDemoModel. Brands, Files and CatalogController2 are the Web API controllers.
- **Services and config:** `Services/FileService.cs` (LogonUser + Impersonate, HttpFileCollectionBase); `App_Start/BundleConfig.cs` (bundle composition); `Views/Shared/_Layout.cshtml`; the Render calls across the views; `Web.config` appSettings, connection strings, InProc session and the EF section; `log4Net.xml` with the AssemblyInfo XmlConfigurator.
- **Tests:** all test files, 31 `[TestMethod]`s.
- **Assessment:**
  - eShopLegacyMVC has 16 required rules: Api.0001 (254), NuGet.0001 (20), NuGet.0003 (13), Feature.0001 (7), Binding.0006 (5), NuGet.0004 (5), Feature.0002/0003/0004/0006/0007 (2 each), Feature.0005/0008/1000, Project.0001/0002.
  - eShopLegacyMVC.Test has 5 required rules: Api.0001 (31), NuGet.0003 (5), Binding.0006, Project.0001/0002.
  - Security (NuGet.0004, all in the MVC csproj): jQuery 3.3.1 → 3.7.1; jQuery.Validation 1.17.0 → 1.21.0; Microsoft.AspNet.Identity.Owin 2.2.3 has no supported version, so it is removed; Newtonsoft.Json 12.0.1 → ≥13.0.1; log4net 2.0.8 → ≥3.3.0.
- **Wave 1 notes** (`by-task/tsk-01m9yv7xq28yqfkdvfc3tvc7h2/pr-notes.md`): WebHelper.Configure/AddHttpContextAccessor wiring; SerializeBinary emits JSON; EF 6.5.2.

## Step

0. **Port eShopLegacyMVC to ASP.NET Core net10.0 and convert eShopLegacyMVC.Test to SDK-style net10.0 MSTest.**
   - task, role `delivery`, deliverable `modify`, no dependencies.
   - Brief: session file `tasks/port-mvc-and-tests.md`, which is the child's whole intent.
   - Owns `eShopLegacyMVC/` and `eShopLegacyMVC.Test/` and their sln entries.
   - Every required finding of both projects is an acceptance line in it. Potential findings (Api.0002, Api.0003, NuGet.0002, Pkg.0002/0003, Binding.0003/0007) are covered by the clean-build and package-removal lines.

## Risks the brief names

- **Identity v2 schema.** Core Identity expects NormalizedUserName, NormalizedEmail, ConcurrencyStamp and LockoutEnd, plus the UserTokens and RoleClaims tables. Only additive changes through one committed idempotent script are allowed; nothing is dropped or renamed, and no startup auto-migration is added.
- **LocalDB.** It may be missing on the runner. In that case the v2 sign-in check is recorded as unverified rather than skipped silently.
- **Windows-only.** MSMQ, impersonation and LocalDB make the app Windows-only, which is accepted. Tests must not need a live queue.
- **Content packages.** jQuery and its validation libraries are content packages, so their files move to wwwroot at fixed versions.

## Acceptance (this wave)

These match the wave intent's lines, plus the concrete test count (31) and the smoke-route list. They are listed in the plan artifact.
