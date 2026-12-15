# Wave 2 step 1: eShopLegacyMVC ASP.NET Core port

eShopLegacyMVC is now an SDK-style `Microsoft.NET.Sdk.Web` project on net10.0 hosted by `Program.cs`. Identity (OWIN) is excluded from compilation and stubbed.

## Smoke check

```powershell
pwsh .github/upgrades/scenarios/dotnet-version-upgrade/by-task/tsk-01m9vyth4tqbmx3y9wyrtekzs2/smoke-routes.ps1 [-Port 5199] [-NoBuild]
```

It builds, starts the app with `UseMockData=true` and `Files__BasePath` set to a temp folder, requests the catalog, Details/Create/Edit/Delete, `items/1/pic`, `api/brands`, `api`, `api/files`, AspNetSession GET and POST, Documents Index/Upload/UploadDocument and UserInfo, then stops the app. UserInfo must redirect to `/Account/Login` (it 404s until the Identity task adds the Account routes).
