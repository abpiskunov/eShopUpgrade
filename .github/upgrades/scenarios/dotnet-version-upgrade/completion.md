# Completion: eShopLegacyMVC.sln on net10.0

## Destination and scope

- Destination: `net10.0` (explicit in the scenario configuration).
- Scope: all four projects of `eShopLegacyMVC.sln`: eShopLegacy.Common, eShopLegacy.Utilities, eShopLegacyMVC, eShopLegacyMVC.Test. No exclusions.

## Waves delivered

Merged to `e2e-accept1` (head `e36a263`):

- PR #40: MSMQ replacement and first-wave port (notes in `by-task/tsk-01m9zs494myxjdnbad2ay42eyh/notes.md`).
- PR #41: ASP.NET Core Identity with cookies over an EF6 store (notes in `by-task/tsk-01m9zs494myxjdnbad2ay42eyj/identity-notes.md`).
- PR #42: eShopLegacyMVC on ASP.NET Core (Web API, documents, session demo; no temporary exclusions left).
- PR #43: eShopLegacyMVC.Test on net10.0 with current MSTest.

## Decisions

- `aspnet-port-strategy`: full ASP.NET Core rewrite.
- `identity-owin-replacement`: ASP.NET Core Identity + cookies.
- `data-access`: EF6 6.5.2 retained.
- `autofac-di`: replaced by built-in DI.
- `msmq-messaging`: `ICatalogItemQueue` with `InMemoryCatalogItemQueue`.
- `library-targeting`: net10.0 only.
- `test-framework`: current MSTest (4.5.3), tests ported, count and intent kept.
- `binaryformatter-replacement`: System.Text.Json; `api/files` returns JSON.

## Exceptions

None. Every required finding is fixed.

## Known limitations (not blocking)

- Identity passwords re-hashed in V3 format can no longer be read by the old OWIN app.
- `Sequence.sql` scripts hardcode `USE` of the default catalog.
- MSMQ was replaced by an in-memory queue behind `ICatalogItemQueue`; a durable implementation is a later choice.
- `System.Web` usings remain in Utilities `WebHelper.cs` and Common `CatalogType`/`CatalogBrand`; they compile through `Microsoft.AspNetCore.SystemWebAdapters` 2.3.0.

## Check results

- `dotnet restore eShopLegacyMVC.sln`: succeeded.
- `dotnet build eShopLegacyMVC.sln`: 0 warnings, 0 errors.
- `dotnet test eShopLegacyMVC.sln`: 31 passed, 0 failed, 0 skipped.
- Target conformance: all four csproj are SDK-style (`Microsoft.NET.Sdk`; `Microsoft.NET.Sdk.Web` for eShopLegacyMVC) with `TargetFramework` exactly `net10.0`. No `packages.config`, `Global.asax` or `Web.config` remain.
- Residual sweep: no `// STUB:` markers; no TODOs in `.cs`/`.cshtml`. TODO hits exist only in vendored scripts under `wwwroot`.
- Security packages: log4net 3.6.0 (>= 3.3.0); jQuery 3.7.1 and jQuery Validation 1.21.0 vendored in `eShopLegacyMVC/wwwroot/Scripts`; no Newtonsoft.Json reference; no `Microsoft.AspNet.Identity.Owin`.
- API rules (e.g. Api.0001): the clean build with no System.Web-only APIs unresolved shows them fixed; package and framework findings are shown by the versions above.
