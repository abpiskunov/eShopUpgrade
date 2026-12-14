# eShopLegacyMVC.Test\eShopLegacyMVC.Test.csproj

> **Partial code analysis.** Code analysis could not compile this project or resolve some of its referenced types, for example because its packages were not restored. Its API issues below are incomplete; none listed is not evidence of none.

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net472
- **Proposed Target Framework:** net10.0
- **SDK-style**: False
- **Project Kind:** ClassicClassLibrary
- **Dependencies**: 2
- **Dependants**: 0
- **Number of Files**: 7
- **Number of Files with Incidents**: 2
- **Lines of Code**: 765
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (2)** — projects this one references:

- [Q:\\.copilot_work\studio-artifacts-0e29e9a4\home\sb\k\c7w6gk3j8wp8\eShopUpgrade\eShopLegacy.Common\eShopLegacy.Common.csproj](../projects/eShopLegacy.Common.md)
- [Q:\\.copilot_work\studio-artifacts-0e29e9a4\home\sb\k\c7w6gk3j8wp8\eShopUpgrade\eShopLegacyMVC\eShopLegacyMVC.csproj](../projects/eShopLegacyMVC.md)

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 141 |  |
| ***Total APIs Analyzed*** | ***141*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.AspNet.Mvc | 5.2.7 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |
| Microsoft.AspNet.Razor | 3.2.7 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |
| Microsoft.AspNet.WebPages | 3.2.7 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |
| Microsoft.Web.Infrastructure | 1.0.0.0 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |
| System.Runtime.CompilerServices.Unsafe | 4.5.3 | 6.1.2 | 🟡 Potential | NuGet package upgrade is recommended |
| System.Threading.Tasks.Extensions | 4.5.4 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

## Binding Redirect Configuration

| Rule | Severity | Details | Recommendation |
| :--- | :---: | :--- | :--- |
| Manual redirect conflicts with auto-generated version | 🔴 Mandatory | Manual redirect for System.Threading.Tasks.Extensions targets 4.2.0.0 but auto-generation would target 4.5.4 (MSB3836 conflict) | An explicit binding redirect targets a different version than what auto-generation would produce. MSBuild will throw MSB3836 conflict error because it cannot determine which redirect wins. |
| Library-hosted entry point missing GenerateBindingRedirectsOutputType | 🟡 Potential | OutputType=Library with test framework references, GenerateBindingRedirectsOutputType not set | Project outputs a library but may host entry points (e.g., unit tests, plugins). GenerateBindingRedirectsOutputType is not set. MSBuild only generates config files for Exe output types by default — without this flag, the test runner or plugin host will look for a config file that does not exist, causing hard-to-debug failures. |
| Binding redirect forces version downgrade | 🟡 Potential | Binding redirect for System.Threading.Tasks.Extensions targets 4.2.0.0 but package provides 4.5.4 | A binding redirect's newVersion is lower than the version provided by the NuGet package. This forced downgrade usually causes a load failure at runtime because the expected assembly version is not available. |

