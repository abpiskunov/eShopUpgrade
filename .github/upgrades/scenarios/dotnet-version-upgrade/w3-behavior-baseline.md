# W3 behavior baseline (eShopLegacyMVC at 40c861d)

Derived from `App_Start/RouteConfig.cs`, `App_Start/WebApiConfig.cs`, controller attributes, `Web.config`
and `Global.asax.cs`. The port must keep these unless the PR notes call out an intentional change.
The tests in `eShopLegacyMVC.Test` lock the controller, service, module and hash behavior below.

## MVC routes

Registration order: `MapMvcAttributeRoutes()`, ignore `{resource}.axd/{*pathInfo}`, then the conventional route.

| Route | Template | Verb | Result / status |
|---|---|---|---|
| Conventional `Default` | `{controller}/{action}/{id}` defaults `Catalog/Index`, `id` optional | per action | see below |
| Attribute `GetPicRouteTemplate` | `items/{catalogItemId:int}/pic` | GET | PicController.Index: 200 image file (mime from extension: png, gif, jpg/jpeg, bmp, tiff, wmf, jp2, svg, else `application/octet-stream`); 400 if id <= 0; 404 if item missing |
| Attribute | `api` | `[HttpGet]` | `Api.CatalogController2.Index` (an MVC controller, not Web API) returns `Json(new { Message = "Hello World!" })` with MVC 5's default `JsonRequestBehavior.DenyGet`. A real GET therefore throws `InvalidOperationException` (HTTP 500 via `HandleError`/yellow screen); it does not return 200 JSON. The action result's `Data` is `{ Message = "Hello World!" }`, which is all the unit test can assert. The port must not silently change this without a PR note |

Verb column legend: "GET (intended)" means the action has no verb attribute, so MVC 5 accepts any verb (GET, POST, ...) for it; the verb is what the views use, not what is enforced. "POST (enforced)" means `[HttpPost]` is present. Status outcomes: view = 200, `RedirectToAction` = 302, `HttpStatusCodeResult(BadRequest)` = 400, `HttpNotFound()` = 404.

Conventional actions (all `{controller}/{action}/{id?}`):

| Controller | Action | Verb | Notes / status |
|---|---|---|---|
| Catalog | Index(pageSize=10, pageIndex=0) | GET (intended) | 200 view with `PaginatedItemsViewModel<CatalogItem>`; PictureUri set to absolute pic route URL |
| Catalog | Details(int? id) | GET (intended) | 400 if id null; 404 if not found; else 200 view with CatalogItem (PictureUri set) |
| Catalog | Create() | GET (intended) | 200 view, ViewBag.CatalogBrandId (Id/Brand) and ViewBag.CatalogTypeId (Id/Type) SelectLists |
| Catalog | Create(item) | POST (enforced), antiforgery | `Bind(Include=Id,Name,Description,Price,PictureFileName,CatalogTypeId,CatalogBrandId,AvailableStock,RestockThreshold,MaxStockThreshold,OnReorder)`; valid: CreateCatalogItem, send MSMQ message (`NewItemQueuePath`, XmlMessageFormatter, label "New catalog item", unconditional, even with mock data), 302 to Index; invalid: 200 view with lists |
| Catalog | Edit(int? id) | GET (intended) | 400 / 404 / 200 view with SelectLists preselected |
| Catalog | Edit(item) | POST (enforced), antiforgery | `Bind(Exclude=PictureUri,CatalogType,CatalogBrand)`; valid: UpdateCatalogItem, 302 to Index; invalid: 200 view with lists |
| Catalog | Delete(int? id) | GET (intended) | 400 / 404 / 200 view |
| Catalog | DeleteConfirmed(int id) (`ActionName("Delete")`) | POST (enforced), antiforgery | RemoveCatalogItem, 302 to Index |
| Documents | Index | GET (intended) | 200 view of file names from FileService |
| Documents | Download(filename) | GET (intended) | `OutputCache(VaryByParam=filename, Duration=int.MaxValue)`; 200 file with `MimeMapping`, download name = filename |
| Documents | Upload | GET (intended) | 200 view. Because `UploadDocument` has a different action name, a POST to `Documents/Upload` also selects this action and returns the same view (verified with MVC action selection) |
| Documents | UploadDocument | POST (enforced) | saves `Request.Files` via FileService, 302 to Index |
| AspNetSession | Index | GET (intended) | 200 view, model = `Session["DemoItem"]` |
| AspNetSession | Index(SessionDemoModel) | POST (enforced), antiforgery | stores model in `Session["DemoItem"]`, 200 view with model |
| UserInfo | Index | GET (intended) | `[Authorize]`: anonymous requests get 302 to `/Account/Login?ReturnUrl=...` (OWIN cookie `LoginPath`); authenticated 200 view |
| Account | Login(returnUrl) | GET (intended), AllowAnonymous | 200 view; ViewBag.ReturnUrl = returnUrl. Controller is `[Authorize]` |
| Account | Login(model, returnUrl) | POST (enforced), AllowAnonymous, antiforgery | invalid model: 200 view; Success: 302 to `returnUrl` if local, else to Catalog Index (`RedirectToLocal`); LockedOut: 200 view `Lockout`; Failure: 200 view with model error "Invalid login attempt." |
| Account | Register | GET (intended), AllowAnonymous | 200 view |
| Account | Register(model) | POST (enforced), AllowAnonymous, antiforgery | created: signs in (non-persistent), 302 to Catalog/Index; invalid model or Identity errors: 200 view with errors |
| Account | LogOff | POST (enforced), antiforgery | signs out application cookie, 302 to Catalog/Index |

Global filter: `HandleErrorAttribute`. Cookie auth: `LoginPath=/Account/Login`, application cookie type.

## Web API routes (`api/*`)

Attribute routes mapped first, then `DefaultApi`: `api/{controller}/{id}` with `id` optional. Verb is chosen by method name.

| URL | Verb | Controller | Result / status |
|---|---|---|---|
| `api/brands` | GET | BrandsController.Get | 200 list of CatalogBrand |
| `api/brands/{id}` | GET | BrandsController.Get(id) | 200 CatalogBrand; 404 |
| `api/brands/{id}` | DELETE | BrandsController.Delete | 200 if brand exists (nothing is deleted, demo only); 404 if not |
| `api/files` | GET | FilesController.Get | 200 JSON array `[{"Id":1,"Brand":"Azure"},...]` (after W2; previously BinaryFormatter). No Content-Type header is set today |

## Configuration (Web.config defaults at 40c861d)

appSettings:

| Key | Default |
|---|---|
| `webpages:Version` | `3.0.0.0` |
| `webpages:Enabled` | `false` |
| `ClientValidationEnabled` | `true` |
| `UnobtrusiveJavaScriptEnabled` | `true` |
| `UseMockData` | `false` |
| `UseCustomizationData` | `false` |
| `files:BasePath` | `\\bvtsrv2\Team\MikeRou\eShopFiles` |
| `files:ServiceAccountId` | `` (empty) |
| `files:ServiceAccountDomain` | `` (empty) |
| `files:ServiceAccountPassword` | `` (empty) |
| `weather:ApiKey` | `` (empty) |
| `NewItemQueuePath` | `FormatName:DIRECT=OS:servername\private$\newitems` |

Known mismatch, preserved (not fixed): `FileService.Create()` reads `Files:ServiceAccountUsername` (AppSettings keys are
case-insensitive, so `Files:` equals `files:`) but Web.config defines `files:ServiceAccountId`. The username is therefore always
null and no impersonation login happens. `FileServiceCreateTest` locks this.

connectionStrings (both `System.Data.SqlClient`):

| Name | Default |
|---|---|
| `CatalogDBContext` | `Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Microsoft.eShopOnContainers.Services.CatalogDb; Integrated Security=True; MultipleActiveResultSets=True;` |
| `IdentityDBContext` | `Data Source=(LocalDb)\MSSQLLocalDB; Initial Catalog=Microsoft.eShopOnContainers.Services.IdentityDb; Integrated Security=True` |

Other Web.config settings: `sessionState mode=InProc`, culture `en-US`, EF default connection factory LocalDb `mssqllocaldb`,
Application Insights and Telemetry modules, session module `SessionStateModuleAsync`.

## Session keys

| Key | Set by | Value |
|---|---|---|
| `DemoItem` | AspNetSessionController POST | `SessionDemoModel` (IntSessionItem, StringSessionItem) |
| `MachineName` | `Session_Start` in Global.asax | `Environment.MachineName` |
| `SessionStartTime` | `Session_Start` in Global.asax | `DateTime.Now` |

## DI registrations (ApplicationModule)

| `UseMockData` | ICatalogService | Others |
|---|---|---|
| `true` | `CatalogServiceMock`, single instance | `CatalogDBContext` and `CatalogDBInitializer` per lifetime scope, `CatalogItemHiLoGenerator` single instance |
| `false` | `CatalogService`, per lifetime scope | same; Global.asax also sets `CatalogDBInitializer` as the EF initializer |

Mock data: 12 items (ids 1-12), 5 brands (Azure, .NET, Visual Studio, SQL Server, Other), 4 types (Mug, T-Shirt, Sheet, USB Memory Stick).

## Password hashes

`eShopLegacyMVC.Test/TestData/identity-v2-password-hash.json` holds a password (`Pass@word1`) and its Identity 2.2.3
`PasswordHasher` hash (v2 format: version byte 0, 16-byte salt, 32-byte PBKDF2-SHA1 subkey, 1000 iterations). The port must verify it
and rehash to the v3 format on login.

## Not covered by tests yet

- `POST Catalog/Create` sends to MSMQ unconditionally and cannot be unit-tested; the port step adds the test behind `INewItemQueue`.
- Views, bundles, auth cookie flow, Application Insights, log4net output and EF/DB behavior (needs LocalDB).
