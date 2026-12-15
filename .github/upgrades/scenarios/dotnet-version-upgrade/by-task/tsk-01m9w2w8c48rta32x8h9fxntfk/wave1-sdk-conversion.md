# Wave 1: SDK-style conversion (frameworks unchanged)

- All 4 projects use `Microsoft.NET.Sdk` with PackageReference; no packages.config remains.
- Frameworks unchanged: Common/Utilities net461, MVC/Test net472.
- MVC build approach: plain `Microsoft.NET.Sdk` class library (`OutputType=Library`) with System.Web framework references; Web.config, Content and Scripts kept as Content/None. The converter first chose `Microsoft.NET.Sdk.Web` with `OutputType=Exe`, which is wrong for a System.Web app, so it was changed by hand. `dotnet build` works; no Visual Studio MSBuild needed.
- Forced changes:
  - Removed `Microsoft.Net.Compilers` 4.2.0: it breaks the SDK's Csc task (MSB4064).
  - `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` 2.0.1 kept with `ExcludeAssets="build"` because its build props use CodeTaskFactory, which fails under dotnet MSBuild. The Web.config codedom section is untouched.
  - `Microsoft.NET.Test.Sdk` pinned to 16.11.0, replacing the converter's `16.*`.
  - Removed TypeScriptToolsVersion, the `Service` item and TypeScriptCompile (index.d.ts is now a None item).
- Package versions are otherwise unchanged. Vulnerability warnings (NU190x) are pre-existing and out of scope.
