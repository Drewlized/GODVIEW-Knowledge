# Programming languages and interoperability implementation guide

![Conceptual languages flow](../../../visuals/topics/languages.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/languages.md)

## Integration steps

1. Inspect DrewOrbit.csproj and locate a measured hot path.
2. Estimate interop cost before prototyping a native adapter in isolation.
3. Compare behavior and timing with the managed implementation.

## Before integrating

Read the upstream reference in the goal guide and inspect the current application revision. Use the acceptance check there to define a focused comparison. Record results in the [execution ledger](../../RESEARCH-EXECUTION-LEDGER.md). These steps are proposed work and have not been verified as production changes.
