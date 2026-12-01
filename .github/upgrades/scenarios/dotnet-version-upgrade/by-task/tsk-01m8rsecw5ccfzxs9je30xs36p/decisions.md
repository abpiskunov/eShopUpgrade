# eShopUpgrade .NET 10 upgrade: planning decisions

- Repository: rep_01M8RS92D0R7DYZKNQN9Z57K39 (eShopUpgrade)
- Planning Stage: tsk_01M8RSECW5CCFZXS9JE30XS36P
- Destination: .NET 10 (LTS), `net10.0`. This comes from the stored `ask_user` answer with key `target-framework`. It was not re-asked.
- Scope: all 4 projects in eShopLegacyMVC.sln: eShopLegacy.Common, eShopLegacy.Utilities, eShopLegacyMVC and eShopLegacyMVC.Test.
- Assessment: assessment_01M8RT0E2VJXERVRB680Z92RKW (commit 40c861dd). It covers 4 of 4 units and has 31 findings.
- Synthesis Task: tsk_01M8RSECW5CCFZXS9JE30XS36N. Its assessment document is the investigation report of that Task.
- All answers were recorded on 2026-12-01 in one batched interview, applying to this repository.

## Decisions

| Key | Answer | Evidence |
|---|---|---|
| aspnet-port-strategy | In-place port to ASP.NET Core MVC (`Microsoft.NET.Sdk.Web`, `net10.0`) | eShopLegacyMVC is about 2,850 LOC of ASP.NET MVC 5 on System.Web (net472). System.Web, MVC 5, Razor 3, Web API 2 and OWIN have no `net10.0` build. |
| ef-strategy | EF6 6.5.2 on `net10.0` | Common uses EF 6.0.0 and the host and Test use 6.2.0. EF 6.5.2 supports `net10.0` (finding Pkg.0001). The contexts are CatalogDBContext, CatalogDBInitializer and IdentityModels. |
| test-framework | Upgrade to MSTest 4.x, adding Microsoft.NET.Test.Sdk | The Test project uses MSTest 2.2.10, and 31 of 31 tests pass in the proxy baseline. MSTest 4.5.3 supports `net10.0`. |
| identity-auth | ASP.NET Core Identity with cookie authentication, on the EF stack chosen above | ASP.NET Identity 2 with OWIN cookies is used in Startup.Auth.cs, IdentityConfig.cs and AccountController. Identity.Core 2.2.3 and Microsoft.Owin have no `net10.0` build (finding Pkg.0003). Identity.Owin 2.2.3 is vulnerable. |
| telemetry | Microsoft.ApplicationInsights.AspNetCore, with its configuration in appsettings.json | Microsoft.ApplicationInsights.Web 2.9.1 and ApplicationInsights.config have no `net10.0` build. |
| di-container | Autofac through Autofac.Extensions.DependencyInjection | The app uses Autofac 4.9.1 with Autofac.Mvc5 and Autofac.WebApi2, which are Framework-only. Autofac 9.3.4 supports `net10.0`. |
| serialization | System.Text.Json replaces BinaryFormatter in eShopLegacy.Common | BinaryFormatter (finding Api.0001) is removed on .NET 9 and later. |
| messaging | An `INewItemNotifier` abstraction with a modern broker (Azure Service Bus or RabbitMQ), configured in appsettings.json | CatalogController.cs lines 3 and 81 send through MSMQ via System.Messaging to the queue in the Web.config setting `NewItemQueuePath`. System.Messaging does not exist on `net10.0`, and no tests cover this path. This answer was **not** the recommended option: consumers of the queue must move to the new broker. |
| file-service | Keep impersonation via `WindowsIdentity.RunImpersonated`, which requires Windows hosting | Services/FileService.cs lines 19 to 67 P/Invoke LogonUser and call `WindowsIdentity.Impersonate`. |
| plan-checkpoint | Proceed | The checkpoint fired for four reasons: .NET Framework projects and an ASP.NET host are in scope, there are several waves, and the jump is from net4x to `net10.0`. |

## Consequences for planning

- The host stays Windows-hosted because of the file-service decision, even though messaging moves to a cross-platform broker. The final validation Stage smoke-tests on Windows.
- The broker choice between Azure Service Bus and RabbitMQ is open. The wave that ports the host picks one, behind `INewItemNotifier`, and documents the choice and the impact on queue consumers. The catalog create flow must work without a live broker, through a configured no-op or local implementation, so that smoke tests and unit tests can run.
- The approved waves come from the synthesis document:
  - Wave 0 commits the assessment and baseline documents under `.github/upgrades/scenarios/dotnet-version-upgrade/` and adds global.json pinning 10.0.x.
  - Wave 1 converts all 4 projects to SDK-style and keeps their current TFMs.
  - Wave 2 makes Common and Utilities multi-target `net472;net10.0`, replaces BinaryFormatter and abstracts HttpContext.Current.
  - Wave 3 ports eShopLegacyMVC to ASP.NET Core on `net10.0` together with the Test project (MSTest 4.x).
  - Wave 4 drops `net472` and removes legacy config.
  - A final validation Stage depends on every wave.
- No decision spike is needed, because every open decision was answered in the interview.
- The baseline is a proxy: the build and the 31 of 31 tests are taken with `TargetFrameworkVersion=v4.7.2`, because the net461 targeting pack is missing. The final validation Stage owns the comparison against it.
