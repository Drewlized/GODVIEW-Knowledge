# NVIDIA GPU acceleration

![Conceptual gpu flow](../../visuals/topics/gpu.svg)

[Goal map](README.md) · [Archived topic](../../archive/expanded-2026-12-29/topics/gpu.md)

## Goal

Use available GPU capacity efficiently on supported hardware.

## Options to investigate

Compare existing Vulkan execution with CUDA or TensorRT only where supported. Inspect transfer costs and model compatibility.

## Sources and code

- [NVIDIA CUDA best practices](https://docs.nvidia.com/cuda/cuda-c-best-practices-guide/) — upstream reference.
- [Gpu.cs](https://github.com/Drewlized/Godview/blob/main/src/Gpu.cs) — application starting point on main. Refresh the revision before implementation.
- [Research pages](../../archive/expanded-2026-12-29/topics/gpu.md) — follow page links to original context and citations.

## Acceptance check

Record actual placement, peak VRAM, latency and correctness under matched workloads.

## Status

Proposed navigation and acceptance criteria. No new production verification is claimed here. Check the [individual ledger](../RESEARCH-EXECUTION-LEDGER.md) and record evidence against the actual application revision.
