# Experiments and measurement implementation guide

![Conceptual evaluation flow](../../../visuals/topics/evaluation.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/evaluation.md)

## Integration steps

1. Read the calculator bridge and identify its assumptions.
2. Collect matched baseline and candidate measurements on synthetic tasks.
3. Record revision, hardware, sample count, failures and latency distributions.

## Before integrating

Read the upstream reference in the goal guide and inspect the current application revision. Use the acceptance check there to define a focused comparison. Record results in the [execution ledger](../../RESEARCH-EXECUTION-LEDGER.md). These steps are proposed work and have not been verified as production changes.
