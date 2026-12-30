# Local pointer attention

[Application commit](https://github.com/Drewlized/Godview/commit/3a19bbf600f60566dd8c9f7ff23fff484214fa82)

## Recovered research

[Page 62](../archive/expanded-2026-12-29/pages/062.md) proposes a contextual overview plus detailed attention. The [page 63 calculator](../archive/expanded-2026-12-29/pages/063.md) assumes a 20% detailed region and half-width, half-height processing elsewhere. The prediction is 0.20 + 0.80 × 0.25 = 0.40 of full pixels, excluding overlap. [OpenCV image pyramids](https://docs.opencv.org/4.x/d4/d1f/tutorial_pyramids.html) illustrate downsampling. [NVIDIA variable rate shading](https://developer.nvidia.com/vrworks/graphics/variablerateshading) applies to rendering. The existing Windows bitmap path can perform this composition without a GPU rendering dependency.

## New implementation and evidence

Desktop.PointerView uses the same retained speech-time image for both panels. For local pointer questions at least 1024 pixels on the long edge and 480 on the short edge, the overview uses half dimensions. The crop preserves captured resolution at 50% by 40% in landscape or 40% by 50% in portrait. The prompt explains the orientation. Marker coordinates derive directly from the original window and image dimensions. The crop clamps to image bounds and never supplies action coordinates. Small and remote inputs retain one panel.

Retaining the detailed region in the overview adds five percentage points. The six-pixel separator adds 5760 pixels on both test images. Expected ratio is 0.25 + 0.20 + 5760 / 2073600 = 0.45278. Decoded JPEG sizes were 960 × 978 from 1920 × 1080 and 978 × 960 from 1080 × 1920. Both measured 45.28%, a 54.72% reduction. The marker landed at the expected lower-right edge on negative-origin synthetic windows at 144 DPI. The capture-enabled Windows run passed 281 checks including the real private fixture and cancellation during marking. See Diagnostics/pointer-focus.log.

This is a two-scale image input. Learned feature extraction, recognition accuracy, visual token counts, end-to-end latency and VisualCards acceptance remain unmeasured.
