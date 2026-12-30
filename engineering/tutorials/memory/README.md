# Context and memory implementation guide

![Conceptual memory flow](../../../visuals/topics/memory.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/memory.md)

## Integration steps

1. Trace Add, List and Delete in MemoryStore.cs.
2. Use synthetic records to compare retrieval choices and context sizes.
3. Check relevance, persistence and latency with the same records.

## Before integrating

Read the upstream reference in the goal guide and inspect the current application revision. Use the acceptance check there to define a focused comparison. Record results in the [execution ledger](../../RESEARCH-EXECUTION-LEDGER.md). These steps are proposed work and have not been verified as production changes.
