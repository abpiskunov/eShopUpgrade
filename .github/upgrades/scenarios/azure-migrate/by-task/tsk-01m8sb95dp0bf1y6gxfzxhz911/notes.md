# LocalDB -> Azure SQL, config and logging

- `Web.config` keeps LocalDB strings for local development only.
- `Web.Release.config` swaps `CatalogDBContext`/`IdentityDBContext` to Azure SQL templates (no credentials) and replaces the EF `LocalDbConnectionFactory` with `SqlConnectionFactory`. Real values come from App Service connection strings (SQLAzure) or Key Vault references, which override web.config at runtime.
- `log4Net.xml` uses `TraceAppender` instead of a local rolling file, so App Service Application Logging / Application Insights capture output.
- Not done here (separate slices): UNC share -> Blob, MSMQ -> Service Bus, Key Vault wiring for `files:*`/`weather:ApiKey`.
