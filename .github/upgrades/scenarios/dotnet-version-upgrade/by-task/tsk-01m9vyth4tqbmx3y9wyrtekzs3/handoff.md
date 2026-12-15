# Handoff: Wave 2 step 2 (Identity) -> Wave 3 and final validation

Wave 2 is closed. eShopLegacyMVC has no OWIN, `Microsoft.AspNet.*`, `System.Web` or `System.Messaging` code, no `STUB:` markers, no `App_Start` folder and no csproj exclusions. Step 0's handoff (`../tsk-01m9vyth4tqbmx3y9wyrtekzs2/handoff.md`) still describes the other public surfaces; its stub section is now obsolete.

## Identity surface
- `ApplicationUser : IdentityUser` (no custom members; the unused `ZipCode` HTTP lookup and `GenerateUserIdentityAsync` were removed).
- `ApplicationDbContext : IdentityDbContext<ApplicationUser>` (EF Core, `DbContextOptions` constructor) in `Models/IdentityModels.cs`. The catalog stays on EF6 `CatalogDBContext`.
- `AccountController(UserManager<ApplicationUser>, SignInManager<ApplicationUser>)`; actions `Login`, `Register`, `LogOff` (POST), same routes and view models. `[Authorize]` on `UserInfo` challenges to `/Account/Login`.
- Registration is in `Models/Infrastructure/IdentityServiceCollectionExtensions.cs` (`AddEShopIdentity`, `EnsureIdentityDatabase`), called from `Program.cs`. It keeps the old rules: unique email, any user-name characters, password length 6 with digit/lower/upper/non-alphanumeric, lockout 5 attempts for 5 minutes (login still passes `lockoutOnFailure: false`, as before), security stamp revalidation every 30 minutes, `LoginPath=/Account/Login`.
- External-login `ChallengeResult` code was dropped: the original configured no external providers.
- Views use tag helpers (antiforgery token is automatic); `_LoginPartial` posts `LogOff` with a token. jQuery validation scripts load from `wwwroot/Scripts`.

## Identity database (decision for the spec's "no schema changes")
The original app let EF6 create the Identity 2 database (`IdentityDBContext` connection, LocalDB) on first use. The port does the same: `Database.EnsureCreated()` at startup creates the ASP.NET Core Identity schema only when the database has no tables (failures are logged, not fatal). It does not migrate or alter an existing Identity 2 database: the Core schema needs `Normalized*`, `ConcurrencyStamp` and `LockoutEnd` columns that Identity 2 tables lack. Pointing the app at a database already created by the legacy app needs either a fresh database or an additive migration, which is a decision for a person. Password hashes are compatible: Core's `PasswordHasher` verifies Identity V2 hashes, so existing passwords keep working once the rows are in a Core schema.

## Running the smoke check
```powershell
pwsh .github/upgrades/scenarios/dotnet-version-upgrade/by-task/tsk-01m9vyth4tqbmx3y9wyrtekzs3/smoke-routes.ps1 [-Port 5199] [-NoBuild] [-IdentityConnectionString <conn>]
```
It builds, starts the app (`UseMockData=true`, temp `Files__BasePath`, Identity on a throwaway LocalDB database `eShopSmokeIdentity` that is dropped afterwards), and checks every catalog, API, session, document route plus: anonymous UserInfo redirects to login, GET Login and Register, register (signs in), UserInfo shows the email, LogOff, UserInfo redirects again, login, and a rejected wrong password. It needs LocalDB or SQL Server; pass `-IdentityConnectionString` otherwise. It supersedes the step 0 script.

## Windows-only parts
`FileService` impersonation (`WindowsIdentity.RunImpersonated`, `LogonUser`, guarded by `OperatingSystem.IsWindows()`), `MsmqNewItemQueue` (`NullNewItemQueue` elsewhere), and LocalDB for the default connection strings. Transitive `System.Drawing.Common` 4.7.0 (NU1904) comes from `MSMQ.Messaging` and predates this step.
