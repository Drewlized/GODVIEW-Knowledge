# Hand gestures

![Conceptual hands flow](../../visuals/topics/hands.svg)

[Goal map](README.md) · [Archived topic](../../archive/expanded-2026-12-29/topics/hands.md)

## Goal

Recognize deliberate gestures with stable coordinates.

## Options to investigate

Compare landmark smoothing and calibration against the current implementation.

## Sources and code

- [MediaPipe hand landmarks](https://ai.google.dev/edge/mediapipe/solutions/vision/hand_landmarker) — upstream reference.
- [Gestures.cs](https://github.com/Drewlized/Godview/blob/main/src/Gestures.cs) — application starting point on main. Refresh the revision before implementation.
- [Research pages](../../archive/expanded-2026-12-29/topics/hands.md) — follow page links to original context and citations.

## Acceptance check

Check loss and reacquisition, mirrored views, jitter and latency using fixtures.

## Status

Proposed navigation and acceptance criteria. No new production verification is claimed here. Check the [individual ledger](../RESEARCH-EXECUTION-LEDGER.md) and record evidence against the actual application revision.
