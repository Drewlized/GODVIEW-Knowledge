# Speech recognition implementation guide

![Conceptual speech flow](../../../visuals/topics/speech.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/speech.md)

## Integration steps

1. Trace Streaming.Feed.Push and the final transcript callback in Streaming.cs.
2. Replay identical synthetic audio through the existing streaming and final paths.
3. Compare word errors, command accuracy and endpoint delay.

## Before integrating

Read the upstream reference in the goal guide and inspect the current application revision. Use the acceptance check there to define a focused comparison. Record results in the [execution ledger](../../RESEARCH-EXECUTION-LEDGER.md). These steps are proposed work and have not been verified as production changes.
