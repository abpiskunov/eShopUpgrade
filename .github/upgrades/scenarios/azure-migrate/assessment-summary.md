# Azure migration assessment results: eShopUpgrade

- Assessment ID: `assessment_01M8RWCX8GACNWERVRKKBV2G4K` (an earlier assessment, `assessment_01M8RWBVNV39QG18RAKFB0QYZC`, was cancelled because its metadata had no project units)
- Target: `Any` (cross-target; not a landing service)
- Source revision: `40c861dd197a519ee777c4fb3de5a995e440128e` (branch base)
- AppCAT publicationKey: `appcat-5728FADAA4A339D3-6b89ee6957de4fa1b9a3b0c7ca5167a0`, graph revision 4697, 4 projects. The publication receipt counts 24 records; the raw report and the live graph both show 12 distinct findings (2 required, 3 potential, 7 optional)
- Enrichment: `no_observations`. Five config files were inspected, with 0 secrets and 0 landing proposals recorded. Inspected: `eShopLegacyMVC/ApplicationInsights.config`, `eShopLegacyMVC/Views/Web.config`, `eShopLegacyMVC/Web.Debug.config`, `eShopLegacyMVC/Web.Release.config`, `eShopLegacyMVC/Web.config`. Outside the bounded read: `eShopLegacy.Common/App.config`, `eShopLegacyMVC.Test/app.config`, and package manifests. `no_observations` is not proof of no secrets.
- Scope: eShopLegacyMVC, eShopLegacy.Common, eShopLegacy.Utilities, eShopLegacyMVC.Test. All four were observed; none are missing and none are extra. Application code was not edited.

## Findings by category (live graph, 12 findings visible)

| Category | Findings | Notes |
|---|---|---|
| hosting | 4 | Runtime.0002 on Common and Utilities; Scale.0001 and Scale.0002 on MVC |
| identity | 3 | Identity.0002 (required, at Web.config), Security.0002, Security.0003 |
| storage | 3 | Local.0004 (required, at log4Net.xml; rolling file appender at lines 6-7), Local.0006, Local.0009 |
| data | 1 | Database.0003 |
| other | 1 | Connection.0001 |

By project: eShopLegacyMVC 10, Common 1, Utilities 1, Test 0.

## Assessment areas (source-verified facts)

- **Runtime:** classic (non-SDK) .NET Framework projects: eShopLegacyMVC and eShopLegacyMVC.Test target 4.7.2; eShopLegacy.Common and eShopLegacy.Utilities target 4.6.1. `TargetFrameworkVersion` declarations: `eShopLegacyMVC/eShopLegacyMVC.csproj:19`, `eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj:13`, `eShopLegacy.Common/eShopLegacy.Common.csproj:12`, `eShopLegacy.Utilities/eShopLegacy.Utilities.csproj:12`. The web project uses System.Web, MVC 5.2.7, Web API 5.2.7, Autofac, log4net and Application Insights.
- **Hosting:** IIS-hosted `HttpApplication` (`Global.asax.cs:21`). App Service Windows is the best fit, but the analyzer would not accept a landing proposal. This recommendation depends on the Windows impersonation in `FileService` (see Storage/messaging). App Service's sandbox does not support domain `LogonUser` plus `WindowsIdentity.Impersonate` against a UNC share. That code path must be verified on the proposed host or replaced before App Service is confirmed. Otherwise, a Windows container or VM host that has domain connectivity would be needed.
- **Data:** EF6 `CatalogDBContext` and an ASP.NET Identity context, both using LocalDB with Integrated Security. They need Azure SQL and managed identity or Entra auth.
- **Auth:** OWIN cookie authentication (`Startup.Auth.cs:24`) with ASP.NET Identity.
- **Config/secrets:** Web.config `appSettings` hold a `files:BasePath` UNC path, service-account credentials (empty values), `weather:ApiKey` (empty) and an MSMQ path. These should move to App Service settings and Key Vault. No positive secrets were found in the inspected files.
- **Storage/messaging:** `FileService` is not plain file I/O. It P/Invokes the native `advapi32.dll` `LogonUser` (`eShopLegacyMVC/Services/FileService.cs:19-20`) with `LOGON32_LOGON_NEWCREDENTIALS`, using service-account credentials from `appSettings` (`:87`). It then runs `WindowsIdentity.Impersonate` around each list, download and upload against `Files:BasePath` (`:42`, `:54`, `:67`). This is analyzer finding Local.0009. Moving the files to Azure Files or Blob Storage does not by itself preserve this Windows/AD authentication. The impersonation must be replaced, for example with managed identity and the Blob SDK, or with Azure Files using a storage key from Key Vault or AD DS/Entra Kerberos. Either way, it has to be verified on the chosen host. `NewItemQueuePath` is an MSMQ queue, which points to Service Bus or Storage Queue.
- **External dependencies:** a weather API, Application Insights, the UNC file share, and a hard-coded private HTTP UserLookup service (`eShopLegacyMVC/Models/IdentityModels.cs:28`) that needs network connectivity (VNet integration or a hosted replacement) from Azure.
- **Blockers:** the LocalDB connection strings, the UNC share accessed through native `LogonUser` impersonation, and MSMQ.

## Limitations

- The landing proposal for eShopLegacyMVC (AppService.Windows) was **refused** with `invalid_evidence`. The publisher requires a Web SDK or unconditional executable project, and this legacy non-SDK project is not recognised. The gap is recorded here, not published.
- Analyzer coverage is partial for every project; the absence of findings is not proof of readiness.
- The report omits the CLI version and source revision.
