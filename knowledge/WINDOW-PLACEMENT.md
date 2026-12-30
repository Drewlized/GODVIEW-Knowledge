# WINDOW-PLACEMENT · Relative placement across usable display areas

**Keep the relative position of a window between display work areas, fit oversized windows and recheck the destination before moving.**

Windows desktop · EXPERIMENTALLY TESTED
Checked 2026-12-30 · [6280a148](https://github.com/Drewlized/Godview/commit/6280a14803fbc282302b8caedfbe62f4ca7a0302) · P0-12

## Diagnosis

Compare the source and destination work areas with the window bounds. [Microsoft's Screen.WorkingArea](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.screen.workingarea?view=windowsdesktop-10.0) describes the usable bounds. An auto-hidden taskbar can cause the property to return the full screen.

## Implementation

Desktop.FitOnDisplay maps the position proportionally, keeps the size when possible and clamps off-screen positions. A missing source area uses centered placement. Desktop.Place checks the destination work area again before the move.

## Acceptance

The Release build passed with zero warnings and 12 placement checks passed. Physical movement across mixed-DPI displays, maximized windows and applications with minimum sizes remain open in P0-12.

## Evidence

[Desktop.FitOnDisplay](https://github.com/Drewlized/Godview/blob/6280a14803fbc282302b8caedfbe62f4ca7a0302/src/PanelLayout.cs#L14) · [Desktop.Place](https://github.com/Drewlized/Godview/blob/6280a14803fbc282302b8caedfbe62f4ca7a0302/src/WorkDisplay.cs#L28) · [Verification note](https://github.com/Drewlized/Godview/blob/main/docs/verification/window-placement.md)

Related · [DISPLAY-SHEET](DISPLAY-SHEET.md) · [HAND-CONTROL](HAND-CONTROL.md)
