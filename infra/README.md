# eShopLegacyMVC – Azure infrastructure (Bicep)

Repeatable IaC for the agreed target: **Windows Azure VM (IIS) lift-and-shift**. The application code is not changed; it keeps .NET Framework 4.7.2/System.Web, MSMQ and Windows logon impersonation.

## Layout

| Path | Purpose |
|---|---|
| `main.bicep` | Resource-group-scope entry point wiring the modules |
| `modules/network.bicep` | VNet, `web` subnet, NSG |
| `modules/monitoring.bicep` | Log Analytics workspace + workspace-based Application Insights |
| `modules/keyvault.bicep` | Key Vault (RBAC, purge protection, VNet-restricted) and secrets |
| `modules/sql.bicep` | Azure SQL server + the two EF6 databases |
| `modules/vm.bicep` | Windows Server 2022 VM, CustomScriptExtension, Azure Monitor agent + DCR |
| `scripts/configure-vm.ps1` | Installs IIS/ASP.NET and the MSMQ feature, creates the share, account and queue |
| `parameters/{dev,prod}.bicepparam` | Environment values; secrets are read from environment variables |

## Resources and rationale

- **Network**: NSG allows 80/443 from the internet, SMB (445) only from the VNet, and RDP only if `rdpSourceAddressPrefix` is set (default: none; use Bastion/JIT). The subnet has `Microsoft.Sql`/`Microsoft.KeyVault` service endpoints.
- **VM**: Windows Server 2022, system-assigned identity, public IP with DNS label. The CustomScriptExtension runs `configure-vm.ps1` (embedded as base64, so no storage account is needed; the account password goes in `protectedSettings`). It installs `Web-Server`, `Web-Asp-Net45` and **`MSMQ-Server`**, and creates the private queue `newitems`. The script is idempotent: changing `shareServiceAccountPassword` changes the protected settings, so redeploying reruns the extension, which resets the existing account's password (`Set-LocalUser`); update `Files:ServiceAccountPassword` in the app configuration at the same time.
- **SQL – decision: Azure SQL Database (SQL authentication)**. The app only needs a connection string change in `Web.config` (`CatalogDBContext`, `IdentityDBContext`), which stays configuration, not code, and EF6 works unchanged. Azure SQL cannot satisfy `Integrated Security=True`; SQL auth is therefore used, and no app behavior changes. Access is limited by a VNet rule for the VM subnet. SQL on the VM was rejected for higher patching/backup burden with no benefit. Entra-only auth would need app code changes, so it is out of scope. The databases are created empty; EF6 code-first initializers create the schema as under LocalDB.
- **FileService share/identity**: the app impersonates a Windows account through `LogonUser` (`Files:ServiceAccountUsername/Domain/Password`, the keys `FileService.cs` actually reads; note the checked-in Web.config uses the non-read name `files:ServiceAccountId`, so the deployment task must add the `Files:ServiceAccountUsername` keys, otherwise the app impersonates its own IIS identity, which has no access to the share) against a UNC path (`files:BasePath`). Azure Files cannot be accessed with a local-account logon, so the VM hosts the share (`\\<vm>\eShopFiles`, data in `C:\eShopFiles` on the persistent OS disk) with a dedicated **local** service account (`eshopfiles`; the domain value is the VM name). No domain controller is required. Move to Azure Files + AD DS/Entra DS later if you need shared storage across several VMs.
- **Key Vault**: stores `sql-admin-password`, `vm-admin-password`, `files-service-account-password`, `appinsights-instrumentation-key` and optional `weather-api-key`. The VM identity gets *Key Vault Secrets User*; an optional operator gets *Secrets Officer*. Audit logs go to Log Analytics.
- **Monitoring**: Application Insights (the app already ships the AI SDK; the SDK 2.9.1 `TelemetryConfiguration` only supports the instrumentation key, so the deployment task sets it in `ApplicationInsights.config`/`APPINSIGHTS_INSTRUMENTATIONKEY`, not a connection string), VM event logs/perf counters via DCR, SQL audit and Key Vault audit to Log Analytics.

## Deploy

```powershell
$env:ESHOP_VM_ADMIN_PASSWORD  = '<strong password>'
$env:ESHOP_SQL_ADMIN_PASSWORD = '<strong password>'
$env:ESHOP_FILES_PASSWORD     = '<strong password>'
az group create -n rg-eshop-dev -l westeurope
az deployment group create -g rg-eshop-dev -f infra/main.bicep -p infra/parameters/dev.bicepparam
```

Validate offline (no subscription needed):

```powershell
az bicep build --file infra/main.bicep --stdout > $null
# Parameter files read secrets from environment variables. Run this in a throwaway shell
# (it overwrites any real values) and keep compiled output outside the checkout.
$env:ESHOP_VM_ADMIN_PASSWORD  = 'dummy-Not-A-Secret1'
$env:ESHOP_SQL_ADMIN_PASSWORD = 'dummy-Not-A-Secret1'
$env:ESHOP_FILES_PASSWORD     = 'dummy-Not-A-Secret1'
$env:ESHOP_WEATHER_API_KEY    = ''
foreach ($envName in 'dev', 'prod') {
    az bicep build-params --file "infra/parameters/$envName.bicepparam" --outfile "$env:TEMP/eshop-$envName.parameters.json"
}
Remove-Item Env:ESHOP_VM_ADMIN_PASSWORD, Env:ESHOP_SQL_ADMIN_PASSWORD, Env:ESHOP_FILES_PASSWORD, Env:ESHOP_WEATHER_API_KEY -ErrorAction SilentlyContinue
```

Outputs (`sqlServerFqdn`, `filesBasePath`, `filesServiceAccountUsername`, `newItemQueuePath`, `keyVaultName`, …) feed the later Web.config transform / deployment automation. No secrets are committed.

## Limitations

Templates are compiled only; they have not been deployed to a subscription. Application deployment, `Web.config` transforms (LocalDB → Azure SQL, share path, queue path) and smoke tests belong to the follow-up deployment task. The Azure SQL firewall/VNet rule requires the VM subnet service endpoint created here.
