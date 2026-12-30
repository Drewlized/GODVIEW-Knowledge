# Local multimodal models implementation guide

![Conceptual models flow](../../../visuals/topics/models.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/models.md)

## Integration steps

1. Inspect model selection and inference timing in Brain.cs.
2. Compare supported model and projector pairs using identical local fixtures.
3. Record cold and warm latency, memory use and answer quality.

## Before integrating

Read the upstream reference in the goal guide and inspect the current application revision. Use the acceptance check there to define a focused comparison. Record results in the [execution ledger](../../RESEARCH-EXECUTION-LEDGER.md). These steps are proposed work and have not been verified as production changes.
