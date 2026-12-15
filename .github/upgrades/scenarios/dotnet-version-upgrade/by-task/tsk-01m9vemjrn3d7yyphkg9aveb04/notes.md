# W3 step 2: eShopLegacyMVC ported to ASP.NET Core MVC (net10.0)

eShopLegacyMVC is now `Microsoft.NET.Sdk.Web` on net10.0 (same path and sln entry). eShopLegacyMVC.Test targets net10.0 on MSTest 3.11.1 and Moq 4.20.72.
Common, Utilities and Common.Test were not edited and stay `net10.0;net472`.

## Intentional behavior changes
- **GET api/files** keeps its route and data but returns `application/json` (was binary-serialized).
- **Mock-mode MSMQ no-op**: with `UseMockData=true`, `INewItemQueue` is a logging no-op. Before, the send happened even in mock mode. Without mock mode, `MsmqNewItemQueue` (MSMQ.Messaging 1.0.4) sends with `XmlMessageFormatter(typeof(CatalogItem))` and label "New catalog item". Send failures still surface.
- **Api CatalogController2 GET** keeps the original behavior: GET `/api` throws and returns HTTP 500 (MVC 5 `DenyGet`), via `DenyGetJsonResult`. It is locked by an HTTP-level test.
- **Password hashes**: existing v2 hashes verify and are rehashed to v3 on login.
- **FileService token**: the LogonUser token is now disposed (it leaked before).

## Preserved on purpose
- `files:ServiceAccountId` is defined in config, but `FileService.Create` reads `Files:ServiceAccountUsername`, so the username is never populated. This was not fixed. A test locks it.

## Identity schema (additive only)
No column is dropped or renamed. `IdentitySchemaUpgrader` adds, only when missing:
- AspNetUsers: NormalizedUserName, NormalizedEmail, ConcurrencyStamp
- AspNetRoles: NormalizedName, ConcurrencyStamp
- AspNetUserLogins: ProviderDisplayName
- tables AspNetRoleClaims and AspNetUserTokens

`LockoutEnd` maps to the existing `LockoutEndDateUtc` column.

## Configuration
`appsettings.json` holds the same keys as Web.config, with environment overrides. `Microsoft.Data.SqlClient` defaults to `Encrypt=true`, which can break the LocalDB defaults. Add `Encrypt=False` or `TrustServerCertificate=True` through an override if needed.

## Follow-ups
- Common still references EntityFramework 6.5.1, so it flows transitively into MVC. Remove it in a Common change.
- The consolidation step removes the net472 leg of Common, Utilities and Common.Test.

## Not verifiable here (for final validation)
- Real MSMQ send.
- Impersonation with a domain account (`WindowsIdentity.RunImpersonated`).
- SqlServer/LocalDB runtime, including the Identity schema upgrade on an existing database.

## Verified
- `dotnet build eShopLegacyMVC.sln`: 0 errors, 0 warnings.
- `dotnet test`: MVC.Test 66 passed; Common.Test 17 (net10.0) and 18 (net472) passed.
- `dotnet list package --vulnerable --include-transitive`: none in MVC or Test.
- Smoke run with `UseMockData=true`: `/` returned 200, and all baseline routes resolved.
