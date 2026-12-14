# Wave 1: SDK-style conversion

No retarget. Frameworks unchanged: net461 (Common, Utilities), net472 (eShopLegacyMVC, eShopLegacyMVC.Test).

## Converted
- eShopLegacy.Common, eShopLegacy.Utilities, eShopLegacyMVC.Test, eShopLegacyMVC: all `Microsoft.NET.Sdk`, PackageReference at the previous versions.
- packages.config removed from Common, MVC and Test. No `..\packages` HintPath remains.
- `GenerateAssemblyInfo=false` everywhere; existing `Properties/AssemblyInfo.cs` kept.
- No `.cs`, view or Web.config content changed. The default compile glob matches the previous explicit list (31 files).

## MVC outcome
eShopLegacyMVC converted (no fallback). The converter output was wrong and was fixed by hand: it picked `Microsoft.NET.Sdk.Web` with `OutputType Exe`; now `Microsoft.NET.Sdk`, `Library`.
- `OutputPath=bin\` with `AppendTargetFrameworkToOutputPath=false` keeps the IIS layout; `MvcBuildViews=false`.
- The System.Web family GAC references were restored as framework `Reference` items.
- Content (Views, Content, Scripts, Global.asax, ApplicationInsights.config, Web.config, Web.Debug/Release.config) stays `Content`; the evaluated Content item count (123) equals the legacy project's, including all 17 `.cshtml` views and `Views\Web.config`.

## Forced changes
- `Microsoft.NET.Test.Sdk` 16.11.0 added to Test (required by `dotnet test`).
- `Microsoft.Net.Compilers` 4.2.0 and `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` 2.0.1 stay at their versions. Under `dotnet` (Core MSBuild) their `build` assets break the build (Csc task mismatch; CodeTaskFactory unsupported). They are therefore referenced with `ExcludeAssets="build"` only when `MSBuildRuntimeType == Core`. Under Visual Studio MSBuild behaviour is unchanged. Under `dotnet build` the SDK's Roslyn compiles, and a `CopyRoslynCompilerFilesCore` target copies the package's `tools\RoslynLatest` files to `bin\roslyn` (as the package's own target does under Visual Studio MSBuild), so the CodeDom provider selected in Web.config still finds csc.exe.
- No other package version changed.

## Test baseline and results
- Baseline at 40c861d: not run. The legacy projects cannot be built here (only .NET SDK 10.0.405, no Visual Studio msbuild), so the baseline is unverified.
- After conversion: `dotnet build eShopLegacyMVC.sln -c Release` succeeds (0 errors; NU190x vulnerability warnings from old packages and an MSB3836 binding-redirect warning on Test).
- `dotnet test eShopLegacyMVC.sln -c Release`: 31 passed, 0 failed (net472).
- Not verified: an IIS/IIS Express smoke test rendering a Razor view (no IIS or SQL Server available here), and a Visual Studio msbuild build.
