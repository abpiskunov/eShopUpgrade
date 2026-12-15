# Identity port (W2 task 2)

- Store: custom `ApplicationUserStore` (IUserPasswordStore, IUserEmailStore, IUserSecurityStampStore, IUserLockoutStore) over an EF6 `ApplicationDbContext` mapped to the existing Identity v2 `AspNetUsers` table. Chosen so no Core-only columns or tables are needed and no schema change or second schema updater exists (initializer is null).
- Hasher: `PasswordHasherCompatibilityMode.IdentityV2` (PBKDF2-SHA1, 1000 iterations), so v2 hashes verify and new hashes stay readable by the old schema.
- Cookie auth via `AddIdentityCookies`, login path `/Account/Login`; `UseAuthentication`/`UseAuthorization` follow `UseSession` and routing.
- Name and email lookups rely on the SQL Server case-insensitive collation (no normalized columns).
- Not mapped: AspNetRoles, AspNetUserRoles, AspNetUserClaims, AspNetUserLogins (the app uses no roles, claims or external logins).
- Verification: Release build 0 errors (no NU1202/NU1701); sweep found no STUB/Microsoft.AspNet.*/Owin/etc. under eShopLegacyMVC (eShopLegacyMVC.Test/packages.config remains, W3); a hand-built v2 hash verified with the configured hasher.
- Smoke with UseMockData=true: `/`, Catalog index/Details/1/Create/Edit/1/Delete/1, `/items/1/pic`, Account/Login, Account/Register, AspNetSession, Documents, `/api/catalog`, `/api/brands`, `/api/files` all 200; POST Account/LogOff 302 `/`; anonymous UserInfo 302 to login.
- LocalDB end to end (scratch DB with the v2 AspNetUsers DDL, dropped afterwards): register, UserInfo, log off, bad login (200 invalid), good login (302), UserInfo all behaved correctly.
- `ApplicationUser.ZipCode` stays lazy and is ignored by EF; nothing calls the network at login.
