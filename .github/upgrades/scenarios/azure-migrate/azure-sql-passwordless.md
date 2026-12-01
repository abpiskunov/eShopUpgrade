# Azure SQL (passwordless) - slice 0 decision and setting names

Hosting: App Service (Windows), .NET Framework 4.7.2 (ask_user `hosting-target`).

## Decision: EF6 passwordless approach

An EF6 `IDbConnectionInterceptor` (`SqlAccessTokenInterceptor`) sets `SqlConnection.AccessToken`
before a connection opens. The token comes from the App Service managed identity endpoint
(`IDENTITY_ENDPOINT` / `IDENTITY_HEADER`, resource `https://database.windows.net/`) in
`ManagedIdentityTokenProvider`, cached until 5 minutes before expiry.

Why not the alternatives: Microsoft.Data.SqlClient needs the EF 6.5 provider and an EF SQL provider swap;
Azure.Identity adds about ten transitive packages and binding redirects to a packages.config project.
The chosen approach adds no packages (System.Data.SqlClient is in-box; Newtonsoft.Json is already referenced).
It works for the system-assigned identity and, with `Sql:ManagedIdentityClientId`, a user-assigned one.
The interceptor does nothing when the connection string has Integrated Security, `User ID` or `Authentication`.
EF 6.2 has no `DbConnectionInterceptor` base class, so the interface is implemented directly.

Code: `eShopLegacyMVC/Models/Infrastructure/{ManagedIdentityTokenProvider,SqlAccessTokenInterceptor}.cs`.
`AppDbConfiguration` is registered through `<entityFramework codeConfigurationType=...>` in Web.config
(and in the test app.config).

## Settings (all overridable by App Service)

| Name | Where | Meaning |
|---|---|---|
| `CatalogDBContext` | connection string (type `SQLAzure`) | `Server=tcp:<server>.database.windows.net,1433;Initial Catalog=<catalog db>;Encrypt=True;...` no password |
| `IdentityDBContext` | connection string (type `SQLAzure`) | same for the identity database |
| `Sql:UseManagedIdentity` | app setting | `true` in Web.config/Release; `false` in Web.Debug.config |
| `Sql:ManagedIdentityClientId` | app setting | optional, user-assigned identity client id |

Web.config holds placeholder servers (`YOUR-SQL-SERVER`); slices 4/5 must set the real connection strings.

## For slices 3, 4 and 5

- The App Service identity must be a contained database user on each database:
  `CREATE USER [<app-name>] FROM EXTERNAL PROVIDER;` plus `db_datareader`, `db_datawriter`, `db_ddladmin`
  (db_ddladmin lets `CatalogDBInitializer` create tables and the `catalog_*_hilo` sequences).
- Create both databases empty (Bicep). EF `CreateDatabaseIfNotExists` treats an existing empty database as empty,
  then creates and seeds it. The identity cannot create databases. An Entra admin on the server creates the contained users.
- Slice 3 session state on SQL must not reintroduce passwords; reuse the managed identity approach.
- The `USE [...CatalogDb]` line was removed from the three `dbo.*.Sequence.sql` scripts (unsupported on Azure SQL).
- Local development: Web.Debug.config swaps in local SQL Server (.\SQLEXPRESS, integrated security) connection strings and `Sql:UseManagedIdentity=false`
  (applies to the Debug configuration). To run locally from Web.config, set the same values. Never commit a password.
- Identity users are copied in slice 5; catalog data is reseeded by the initializer.
- Tests: `CatalogDBInitializerTest` (throwaway LocalDB, Inconclusive if unavailable) asserts create + seed;
  `SqlAccessTokenInterceptorTest` covers the token interceptor.
