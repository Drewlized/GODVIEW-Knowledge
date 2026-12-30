# Performance and scheduling implementation guide

![Conceptual performance flow](../../../visuals/topics/performance.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/performance.md)

## Integration steps

1. Read the timing summaries in Brain.cs and the scheduling path in LivePlanner.cs.
2. Profile one slow user journey and identify the dominant stage.
3. Compare matched baseline and candidate runs with latency distributions.

## Before integrating

Read the upstream reference in the goal guide and inspect the current application revision. Use the acceptance check there to define a focused comparison. Record results in the [execution ledger](../../RESEARCH-EXECUTION-LEDGER.md). These steps are proposed work and have not been verified as production changes.
