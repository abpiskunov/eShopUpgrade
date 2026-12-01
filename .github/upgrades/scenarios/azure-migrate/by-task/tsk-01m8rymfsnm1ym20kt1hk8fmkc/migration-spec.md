# eShopUpgrade: Azure migration spec (planning stage)

Source: Azure migration assessment `assessment_01M8RZYMG63ZS21670G7EQKDMK` (target `Any`, source `40c861d`,
publicationKey `appcat-8F147294CD1FD0A9-a323d7ea605849719ee62de11ef0bfbf`, 4/4 units, 12 findings: 2 required,
3 potential, 7 optional; enrichment `no_observations`, 4 config files). Assessment document:
`origin/studio/66tqsj4f/1hk8fmkb-3:.github/upgrades/scenarios/azure-migrate/by-task/tsk-01m8rymfsnm1ym20kt1hk8fmkb/azure-migration-assessment.md`.

## Agreed decisions

- Hosting (`ask_user` key `hosting-target`): Azure App Service (Windows, .NET Framework 4.8 stack) for `eShopLegacyMVC`.
- MSMQ (`CatalogController.QueueItemCreatedMessage`) -> Azure Service Bus queue `newitems`, managed identity, same XML body and label `New catalog item`.
- UNC share (`files:BasePath`) -> Azure Files share mounted into the Web App; path supplied by app setting; no service account.
- LocalDB -> Azure SQL Database (CatalogDb, IdentityDb) via App Service connection-string overrides (SQL auth, password in Key Vault reference). Managed-identity SQL is a follow-up.
- log4net `logFiles\myapp.log` (Local.0004) -> configurable location, `%HOME%\LogFiles` on App Service, unchanged default locally.
- InProc session kept with ARR affinity. No Redis, no framework retarget, no hardcoded-URL task (dead code).

## Delivery slices

| # | Slice | Depends on |
|---|---|---|
| 0 | Replace MSMQ with Azure Service Bus (code + tests) | - |
| 1 | App Service runtime readiness: log location + file-store configuration (code/config + tests) | - |
| 2 | Infrastructure as code + build/deploy pipeline | 0, 1 |
| 3 | Provision, migrate data, deploy, smoke-test in Azure | 2 |

## Open questions carried to slices

- Consumer of the `newitems` queue is outside this repo; slice 3 records owner and cutover order.
- Existing production data vs LocalDB seed: slice 3 asks (`ask_user` key `eshop-data-migration`).
- Subscription, resource group, region: slice 3 asks (`ask_user` key `eshop-azure-subscription`).
- Azure Files mount + `WindowsIdentity.Impersonate(current token)` on App Service Windows: slice 2 cites platform docs, slice 3 smoke-tests. If unsupported, stop and report; a Blob SDK change would be a new task.

## Rollback

`Web.config` keeps on-premises defaults; Azure values come only from App Service settings. Rollback = redeploy
the previous package (or keep serving from the on-premises site until cutover); the MSMQ consumer must switch to
Service Bus at the same cutover.

## Build and test (this machine)

```
MSBuild eShopLegacyMVC.sln -t:restore -p:RestorePackagesConfig=true
MSBuild eShopLegacyMVC.sln -p:Configuration=Debug -p:TargetFrameworkVersion=v4.7.2
vstest.console.exe eShopLegacyMVC.Test\bin\Debug\eShopLegacyMVC.Test.dll
```
Baseline at `40c861d`: build OK, 31/31 tests pass.
