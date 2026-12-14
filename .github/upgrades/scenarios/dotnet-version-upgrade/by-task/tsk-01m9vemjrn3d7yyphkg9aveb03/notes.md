# Task notes: eShopLegacyMVC.Test to SDK-style MSTest 3.x (net472)

- `eShopLegacyMVC.Test.csproj` is SDK-style on net472. MSTest.TestAdapter/TestFramework 3.11.1 (pinned), Microsoft.NET.Test.Sdk 17.14.1, Moq 4.20.72.
- SDK-style against the non-SDK WAP works. Because WAP packages.config packages do not flow, explicit PackageReferences were added at the WAP's versions: Autofac 4.9.1, log4net 2.0.8, Mvc 5.2.7, WebApi.Core 5.2.7, Identity Core/EF/Owin 2.2.3, Microsoft.Owin 4.2.2, Owin.Security and Security.Cookies 4.2.2, Security.OAuth 3.0.1, Newtonsoft.Json 12.0.1. EntityFramework 6.5.1 flows from eShopLegacy.Common (WAP uses 6.2.0; same assembly version).
- Binding redirects are auto-generated; the old manual app.config is replaced by a small one holding files:* appSettings for `FileService.Create()` tests.
- Removed: packages.config, Properties/AssemblyInfo.cs, unused System.Messaging reference. No sln change needed.
- New tests: CatalogControllerBehaviorTest, ApiControllersTest, AspNetSessionControllerTest, CatalogServiceMockTest, ApplicationModuleTest, FileServiceCreateTest, PasswordHashFixtureTest (plus MvcTestHelper). Existing tests unchanged.
- MSTEST0039 warnings for `Assert.ThrowsException` are intentional (spec: calls stay unchanged).
- Next step: retarget to net10.0, then replace System.Web mocks and these controller tests with ASP.NET Core equivalents. The hash fixture and baseline doc carry over.
