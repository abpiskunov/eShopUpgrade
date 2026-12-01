# Specification: Azure migration of eShopUpgrade (migration planning stage)

Task `tsk_01M8RSB29G8CARMM6GQ80B3YJ9`. Base commit `40c861dd197a519ee777c4fb3de5a995e440128e`.
Inputs: Azure migration assessment `assessment_01M8RSD5KN5QM2G1Y632E94HNY` (completed, target `Any`, 4/4 projects, 12 live findings) and `migration-planning-investigation.md` in this folder.

## Agreed target (authority fence)

- `hosting-target` answer: **Azure App Service (Windows)**, eShopLegacyMVC stays on **.NET Framework 4.7.2** (ASP.NET MVC 5 / Web API 2 / OWIN / EF6). No ASP.NET Core port.
- Replace machine-local/on-prem dependencies with Azure equivalents:
  - LocalDB (`CatalogDBContext`, `IdentityDBContext`) -> Azure SQL Database
  - UNC share `files:BasePath` + `LogonUser`/`WindowsIdentity.Impersonate` (`Services/FileService.cs`) -> Azure Blob Storage
  - MSMQ `System.Messaging` (`Controllers/CatalogController.cs`, `NewItemQueuePath`) -> Azure Service Bus queue
- Supporting services: Key Vault (secrets), Application Insights (logs/telemetry), system-assigned managed identity for app-to-Azure auth.

## Scope

In scope: `eShopLegacyMVC` (the only deployable unit), its tests, `eShopLegacy.Common` / `eShopLegacy.Utilities` only where a slice needs it, new IaC and CI/CD files, migration docs under `.github/upgrades/scenarios/azure-migrate/`.

Out of scope: retargeting the net461 libraries (Runtime.0002), static-content offload (Scale.0001), ASP.NET Core port, unrelated refactoring or package upgrades, the external consumer of the `newitems` queue, the NuGetGallery repository.

## Delivery slices (planning phase creates these, with explicit edges)

| # | Slice | Findings resolved | Depends on |
|---|---|---|---|
| 0 | Azure SQL Database for catalog and identity data | Connection.0001, Database.0003 (if used), LocalDB | - |
| 1 | Blob Storage for documents (FileService) | Identity.0002, Local.0009, Security.0002 | - |
| 2 | Service Bus for new-item messages (CatalogController) | MSMQ (source-verified) | - |
| 3 | App Service runtime readiness: log4net -> App Insights/App Service logs, out-of-proc session on Azure SQL, configurable UserLookup endpoint, weather key from config | Local.0004, Scale.0002, Local.0006, Security.0003 | 0 |
| 4 | Bicep IaC + GitHub Actions build/test/deploy | all settings from 0-3 | 0, 1, 2, 3 |
| 5 | Provision, migrate data, deploy, smoke test, hand-off docs | blockers verified in Azure | 4 |

## Behavior to preserve

- Catalog list/details/create/edit/delete, pictures (`PicController`), Web API endpoints, login/register (OWIN cookie + ASP.NET Identity), documents list/download/upload, session demo, new-item notification on catalog create.
- `CatalogDBInitializer` still creates and seeds the catalog on an empty database.
- New-item message keeps the current body (XML-serialized `CatalogItem`) and label semantics; the contract is documented for the external consumer.

## Rollback and data integrity

- Each slice keeps its replaced dependency selectable by configuration only where that is cheap; otherwise rollback is redeploying the previous build. The rollback procedure is documented in the hand-off doc.
- On-prem sources (LocalDB/SQL databases, UNC share, MSMQ queue) are not modified or deleted by the migration.
- Identity users and share documents are migrated only after the user confirms which data to copy; counts are compared source vs target and recorded.

## Validation commands (repository root, Windows)

```
nuget restore eShopLegacyMVC.sln -NonInteractive
"C:\Program Files\Microsoft Visual Studio\18\Main\MSBuild\Current\Bin\MSBuild.exe" eShopLegacyMVC.sln /t:Rebuild /p:Configuration=Debug /p:TargetFrameworkFallbackSearchPaths=Q:\.da\caches\nuget\microsoft.netframework.referenceassemblies.net461\1.0.3\build
"C:\Program Files\Microsoft Visual Studio\18\Main\Common7\IDE\Extensions\TestPlatform\vstest.console.exe" eShopLegacyMVC.Test\bin\Debug\eShopLegacyMVC.Test.dll /TestAdapterPath:packages
```

Baseline: build succeeds, 31/31 tests pass.

## Open questions owned by slices (ask_user, never guess)

- Azure subscription, region, resource naming (slice 5).
- Reachability of `http://10.0.0.42/UserLookup.svc` from Azure: VNet/Hybrid Connection vs disabled (slice 3 makes it configurable; 4/5 decide).
- Which identity users and share documents to migrate (slice 5).
- Passwordless EF6 approach: access-token interceptor vs Microsoft.Data.SqlClient via EF 6.5 provider (slice 0 decides and records).
