# Plan: Wave 2, eShopLegacy.Utilities to SDK-style, System.Web-free, net461;net10.0

Task `tsk_01MA1927YZCK6TJ3BDJDXJKT1D` (wave Stage under upgrade planning Stage
`tsk_01MA1892NZWDEXK8E1XEGE9VZA`). Destination `net10.0` (pinned work-item decision), with a
transitional `net461` target (decision `wave-transition`).

## Evidence read

- `eShopLegacy.Utilities/` has three files: an old-style csproj (ToolsVersion 15, v4.6.1,
  `Reference Include="System.Web"`, ProjectReference to Common, no packages.config),
  `Properties/AssemblyInfo.cs` (full assembly attributes) and `WebHelper.cs` (one property,
  `HttpContext.Current.Request.UserAgent`).
- Assessment `issues project=eShopLegacy.Utilities`: Project.0001 and Project.0002
  (required); Api.0002 ×3 at `WebHelper.cs:7` and Binding.0004 (potential). The project has
  no security findings.
- Wave 1 is merged on `e2e-graph1` (`fb29f0b`): Common is SDK-style `net461;net10.0`.
- Caller: `eShopLegacyMVC/Views/Shared/_Layout.cshtml:45` `@WebHelper.UserAgent`. It is the
  only one. The assessment and the parent intent missed it because it is in a Razor view,
  and `MvcBuildViews` is false, so a break there shows only at runtime.
- The MVC+Test wave (`…JKT1E`) depends on this wave, so the two cannot edit `_Layout.cshtml`
  at the same time.
- Wave 1 test_report `art_01MA19K5JM32RK9PG8QGWYKK5A`: the solution and MVC tests cannot
  build on this machine (MSB3644, no 4.7.2 targeting pack), and the baseline failed the same
  way.

## Decisions

- **The one-line exception in `_Layout.cshtml:45`.** The parent intent said not to touch
  eShopLegacyMVC because it believed nothing called `WebHelper.UserAgent`. The view does
  call it, so the parent's premise was wrong. I considered three options:
  (a) keep `UserAgent` under `#if NETFRAMEWORK` with a conditional `System.Web` reference.
  This violates decision `utilities-system-web` and the acceptance criterion "no System.Web
  reference".
  (b) leave the view broken for the MVC wave to fix. Every page would fail at runtime
  between the two merges.
  (c) change the one line to `@Request.UserAgent`, which reads the same
  `HttpContext.Current.Request` in MVC5, so behavior is preserved.
  Chosen: (c). It is the "callers pass the values in" shape that `utilities-system-web`
  asked for, and only that line changes outside the boundary. No memory note excludes
  eShopLegacyMVC (`search_memory` returned only the work-item decision, which says no
  exclusions).
- **Binding.0004**: no action. The project is a class library, so binding redirects do
  not apply.
- **The solution build and MVC tests** are environment-blocked here (MSB3644). The
  delivery reports that with compensating checks and does not install anything.

## Steps

0. `utilities-sdk-net10` (task, role delivery, modify): the whole wave as one change. It
   covers three small files plus one view line, which one pull request can verify. Brief:
   session file `files/tasks/utilities-sdk-net10.md`.

There is no split: the scope is atomic.

## Acceptance (this node)

See the plan artifact's acceptanceCriteria; they mirror the step's acceptance.
