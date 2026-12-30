# CPU, GPU and NPU providers implementation guide

![Conceptual providers flow](../../../visuals/topics/providers.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/providers.md)

## Integration steps

1. Inspect AdapterBudget.cs and the installed inference runtime.
2. Check provider support for the model operators before trying an alternative.
3. Record actual device placement and CPU fallback behavior.

## Before integrating

Read the upstream reference in the goal guide and inspect the current application revision. Use the acceptance check there to define a focused comparison. Record results in the [execution ledger](../../RESEARCH-EXECUTION-LEDGER.md). These steps are proposed work and have not been verified as production changes.
