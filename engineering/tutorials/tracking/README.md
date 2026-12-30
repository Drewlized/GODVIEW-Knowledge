# Visual tracking implementation guide

![Conceptual tracking flow](../../../visuals/topics/tracking.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/tracking.md)

## Integration steps

1. Inspect VisualCards.cs and identify how candidate regions are selected.
2. Prototype a time-limited association between detections using synthetic frames.
3. Compare identity switches, missed targets and reacquisition against fresh detection.

## Before integrating

Read the upstream reference in the goal guide and inspect the current application revision. Use the acceptance check there to define a focused comparison. Record results in the [execution ledger](../../RESEARCH-EXECUTION-LEDGER.md). These steps are proposed work and have not been verified as production changes.
