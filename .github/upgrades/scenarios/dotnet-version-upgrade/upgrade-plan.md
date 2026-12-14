# eShopUpgrade .NET 10 upgrade plan

- **Target:** `net10.0` (user-confirmed, key `target-framework`; settled, not re-asked)
- **Scope:** whole repository: `eShopLegacy.Common`, `eShopLegacy.Utilities`, `eShopLegacyMVC`, `eShopLegacyMVC.Test`
- **Delivery:** pull requests opened for review and left unmerged
- **Evidence:** assessment Stage `tsk_01M9TY7D8WZ8T21PHBYBF8Q83T`, assessment `assessment_01M9TY97S07489C88QP3V78743`, synthesis report `art_01M9TYBZK1SMBX5SZZKPJQAGK6`, work item spec `art_01M9TY6BXSEARGKBJ61602D4YB`, planning spec `art_01M9TZ8REESB47XJ3HVRHDSF11`

## Starting state (origin/main 40c861d)

| Project | Framework | Format | Notes |
|---|---|---|---|
| eShopLegacy.Common | v4.6.1 | legacy, packages.config | EntityFramework 6.0.0 |
| eShopLegacy.Utilities | v4.6.1 | legacy, packages.config | references Common |
| eShopLegacyMVC | v4.7.2 | legacy web application | MVC 5, Web API 2, Global.asax, Autofac, EF 6.2.0, log4net 2.0.8, Application Insights 2.9.x; references Common, Utilities |
| eShopLegacyMVC.Test | v4.7.2 | legacy, packages.config | MSTest 2.2.10, Moq 4.20.72, System.Web.Mvc; references Common, eShopLegacyMVC |

The assessment covers all four projects. Findings for eShopLegacyMVC and eShopLegacyMVC.Test are partial because packages were not restored. Wave 3 re-reads those two projects after wave 1 makes them restorable.

## Decisions

All answers came from the user on 2026-12-14.

| Key | Answer | Evidence |
|---|---|---|
| aspnet-port-strategy | In-place port | System.Web, MVC 5, Web API 2 and Global.asax do not exist on net10.0. The synthesis rates eShopLegacyMVC High difficulty with 7 mandatory findings. It is a small catalog app, so no YARP side-by-side app is used. |
| ef-strategy | Keep EF6, upgrade to EntityFramework 6.5.x | Common uses EF 6.0.0 and MVC uses 6.2.0. `Database.SetInitializer` is used in Global.asax.cs and CatalogDBContextTest.cs. Connection strings use the System.Data.SqlClient provider name (Web.config). |
| autofac | Keep Autofac via Autofac.Extensions.DependencyInjection | Autofac 4.9.1, Autofac.Mvc5 4.0.2 and Autofac.WebApi2 4.3.1 are incompatible with ASP.NET Core. |
| logging | Keep log4net, upgrade to current release | log4net 2.0.8; the assessment recommends an upgrade. |
| app-insights | Microsoft.ApplicationInsights.AspNetCore | The 2.9.x .Web, .WindowsServer, .DependencyCollector, .PerfCounterCollector and Agent.Intercept packages depend on System.Web. |
| test-stack | Keep MSTest and Moq, upgrade to current versions | MSTest 2.2.10 and Moq 4.20.72 on net472. Tests reference System.Web.Mvc and port with eShopLegacyMVC. |
| plan-checkpoint | Proceed | Synthesis outline accepted. The separate Test wave is merged into the MVC port wave so that tests travel with the code they test. |

None of these decisions needs more research, so the plan has no decision spikes.

## Waves

| # | Wave | Projects | Outcome | Depends on |
|---|---|---|---|---|
| 1 | SDK-style conversion | all four | SDK-style projects with PackageReference, on their current frameworks (net461 and net472). No retargeting and no behavior change. The solution builds and existing tests pass. If the eShopLegacyMVC web project cannot convert while it stays on net472, its conversion moves to wave 3 and the reason is recorded. | none |
| 2 | Retarget libraries | eShopLegacy.Common, eShopLegacy.Utilities | Both libraries multi-target their .NET Framework TFM and net10.0, with EntityFramework 6.5.x and updated packages. The .NET Framework projects that consume them still build. | 1 |
| 3 | ASP.NET Core in-place port | eShopLegacyMVC, eShopLegacyMVC.Test | eShopLegacyMVC runs on ASP.NET Core on net10.0. It has Program.cs, Autofac.Extensions.DependencyInjection, appsettings.json, EF 6.5.x, current log4net and Microsoft.ApplicationInsights.AspNetCore. Catalog features and Web API routes are unchanged. Tests run on net10.0 with current MSTest and Moq, and all existing tests are kept. The legacy library TFMs can be dropped. | 1, 2 |
| 4 | Final validation | solution | `dotnet build eShopLegacyMVC.sln -c Release` and `dotnet test eShopLegacyMVC.sln` pass with a .NET 10 SDK, and the work-item acceptance criteria are checked. This wave does not re-run the assessment. | 1, 2, 3 |

## Forced behavioral differences (filled in by the waves)

Each wave adds the differences the framework move forces on it. Expected entries include:

- configuration moves from Web.config to appsettings.json
- the SQL client provider changes from System.Data.SqlClient to Microsoft.Data.SqlClient under EF 6.5
- startup moves from Global.asax to Program.cs
- Application Insights configuration moves from ApplicationInsights.config to the ASP.NET Core SDK
