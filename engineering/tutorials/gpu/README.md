# NVIDIA GPU acceleration implementation guide

![Conceptual gpu flow](../../../visuals/topics/gpu.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/gpu.md)

## Integration steps

1. Inspect device discovery in Gpu.cs and placement decisions in Brain.cs.
2. Compare supported backends on the same model and workload where hardware permits.
3. Measure transfers, peak memory, latency and output quality.

## Before integrating

Read the upstream reference in the goal guide and inspect the current application revision. Use the acceptance check there to define a focused comparison. Record results in the [execution ledger](../../RESEARCH-EXECUTION-LEDGER.md). These steps are proposed work and have not been verified as production changes.
