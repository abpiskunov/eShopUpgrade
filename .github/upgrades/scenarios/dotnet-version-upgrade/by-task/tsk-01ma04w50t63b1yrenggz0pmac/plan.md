# W2 plan: eShopLegacyMVC ported to ASP.NET Core MVC on net10.0

Task `tsk_01MA04W50T63B1YRENGGZ0PMAC` (role: wave). Target `net10.0`. Scope: `eShopLegacyMVC/` only.

## Decision: one delivery Task

The wave becomes a single delivery Task, because `eShopLegacyMVC` (about 2.8k LOC) is one compile unit. The SDK-style conversion, the System.Web to ASP.NET Core API port, OWIN and Identity, Autofac, bundling and configuration must all change together before the project builds. A partial step could not be verified on its own: the old-format project cannot be converted and still build on net472 with the ASP.NET Core parts, and no adapter path was chosen. This matches the wave investigation report `art_01MA05RB72ZR631SB1YVJVQRGS`.

The scenario says to keep format conversion separate from retargeting. That rule is waived here because the recorded `aspnet-port-strategy` decision is a full port: the project has no net472 SDK-style state that is worth delivering on its own.

## Recorded decisions carried into the Task

- `aspnet-port-strategy`: full port to ASP.NET Core MVC.
- `auth-strategy`: ASP.NET Core Identity replaces OWIN cookie auth and Identity 2.
- `data-access`: keep EF6 6.5.2 for `CatalogDBContext`.
- `binary-serialization`: System.Text.Json; FilesController returns JSON.
- `msmq-messaging`: System.Messaging port package, same queue path, XML formatter and label.
- `libs-transitional-target`: Common and Utilities stay `net472;net10.0` until W4.
- `test-framework`: tests are W3.

## Evidence read in this session

- Repository at `aeb7f01` (W1 merged). `global.json` pins SDK 10.0.405. `WebHelper` on net10.0 needs `Configure(IHttpContextAccessor)`. `Serializing` on net10.0 uses System.Text.Json.
- `Global.asax.cs`: Autofac container, Web API config, filters, routes, bundles and EF initializer. `Session_Start` sets MachineName and SessionStartTime. `Application_BeginRequest` sets the log4net activityid and requestinfo values.
- `Startup.Auth.cs`: OWIN cookie with LoginPath `/Account/Login` and a 30-minute SecurityStampValidator.
- `RouteConfig` (attribute routes and `{controller}/{action}/{id}`, default Catalog/Index), `WebApiConfig` (`api/{controller}/{id}`), `FilterConfig` (HandleErrorAttribute), `BundleConfig` (jquery, jqueryval, modernizr, bootstrap and respond, and the css bundle).
- `ApplicationModule` registrations. `PicController` uses `Server.MapPath("~/Pics")`. `FilesController` uses `SerializeBinary` through HttpResponseMessage. `WeatherService` uses WebClient and Newtonsoft. `CatalogController.Create` uses MessageQueue. `DocumentsController` uses OutputCache. `FileService` uses impersonation. `_Layout.cshtml` uses Session and WebHelper.UserAgent.
- Web.config settings: connection strings `CatalogDBContext` and `IdentityDBContext`; keys UseMockData, UseCustomizationData, files:*, weather:ApiKey and NewItemQueuePath; InProc session.
- Assessment issues for the project: 16 required rules (Api.0001, NuGet.0001, NuGet.0003, NuGet.0004 security, Binding.0006, Feature.0001 through 0008, Feature.1000, Project.0001 and 0002) and 4 potential rules (Api.0002, Api.0003, NuGet.0002, Binding.0007). The delivery Task owns all of them.
- Security places: jQuery 3.3.1 (to 3.7.1), jQuery.Validation 1.17.0 (to 1.21.0), Newtonsoft.Json 12.0.1 (to 13.0.1), log4net 2.0.8 (to 3.3.0), Microsoft.AspNet.Identity.Owin (removed).
- Memory: there is no exclusion; the pinned decision covers the whole repository.

## Step

0. **eShopLegacyMVC is an SDK-style ASP.NET Core MVC app on net10.0, building and serving its pages** (task, role delivery, modify, no dependencies). Its full brief is the child's intent (`files/tasks/port-eshoplegacymvc.md` in the planning session folder). It covers the goal, the references and decisions, the file scope, the approach (Program.cs startup, routing, configuration, Identity, static assets, views, session, OutputCache, FileService, FilesController, MSMQ, App Insights, log4net, Newtonsoft) and one acceptance line per required finding.

## Known validation gap

`eShopLegacyMVC.Test` (net472, legacy) references this project and will not compile until W3. Validation for this wave is a project-level build, a vulnerable-package check and a smoke run with `UseMockData` true.
