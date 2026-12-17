# Assessment caveats (read with `../../assessment.md`)

The rendered `assessment.md` and its API list are generated and must not be edited. They read as
comprehensive, but the scan reported incomplete inventory/findings coverage for all 4 projects
(non-SDK, `packages.config`). Treat every list there as **observed findings**, not an exhaustive list.

- Known gap: `eShopLegacyMVC/Views/Shared/_Layout.cshtml:8-9` uses `Styles.Render`/`Scripts.Render`
  (System.Web.Optimization). Razor views are not analysed for API usage; `Feature.0001` (bundling) covers it only via C# usage.
  Expect more System.Web usage in `.cshtml` views, `Web.config` and `Global.asax`.
- Severity: the rendered project page labels the five NuGet.0004 security rows Optional. The live graph
  rule is **required** (security). Use required.
- NuGet.0001 splits into two groups:
  - Upgrade candidates (a supported version exists): jQuery 3.3.1 -> 3.7.1, jQuery.Validation 1.17.0 -> 1.21.0,
    log4net 2.0.8 -> 3.3.0.
    Microsoft.AspNet.TelemetryCorrelation 1.0.5 -> 1.0.3 is a suggested downgrade; validate before acting
    (likely removed with the Application Insights/System.Web port).
    Newtonsoft.Json 12.0.1 -> 13.0.1 is a security bump (NuGet.0004).
  - Replace/remove ("No supported version found"): Owin, Microsoft.Owin*, Microsoft.AspNet.Identity.*,
    Autofac.Mvc5, Autofac.WebApi2, Microsoft.AspNet.WebApi.*, Microsoft.AspNet.Web.Optimization,
    Microsoft.ApplicationInsights.Web / Agent.Intercept.
- Buildable wave boundaries: `eShopLegacyMVC.csproj` references both libraries (~lines 463-467), and
  `eShopLegacy.Utilities/WebHelper.cs:7` uses System.Web. A net10.0-only library wave breaks the still-net472 MVC
  project. Either keep a legacy-compatible target (`netstandard2.0` or `net461;net10.0`; Utilities needs
  System.Web replaced or conditionally compiled first) until the MVC wave lands, or group libraries, MVC and tests
  in one wave.
- Package conversion options: `convert_project_to_sdk_style` (automated, then hand-review of
  packages.config -> PackageReference, binding redirects and web-project items) vs manual csproj rewrite. For the
  MVC web project the SDK-style `Microsoft.NET.Sdk.Web` rewrite is part of the Core port, not a standalone conversion.
