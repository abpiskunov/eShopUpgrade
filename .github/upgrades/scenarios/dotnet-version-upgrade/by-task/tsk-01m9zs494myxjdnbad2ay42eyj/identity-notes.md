# eShopLegacyMVC identity port (Task 2)

- Auth: ASP.NET Core Identity (`AddIdentityCore` + `AddIdentityCookies`), cookie `LoginPath=/Account/Login`, stamp validation every 30 min. Configured in `Program.cs`.
- Store: `Models/Identity/ApplicationUserStore.cs` on EF6 (`ApplicationDbContext`) over the Identity 2 tables. `ApplicationUser` is a POCO with the Identity 2 columns.
- Normalized names are not stored (no columns in Identity 2); lookups compare UPPER(column) with the normalized input, so they do not depend on collation. Role and claim changes are staged and committed by the validated user update.
- Schema: created on first use only when the database is missing; an existing database skips EF's model-compatibility check.
- Password hashing: `PasswordHasherCompatibilityMode.IdentityV3`. Identity 2 (V2) hashes verify and are re-hashed to V3 on the next successful sign-in; the old OWIN app can no longer read re-hashed users.
- Login keeps `lockoutOnFailure: false`, as before.
- `WeatherService` uses `HttpClient` and System.Text.Json (Newtonsoft.Json removed).
