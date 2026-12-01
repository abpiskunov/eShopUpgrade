# eShopUpgrade Azure migration plan

Source: Azure migration assessment `assessment_01M8RZYMG63ZS21670G7EQKDMK` (target Any, source `40c861d`,
publicationKey `appcat-8F147294CD1FD0A9-a323d7ea605849719ee62de11ef0bfbf`, 4/4 units, 12 findings:
2 required, 3 potential, 7 optional). Hosting target (ask_user `hosting-target`): Azure App Service (Windows,
.NET Framework 4.8 stack). Spec: [migration-spec.md](migration-spec.md).

## Delivery steps

| # | Step | Depends on | Justified by |
|---|------|------------|--------------|
| 0 | Replace MSMQ with Azure Service Bus (code + tests) | - | Source fact: `CatalogController.QueueItemCreatedMessage` uses `System.Messaging`; MSMQ is unavailable on App Service |
| 1 | App Service runtime readiness: configurable log4net location, file-store configuration (code/config + tests) | - | Local.0004 (required), Identity.0002 (required) |
| 2 | Infrastructure as code (Bicep) and GitHub Actions build/deploy pipeline | 0, 1 | Connection.0001, Database.0003, Security.0002, Security.0003 plus hosting target |
| 3 | Provision, migrate data, deploy, smoke-test and hand-off docs | 2 | Parent goal: running and validated in Azure |

## Not planned (with reason)

- Session-state externalization (Scale.0002): InProc kept with ARR affinity.
- Hardcoded URLs (Local.0006): `WeatherService` and `ApplicationUser.ZipCode` are dead code.
- Framework retarget (Runtime.0002, optional): the App Service .NET Framework 4.8 runtime runs 4.6.1/4.7.2 assemblies.
- Managed-identity SQL via Microsoft.Data.SqlClient: follow-up; first delivery uses SQL auth via Key Vault reference.
- NuGetGallery: no cross-repository dependency.

## Open items owned by steps

- `newitems` queue consumer (outside this repository): step 3 records owner and cutover order.
- Data migration vs. seed: step 3, ask_user `eshop-data-migration`.
- Subscription/resource group/region: step 3, ask_user `eshop-azure-subscription`.
- Azure Files mount on App Service Windows code apps plus `WindowsIdentity.Impersonate` of the current token:
  step 2 cites current documentation, step 3 smoke-tests; if unsupported, stop and report (Blob SDK change would be a new task).
