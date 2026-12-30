# SCROLL · Slow native scrolling and stale continuation

**Instrument ownership lookup, native dispatch and settlement separately. PR #20 improved checks but its reported candidate median was 943.5 ms versus 939.2 ms historical. This is not a speed improvement.**

Native execution · EXPERIMENTALLY TESTED
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#8](https://github.com/Drewlized/Godview/pull/8) · [#20](https://github.com/Drewlized/Godview/pull/20) · [#19](https://github.com/Drewlized/Godview/pull/19) · P0-11

## Diagnosis

The integration snapshot checks window, PID, bounds, age, owner and position. The candidate adds document and tab revalidation. Compare the pinned Scroll.cs files before porting. A cheap read-only helper cannot establish dispatch cost. A retired helper did not guarantee that a delayed provider had stopped.

## Implementation and alternatives

Use a disposable Windows session. Alternate historical and candidate order. Test nested panes, horizontal and vertical movement, boundaries, same-tab replacement, window movement, focus loss and manual takeover. Check ownership immediately before dispatch and on return. On ambiguous return observe the effect without a second input. Fence stale continuation after cancellation.

## Acceptance, limits and prior failures

Require zero movement before cancelled dispatch and no repeat after an uncertain dispatch. Post-dispatch movement can already have occurred. Record 100 commands per arm, p50/p95/p99 and cancellation signal-to-observation separately. Reject blind wheel fallback. Compare the independent combined run in the ledger.

## Evidence

[Scroll.NavigateScroll](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Scroll.cs#L84) · [Scroll.ApplyScroll](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Scroll.cs#L114) · [Scroll.ScrollPage](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Scroll.cs#L78) · [Scroll.VisibleScroll](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Scroll.cs#L55) · [Candidate #20](https://github.com/Drewlized/Godview/blob/7fbd965ff0cffec64e616bda3a54fcd5b87ab704/src/Scroll.cs)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Scroll percent · WPF 10](https://learn.microsoft.com/en-us/dotnet/api/system.windows.automation.scrollpattern.scrollpatterninformation.verticalscrollpercent?view=windowsdesktop-10.0) · [Figure 18](../archive/expanded-2026-12-29/figures/01-18.md)

Related · [BROWSER](BROWSER.md) · [TURN](TURN.md) · [PERF](PERF.md)

## Production timing change

[5bfaffdc32311ed939b2d61992ea77fb2f6d7870](https://github.com/Drewlized/Godview/commit/5bfaffdc32311ed939b2d61992ea77fb2f6d7870) replaces a fixed number of polls with a monotonic elapsed-time deadline and a 120 ms stable-position interval. Browser wheel settlement still waits at least 660 ms. The 1140 ms limit cannot interrupt a synchronous native provider call. Nine synthetic cases and 225 Windows offline checks passed. Measure physical latency and correct pane targeting before closing P0-11.
