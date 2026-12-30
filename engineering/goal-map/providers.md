# CPU, GPU and NPU providers

![Conceptual providers flow](../../visuals/topics/providers.svg)

[Goal map](README.md) · [Archived topic](../../archive/expanded-2026-12-29/topics/cpu-npu.md)

## Goal

Choose a supported execution path for each available device.

## Options to investigate

Check installed provider and operator support. Retain the working CPU path and compare alternatives on actual hardware.

## Sources and code

- [ONNX Runtime execution providers](https://onnxruntime.ai/docs/execution-providers/) — upstream reference.
- [AdapterBudget.cs](https://github.com/Drewlized/Godview/blob/main/src/AdapterBudget.cs) — application starting point on main. Refresh the revision before implementation.
- [Research pages](../../archive/expanded-2026-12-29/topics/cpu-npu.md) — follow page links to original context and citations.

## Acceptance check

Measure fallback, placement, memory and end-to-end task quality.

## Status

Proposed navigation and acceptance criteria. No new production verification is claimed here. Check the [individual ledger](../RESEARCH-EXECUTION-LEDGER.md) and record evidence against the actual application revision.
