# Window placement

[GODVIEW at 6280a14](https://github.com/Drewlized/Godview/commit/6280a14803fbc282302b8caedfbe62f4ca7a0302) maps a window's position proportionally between the source and destination work areas. It preserves size when possible, fits oversized windows and clamps off-screen positions. A missing source area uses centered placement.

[Microsoft's Screen.WorkingArea](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.screen.workingarea?view=windowsdesktop-10.0) describes the usable desktop bounds. Auto-hidden taskbars can cause the property to return the full screen. The application checks the destination work area again before moving the window.

The Release build passed with zero warnings and 12 placement checks passed. Next, verify physical movement across mixed-DPI displays, maximized windows and applications with minimum sizes. These cases remain open in P0-12.
