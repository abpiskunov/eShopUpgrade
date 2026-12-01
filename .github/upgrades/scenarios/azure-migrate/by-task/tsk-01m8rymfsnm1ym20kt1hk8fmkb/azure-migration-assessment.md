# Azure migration assessment results: eShopUpgrade

- Assessment: `assessment_01M8RZYMG63ZS21670G7EQKDMK` (status: completed)
- Target: `Any` (cross-target; no agreed Azure service yet)
- Source revision: `40c861dd197a519ee777c4fb3de5a995e440128e` (branch base)
- Publication key: `appcat-8F147294CD1FD0A9-a323d7ea605849719ee62de11ef0bfbf`, graph revision 5250
- Enrichment: `no_observations` (landing 0, secrets 0)

## Coverage

Expected and observed units match (4/4). No units are missing, and the scan found no extra units:

- `eShopLegacyMVC/eShopLegacyMVC.csproj`
- `eShopLegacy.Common/eShopLegacy.Common.csproj`
- `eShopLegacy.Utilities/eShopLegacy.Utilities.csproj`
- `eShopLegacyMVC.Test/eShopLegacyMVC.Test.csproj`

The analyzer reports partial inventory and findings coverage for every project. That is its normal claim and does not certify full coverage.

## Findings

The analyzer reported 24 incident rows, which reduce to 12 distinct project/rule findings.

| Category | Findings | Rules |
|---|---|---|
| hosting | 4 | Runtime.0002 (Common, Utilities), Scale.0001, Scale.0002 (MVC) |
| identity | 3 | Identity.0002, Security.0002, Security.0003 (MVC) |
| storage | 3 | Local.0004, Local.0006, Local.0009 (MVC) |
| data | 1 | Database.0003 (MVC) |
| other | 1 | Connection.0001 (MVC) |

By severity: 2 required, 3 potential and 7 optional.

## Enrichment

These files were inspected (bounded inspection): `eShopLegacyMVC/Web.config`, `Web.Debug.config`, `Web.Release.config` and `ApplicationInsights.config`. The inspection produced no observations. That does not prove the files contain no secrets.

## Landing proposal: blocked

Two proposals for `eShopLegacyMVC` were refused with `invalid_evidence`:

1. `AppService.Windows`, citing the `Global.asax.cs` lines 21, 27, 30 and 33, plus the `System.Web` and `System.Web.Mvc` references at csproj lines 192 and 207.
2. `VirtualMachines.Windows`, citing the `Global.asax.cs` lines 21 and 27.

The reader's message: "A landing proposal needs a declaratively deployable Web SDK or unconditional executable project." The project is a legacy, non-SDK .NET Framework 4.7.2 web application (`ProjectTypeGuids` at line 14, `TargetFrameworkVersion` at line 19, and the `Microsoft.WebApplication.targets` import at line 433). The payload schema cannot cite those lines, because they are not `Include` declarations.

The refusal is caused by the project format, not by the chosen service. The source evidence points to App Service (Windows) on the .NET Framework 4.8 stack as the best fit. Recording that proposal requires either an SDK-style project conversion (an application edit, out of scope here) or a reader that accepts legacy web projects.

No application code was changed.
