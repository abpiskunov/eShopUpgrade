# App Service runtime settings (step 1)

Settings that step 2 (infrastructure) must set on the Windows Web App. Web.config keeps its on-premises defaults.

| Name | App Service value | Default when absent |
|---|---|---|
| `LOG_DIRECTORY` | `%HOME%\LogFiles` | log4net writes `logFiles\myapp.log` relative to the app, as before |
| `files:BasePath` | Filesystem path of the Azure Files mount, `C:\mounts\documents` | `\\bvtsrv2\Team\MikeRou\eShopFiles` (Web.config) |

`LOG_DIRECTORY` is read from app settings, then the environment (App Service app settings are exposed as both). `LogConfiguration.Apply` (called in `Application_Start`) repoints the log4net file appender to `<LOG_DIRECTORY>\myapp.log`; `%VAR%` references are expanded. Resolved paths are covered by `LogConfigurationTest`.

## File store / impersonation
- `FileService` reads `Files:ServiceAccountUsername`, but Web.config defines `files:ServiceAccountId`, so the username is always empty and `LogonUser` is never reached: the code impersonates the current process token. No code change was made and the key mismatch is intentionally not fixed (it would change behavior).
- **No service account is configured for Azure.** Do not set `files:ServiceAccount*` settings; no username or password is committed.
- Whether `WindowsIdentity.Impersonate` on the current token works against an Azure Files mount on App Service Windows is not verified here; step 3 smoke-tests it.

## Azure Files mount (step 2)
- Windows (non-container) code apps require the storage mount path /mounts/<name> (see https://learn.microsoft.com/en-us/azure/app-service/configure-connect-to-azure-storage#mount-storage-to-windows-code). Step 2 must configure the Web App storage mount (`azureStorageAccounts`) with mount path `/mounts/documents`, type AzureFiles.
- This is separate from `files:BasePath`, which holds the filesystem path the app reads: `C:\mounts\documents`.
- Live filesystem access and token behavior are verified in step 3.
