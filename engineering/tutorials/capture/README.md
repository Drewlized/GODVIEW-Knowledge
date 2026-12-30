# Desktop capture implementation guide

![Example of mapping a captured point to a desktop display](../../../visuals/topics/coordinates.svg)

![Conceptual capture flow](../../../visuals/topics/capture.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/capture.md)

## Integration steps

1. Trace capture in Live.cs and identify the frame producer and consumer.
2. Compare Windows Graphics Capture with the current path using a disposable display.
3. Record frame timestamps, dimensions, copy count and resize recovery.

## Before integrating

Read the upstream reference in the goal guide and inspect the current application revision. Use the acceptance check there to define a focused comparison. Record results in the [execution ledger](../../RESEARCH-EXECUTION-LEDGER.md). These steps are proposed work and have not been verified as production changes.

[Coordinate spaces and worked example](COORDINATES.md)
