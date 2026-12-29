# R-209–216 — continuous perception and compatibility engineering
New research, 2026-12-29. Sources consulted; proposals not measured in GODVIEW.

| ID | Source | Supported fact and implementation route |
|---|---|---|
| R-209 | [Windows capture tutorial](https://learn.microsoft.com/en-us/windows/apps/develop/media-authoring-processing/screen-capture) | FrameArrived, surface, size and QPC timestamp available. Keep callback lightweight; transfer owned frame to bounded latest-frame worker, recreate pool on resize. |
| R-210 | [Capture API](https://learn.microsoft.com/en-us/uwp/api/windows.graphics.capture?view=winrt-28000) | Capture session, consent and dirty-region mode exist. Feature-detect actual OS/API support; fall back to DXGI or full capture without bypassing consent. |
| R-211 | [AMD GPUOpen implementation tutorial](https://gpuopen.com/learn/onnx-directlml-execution-provider-guide-part2/) | D3D11 textures can interoperate with D3D12 using compatible shared resources and fences. Prototype same-adapter texture sharing, then GPU preprocessing into model tensor; compare staging-copy fallback. |
| R-212 | [DirectX resource sharing specification](https://github.com/microsoft/DirectX-Specs/blob/master/d3d/ResourceHeaps.md) | Sharing depends on resource description and heap compatibility. Validate formats, adapter identity, handle lifetime and driver support; do not assume arbitrary zero-copy. |
| R-213 | [DirectML synchronization](https://learn.microsoft.com/en-us/windows/win32/direct3d12/dml-resource-lifetime) | Application owns queue submission and synchronization. Fence completion before reuse/disposal; avoid blocking UI or capture thread. |
| R-214 | [ONNX DirectML provider](https://onnxruntime.ai/docs/execution-providers/DirectML-ExecutionProvider.html) | Provider has operator/opset limitations and is in sustained engineering. Inspect exact installed version, partition unsupported operators only where supported, compare CPU fallback and WinML. |
| R-215 | [Windows AI FAQ](https://learn.microsoft.com/windows/ai/faq) | Windows ML can acquire hardware-specific providers. Evaluate separately from pinned managed ONNX package; verify actual placement, offline installation and dependency integrity. |
| R-216 | [DirectML workflow](https://learn.microsoft.com/en-us/windows/ai/directml) | D3D12 command queues and resource bindings support explicit inference scheduling. Consider native bridge only if profiling justifies complexity; preserve current working inference backend. |

## Phase 02 architecture: desktop world state
Maintain versioned display topology, windows, accessibility elements, OCR spans, visual regions, tracked objects and unknown regions. Each observation has source, timestamp, coordinate space, confidence, generation and validity. Use full initial scan, change detection, ROI processing, periodic full refresh, targeted semantic inference and explicit invalidation. Distinguish visible from occluded, protected, inaccessible or unknown. No promise of omniscient recognition. Do not retain screenshots by default or bypass capture restrictions. Prediction may prepare read-only work, never authorize a click.

## Compatibility ladder
1. Identify exact incompatibility: ABI, format, tensor shape/opset, device, synchronization, OS, licensing or semantics.
2. Try documented configuration or provider selection.
3. Use a typed adapter, conversion, native bridge or isolated process with versioned protocol.
4. Where GPU sharing is supported, synchronize ownership; otherwise use measured staging copy. Never assume texture equals tensor.
5. Consider model re-export or equivalent operator substitution only with numerical and task-level equivalence checks.
6. If still unsupported, use alternate runtime or hybrid pipeline. Record hard limits; do not bypass security, licensing or driver requirements.

## Phase 03 vertical slice
Inspect existing capture and Brain paths. Implement versioned latest-frame observations and lightweight callback first. Add region invalidation and semantic fusion. Prototype D3D11/D3D12 bridge only after copy profiling. Keep fallback and disposal paths. Verify actual target acquisition, not only image throughput.

## Phase 04 concurrent qualification
Measure capture-to-observation age, queue wait, GPU transfer, OCR/model inference, target revalidation, dispatch and effect confirmation separately. Compare p50/p95/p99 and dropped frames under simultaneous voice, desktop activity and inference. Use QPC-compatible timestamps. At 60 Hz frame interval is 16.67 ms, not a requirement that semantic inference finish every frame. Raw 4K BGRA frame is 33.18 MB; 60 fps is 1.99 GB/s before copies. Bound frame residency and avoid stale backlog. Evaluate recognition coverage per category, unknown rate, false targets and recovery. Do not trade accuracy or authorization for latency. No new runtime measurements or dependencies in this research batch.
