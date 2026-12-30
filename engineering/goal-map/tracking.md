# Visual tracking

![Conceptual tracking flow](../../visuals/topics/tracking.svg)

[Goal map](README.md) · [Archived topic](../../archive/expanded-2026-12-29/topics/tracking.md)

## Goal

Maintain a target identity across fresh observations.

## Options to investigate

Compare periodic detection with lightweight tracking. Treat predictions as uncertain after occlusion.

## Sources and code

- [MediaPipe](https://github.com/google-ai-edge/mediapipe) — upstream reference.
- [VisualCards.cs](https://github.com/Drewlized/Godview/blob/main/src/VisualCards.cs) — application starting point on main. Refresh the revision before implementation.
- [Research pages](../../archive/expanded-2026-12-29/topics/tracking.md) — follow page links to original context and citations.

## Acceptance check

Measure correct matches, wrong matches and abstentions on moving synthetic targets.

## Status

Proposed navigation and acceptance criteria. No new production verification is claimed here. Check the [individual ledger](../RESEARCH-EXECUTION-LEDGER.md) and record evidence against the actual application revision.
