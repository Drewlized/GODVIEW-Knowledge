# BROWSER · Wrong tab, cancelled search or false success

**Revalidate the active tab, document and intended editable field before each mutation. Check the requested result in that document after submission.**

Astra · Browser targeting · EXPERIMENTALLY TESTED  
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#7](https://github.com/Drewlized/Godview/pull/7) · [#12](https://github.com/Drewlized/Godview/pull/12) · [#15](https://github.com/Drewlized/Godview/pull/15) · [#16](https://github.com/Drewlized/Godview/pull/16) · [#17](https://github.com/Drewlized/Godview/pull/17) · [#18](https://github.com/Drewlized/Godview/pull/18) · [#19](https://github.com/Drewlized/Godview/pull/19) · P0-09 · P0-10

## Diagnosis

The combined #19 workflow applies pinned slices for #14–18, #20 and #21. Treat those test results as evidence for that overlay. Inspect the pinned matrix before assuming any individual change is on the canonical branch. A matching title or changed URL alone cannot establish the right target.

## Implementation and alternatives

Use local Chrome fixture pages and a disposable session. Record opaque tab and document identity, normalized intent, field identity and cancellation generation. Test same-title tabs, duplicate links, navigation between lookup and invocation, address bar versus site field, quoted query terms and cancellation after typing. Preserve payload spelling. Stop on stale focus. Re-resolve after navigation only for a still-authorized operation.

## Acceptance, limits and prior failures

Require zero writes after observed cancellation, no action on ambiguous matches and a positive same-tab result with expected text. Keep explicit new-tab cases separate. Measure dispatch and confirmed-effect latency. The 60-case combined result is historical, not proof on other browsers or a new merge.

## Evidence

[OrdinalTabs.ChooseTab](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/OrdinalTabs.cs#L24) · [TabWork.RunTabWork](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/TabWork.cs#L23) · [PageLinks.PageIntent](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/PageLinks.cs#L19) · [BrowserOps.SearchFocus](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/BrowserOps.cs#L37) · [Wiki.SearchWiki](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Wiki.cs#L22)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Desktop DPI · Win32](https://learn.microsoft.com/en-us/windows/win32/hidpi/high-dpi-desktop-application-development-on-windows) · [Figure 18](../archive/expanded-2026-12-29/figures/01-18.md)

Related · [VISION](VISION.md) · [SCROLL](SCROLL.md) · [TURN](TURN.md)
