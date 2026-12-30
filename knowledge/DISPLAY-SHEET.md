# DISPLAY-SHEET · Composite image and desktop coordinate mapping

**Report each display rectangle in the composite image together with its physical desktop bounds. Pixels in the black margins belong to no display.**

Visual understanding · EXPERIMENTALLY TESTED
Checked 2026-12-30 · [a6b9585d](https://github.com/Drewlized/Godview/commit/a6b9585d26ce30c976b06d34aaabbf2460962de8) · P1-03

## Diagnosis

Compare a reported location with the image rectangle and desktop bounds of the same display. Check negative origins, portrait orientation and scaled cells. Downsampling can map several physical pixels to one image pixel.

## Implementation

DisplaySheet.Tile computes each rectangle and Desktop.Compose writes it into the caption for the image. Live views include the approximate composite location of the pointer.

## Acceptance

Nine geometry checks and a production compositor pixel test passed on synthetic displays. Verify mixed-DPI hardware and model localization before closing P1-03.

## Evidence

[DisplaySheet.Tile](https://github.com/Drewlized/Godview/blob/a6b9585d26ce30c976b06d34aaabbf2460962de8/src/DisplaySheet.cs#L35) · [DisplaySheet.Fit](https://github.com/Drewlized/Godview/blob/a6b9585d26ce30c976b06d34aaabbf2460962de8/src/DisplaySheet.cs#L29) · [Desktop.Compose](https://github.com/Drewlized/Godview/blob/a6b9585d26ce30c976b06d34aaabbf2460962de8/src/FullDisplays.cs#L33) · [Verification note](https://github.com/Drewlized/Godview/blob/main/docs/verification/display-sheet-coordinates.md)

Related · [VISION](VISION.md) · [WINDOW-PLACEMENT](WINDOW-PLACEMENT.md)
