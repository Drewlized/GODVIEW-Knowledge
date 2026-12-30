# HAND-CONTROL · Display identity and layout changes

**Bind hand control to a Windows display device name and pause when the layout changes. Restart only after the user reviews the selection.**

Hand tracking · EXPERIMENTALLY TESTED
Checked 2026-12-30 · [f85daa5f](https://github.com/Drewlized/Godview/commit/f85daa5f53f157cd668d484df6a47678fceb4db1) · P1-04

## Diagnosis

Compare the saved device name with the current display list. Windows may reassign logical display names after hardware changes, so confirm the intended display. Old index preferences are migrated against the current layout.

## Implementation

GestureDisplayLayout.Order accounts for negative origins and vertically stacked monitors. GestureDisplayLayout.Same detects a changed layout and Gestures pauses control.

## Acceptance

The Release build and seven isolated layout checks passed. Test actual camera tracking, display unplug and reconnect, and restart on physical hardware before closing P1-04.

## Evidence

[GestureDisplayLayout.Find](https://github.com/Drewlized/Godview/blob/f85daa5f53f157cd668d484df6a47678fceb4db1/src/GestureDisplayLayout.cs#L15) · [GestureDisplayLayout.Same](https://github.com/Drewlized/Godview/blob/f85daa5f53f157cd668d484df6a47678fceb4db1/src/GestureDisplayLayout.cs#L17) · [Gestures.ReadDisplays](https://github.com/Drewlized/Godview/blob/f85daa5f53f157cd668d484df6a47678fceb4db1/src/Gestures.cs#L132) · [Verification note](https://github.com/Drewlized/Godview/blob/main/docs/verification/gesture-display-identity.md)

Related · [DISPLAY-SHEET](DISPLAY-SHEET.md) · [WINDOW-PLACEMENT](WINDOW-PLACEMENT.md)
