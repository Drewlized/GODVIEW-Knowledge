# Composed display coordinates

[GODVIEW at a6b9585](https://github.com/Drewlized/Godview/commit/a6b9585d26ce30c976b06d34aaabbf2460962de8) reports each display's rectangle in the composite image alongside its physical desktop bounds. Live views include the pointer's approximate composite location. Black margins fall outside the display rectangle.

The geometry handles negative origins, portrait orientation and scaled cells. Downsampling can map multiple physical pixels to one image pixel.

Nine geometry checks and a production-compositor pixel test passed. Verify mixed-DPI hardware and model localization before closing P1-03. See [visual guidance](VISION.md).
