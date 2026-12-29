# VISION · Duration disagreement and mixed-DPI targeting

**Associate text, pixels and accessible elements with one visible target at one observation generation. Reject disagreement before invocation.**

Astra · Visual understanding · EXPERIMENTALLY TESTED  
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#1](https://github.com/Drewlized/Godview/pull/1) · [#5](https://github.com/Drewlized/Godview/pull/5) · [#14](https://github.com/Drewlized/Godview/pull/14) · [#19](https://github.com/Drewlized/Godview/pull/19) · P0-07 · P0-08

## Diagnosis

A matching duration can occur on several cards. A crop defined in WPF units can move relative to desktop pixels after a monitor change. Reference the #19 matrix for the exact duration-evidence candidate. The supplied perception diagram is conceptual.

## Implementation and alternatives

Capture the viewport, monitor origin, scale and element bounds together. Intersect the crop with visible bounds. Track screen versus window coordinates explicitly. Compare UIA labels with OCR on the same card. Treat MSAA as another candidate observation. On focus, scale, display or document change discard cached coordinates. Revalidate ownership at the last dispatch boundary.

## Acceptance, limits and prior failures

Test 100%, 125% and 150% scales, negative monitor origins, clipped and duplicate cards, overlay occlusion and a positive unique target. Record wrong activations, abstentions and time to verified effect. The reported 625 duration controls do not establish multi-monitor correctness. A single-display pass is insufficient.

## Evidence

[VisualCards.ClipLength](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/VisualCards.cs#L28) · [VisualCards.RequestedLength](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/VisualCards.cs#L36) · [PageLinks.PageAnchor](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/PageLinks.cs#L65)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Desktop DPI · Win32](https://learn.microsoft.com/en-us/windows/win32/hidpi/high-dpi-desktop-application-development-on-windows) · [Figure 23](../archive/expanded-2026-12-29/figures/01-23.md)

Related · [BROWSER](BROWSER.md) · [SCROLL](SCROLL.md) · [PERF](PERF.md)
