# Handoff: Wave 2 step 2 (Identity) -> Wave 3 and final validation

Wave 2 is closed. eShopLegacyMVC has no OWIN, `Microsoft.AspNet.*`, `System.Web` or `System.Messaging` code, no `STUB:` markers, no `App_Start` folder and no csproj exclusions. Step 0's handoff (`../tsk-01m9vyth4tqbmx3y9wyrtekzs2/handoff.md`) still describes the other public surfaces; its stub section is now obsolete.

## Identity surface
- `ApplicationUser : IdentityUser` (no custom members; the unused `ZipCode` HTTP lookup and `GenerateUserIdentityAsync` were removed).
- `ApplicationDbContext : IdentityDbContext<ApplicationUser>` (EF Core, `DbContextOptions` constructor) in `Models/IdentityModels.cs`. The catalog stays on EF6 `CatalogDBContext`.
- `AccountController(UserManager<ApplicationUser>, SignInManager<ApplicationUser>)`; actions `Login`, `Register`, `LogOff` (POST), same routes and view models. `[Authorize]` on `UserInfo` challenges to `/Account/Login`.
- Registration is in `Models/Infrastructure/IdentityServiceCollectionExtensions.cs` (`AddEShopIdentity`, `EnsureIdentityDatabase`), called from `Program.cs`. It keeps the old rules: unique email, any user-name characters, password length 6 with digit/lower/upper/non-alphanumeric, lockout 5 attempts for 5 minutes (login still passes `lockoutOnFailure: false`, as before), security stamp revalidation every 30 minutes, `LoginPath=/Account/Login`.
- External-login `ChallengeResult` code was dropped: the original configured no external providers.
- Views use tag helpers (antiforgery token is automatic); `_LoginPartial` posts `LogOff` with a token. jQuery validation scripts load from `wwwroot/Scripts`.

## Identity database (the spec forbids schema changes)
The original app let EF6 create the Identity 2 database (`IdentityDBContext` connection, LocalDB) on first use. The EF Core model in `Models/IdentityModels.cs` is mapped onto the existing Identity 2 tables, so a database created by the legacy app works unchanged:
- `LockoutEnd` maps to `LockoutEndDateUtc` (`datetime`, UTC) through a value converter.
- `NormalizedUserName`, `NormalizedEmail`, `NormalizedName` and `ConcurrencyStamp` are not mapped (Identity 2 has no such columns). `ApplicationUserStore` and `ApplicationRoleStore` look up by `UserName`, `Email` and `Name`; SQL Server's case-insensitive collation preserves the old matching.
- `ProviderDisplayName` is not mapped; the token, passkey and role-claim entities are ignored (Identity 2 has no such tables and the app uses none). `ApplicationRoleStore.GetClaimsAsync` returns no claims, so sign-in works for accounts that have role memberships (`AspNetUserRoles`), which were tested.
- `EnsureCreated()` at startup creates the same Identity 2-shaped tables only when the database has none. It never alters an existing database.
Password hashes: Core's `PasswordHasher` verifies Identity V2 hashes; this was tested with a V2 hash in a legacy-shaped database (see the smoke runs below). Limits: external logins and roles are mapped but untested; two-factor, phone and password-reset token flows need the missing token table and are not supported (they were never used).

## Running the smoke check
```powershell
pwsh .github/upgrades/scenarios/dotnet-version-upgrade/by-task/tsk-01m9vyth4tqbmx3y9wyrtekzs3/smoke-routes.ps1 [-Port 5199] [-NoBuild] [-IdentityConnectionString <conn>] [-LegacyUserEmail <e> -LegacyUserPassword <p>]
```
It builds, starts the app (`UseMockData=true`, temp `Files__BasePath`), and checks every catalog, API, session and document route plus: anonymous UserInfo redirects to login, GET Login and Register, register (signs in), UserInfo shows the email, LogOff, UserInfo redirects again, login, a rejected wrong password and, when given, login of a pre-existing legacy user. Without `-IdentityConnectionString` it creates a uniquely named LocalDB database (`eShopSmoke_<guid>`) and drops only that one; a connection string you supply is never dropped. It needs LocalDB or SQL Server.

## Windows-only parts
`FileService` impersonation (`WindowsIdentity.RunImpersonated`, `LogonUser`, guarded by `OperatingSystem.IsWindows()`), `MsmqNewItemQueue` (`NullNewItemQueue` elsewhere), and LocalDB for the default connection strings. Transitive `System.Drawing.Common` 4.7.0 (NU1904) comes from `MSMQ.Messaging` and predates this step.
