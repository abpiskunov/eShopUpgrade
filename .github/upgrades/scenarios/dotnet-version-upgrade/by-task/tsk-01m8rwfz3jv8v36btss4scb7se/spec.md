# eShopUpgrade .NET 10 upgrade: planning decisions

Task: tsk_01M8RWFZ3JV8V36BTSS4SCB7SE (upgrade planning Stage). Repository: abpiskunov/eShopUpgrade (rep_01M8RW8MX51XVS62MJ1TJ56YBK).

- Target: .NET 10 (LTS), TFM `net10.0`. User-approved via `ask_user` key `target-framework`. Not re-asked.
- Scope: all 4 projects in `eShopLegacyMVC.sln`: eShopLegacy.Common (net461), eShopLegacy.Utilities (net461), eShopLegacyMVC (net472, ASP.NET MVC 5 + Web API 2), eShopLegacyMVC.Test (net472, MSTest). No exclusions.
- Assessment: `assessment_01M8RWGZ5TMFWSM1MH42NVFZMH` (completed, 4/4 units), package-upgrade import `gai_01M8RX70KWS1AJZJ3VW72DYBHF`, synthesis task tsk_01M8RWFZ3JV8V36BTSS4SCB7SD, assessment document = its investigation_report art_01M8RXAGM60988XMEWKNZPZCM8. Not yet committed; wave 1 commits it as `.github/upgrades/scenarios/dotnet-version-upgrade/assessment.md`.
- Baseline (from the assessment): solution builds with 0 errors (VS MSBuild plus a `TargetFrameworkFallbackSearchPaths` override for net461 reference assemblies); `eShopLegacyMVC.Test` 31 passed / 0 failed / 0 skipped. Wave 1 commits it as `baseline.md`.
- Repository-wide acceptance criteria: spec art_01M8RWDA6EQE371KWPFSD6M4DH. The final validation Stage checks them.

## Interview decisions

All answered 2026-12-01T13:51:05Z in a single batched `ask_user`.

| Key | Answer | Evidence |
|---|---|---|
| `eshopupgrade-aspnet-port-strategy` | In-place rewrite to ASP.NET Core MVC (same project `eShopLegacyMVC`, `net10.0`) | Global.asax, System.Web, OWIN, about 30 .cs files bound to System.Web; assessment blocker 1; NuGet.0001 x20, Feature.0001/1000. App is 2,853 LOC. |
| `eshopupgrade-ef-data-access` | EF6 6.5.2 on .NET 10 for the catalog (`CatalogDBContext`, initializers kept) | EntityFramework 6.0.0 (Common) / 6.2.0 (MVC); EF 6.5.2 supports net10.0 per package scan gai_01M8RX70KWS1AJZJ3VW72DYBHF. |
| `eshopupgrade-identity-auth` | ASP.NET Core Identity on EF Core, schema-compatible with the existing Identity 2 `AspNet*` tables (connection string `IdentityDBContext`) | `App_Start/Startup.Auth.cs`, `App_Start/IdentityConfig.cs`, `Models/IdentityModels.cs:46` `ApplicationDbContext : IdentityDbContext<ApplicationUser>`; AspNetCore.Identity.EntityFrameworkCore requires EF Core. |
| `eshopupgrade-di-container` | Keep Autofac via Autofac.Extensions.DependencyInjection; reuse `Modules/ApplicationModule.cs` (UseMockData switch) | `Global.asax.cs:62` `ContainerBuilder`; Autofac.Mvc5/WebApi2 have no net10.0 build. |
| `eshopupgrade-bundling` | Plain `<script>`/`<link>` tags to static files under `wwwroot` (`asp-append-version`); drop System.Web.Optimization | `App_Start/BundleConfig.cs`, `Global.asax.cs:34` `BundleTable`; `@Scripts.Render`/`@Styles.Render` in views (Feature.0001 x6). |
| `eshopupgrade-msmq-new-item-queue` | `INewItemNotifier` abstraction; default Windows implementation on MSMQ.Messaging using the same `NewItemQueuePath`; tests mock the interface | `Controllers/CatalogController.cs:81` `new MessageQueue(...)`; `Web.config:27` `NewItemQueuePath=FormatName:DIRECT=OS:servername\private$\newitems`; System.Messaging is not in .NET 10 (blocker 4). |
| `eshopupgrade-unc-file-share` | Keep UNC share + `WindowsIdentity.RunImpersonated` (Windows-only); same `files:*` keys | `Services/FileService.cs:42,54,67` `WindowsIdentity.Impersonate(authToken)`, which is not available on .NET. |
| `eshopupgrade-logging-telemetry` | log4net 3.x via Microsoft.Extensions.Logging.Log4Net.AspNetCore (keep `log4net.xml`) + Microsoft.ApplicationInsights.AspNetCore | `Properties/AssemblyInfo.cs:37` `XmlConfigurator`; LogManager in Global.asax, CatalogController, PicController; AI 2.9.1 Web/WindowsServer packages are System.Web-bound (blocker 5). |
| `eshopupgrade-test-framework` | Keep MSTest (4.x) + Moq; port tests 1:1 to ASP.NET Core types, keeping test names | MSTest 2.2.10 + Moq 4.20.72; 31 tests in the baseline; Test references MVC controllers, FileService, CatalogDBContext and Microsoft.AspNet.Mvc. |
| `plan-checkpoint` | Proceed | Signals: .NET Framework + ASP.NET host in scope, more than one wave, 7 blockers. |

Derived, not asked: configuration moves from `Web.config` `appSettings`/`connectionStrings` to `appsettings.json` through `IConfiguration`. Parent spec art_01M8RWDA6EQE371KWPFSD6M4DH already requires this. No System.Web interop component was chosen, so the parent spec's System.Web exclusion applies with no exception.

Consequences of the answers:

- The app becomes Windows-only at runtime (MSMQ.Messaging, `RunImpersonated`). The TFM stays `net10.0`, not `net10.0-windows`. CA1416 platform warnings are handled with `[SupportedOSPlatform("windows")]` or listed and justified.
- There are two ORMs: EF6 6.5.2 for the catalog and EF Core 10 for Identity only.

## Approved wave outline (plan-checkpoint: Proceed)

1. W1: SDK-style conversion of all 4 projects on their current TFMs (packages.config to PackageReference). Commits `assessment.md` and `baseline.md`.
2. W2: Common + Utilities multi-target `net472;net10.0` (EF 6.5.2; remove System.Web from the Utilities WebHelper).
3. W3: eShopLegacyMVC in-place ASP.NET Core port + eShopLegacyMVC.Test retarget to `net10.0` together, applying every decision above.
4. W4: drop transitional `net472` targets so all 4 projects are `net10.0` only.
5. Final validation Stage: depends on W1 through W4 and checks spec art_01M8RWDA6EQE371KWPFSD6M4DH (clean restore/build, tests against the 31-test baseline, smoke run).

No decision needs a research spike.
