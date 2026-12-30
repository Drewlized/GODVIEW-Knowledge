# Windows desktop architecture implementation guide

![Conceptual windows flow](../../../visuals/topics/windows.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/windows.md)

## Integration steps

1. Inspect the WPF project settings and Popup.xaml.
2. Identify one Windows feature with a concrete need for an additional framework.
3. Compare the smallest integration with the existing layout on multiple DPI settings.

## Before integrating

Read the upstream reference in the goal guide and inspect the current application revision. Use the acceptance check there to define a focused comparison. Record results in the [execution ledger](../../RESEARCH-EXECUTION-LEDGER.md). These steps are proposed work and have not been verified as production changes.
