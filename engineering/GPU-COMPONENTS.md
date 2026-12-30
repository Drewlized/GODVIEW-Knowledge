# GPU components and GODVIEW

![Conceptual GPU compute, memory and transfer map](../visuals/branding/gpu-map.svg)

This diagram groups functions for research. Physical layouts differ by GPU generation. Use the vendor documentation for the specific device.

| ID | Component | Application question | Source and check |
|---|---|---|---|
| G-001 | Compute units | Which inference stages use the device? | [CUDA best practices](https://docs.nvidia.com/cuda/cuda-c-best-practices-guide/) · Compare stage timings. |
| G-002 | Tensor acceleration | Does the model use supported precision and operators? | [TensorRT documentation](https://docs.nvidia.com/deeplearning/tensorrt/latest/) · Compare output quality and latency. |
| G-003 | Device memory | How much memory do weights, cache and temporary buffers need? | [DXGI memory query](https://learn.microsoft.com/en-us/windows/win32/api/dxgi1_4/nf-dxgi1_4-idxgiadapter3-queryvideomemoryinfo) · Record peak usage and budget. |
| G-004 | Memory bandwidth | Are transfers dominating the pipeline? | [CUDA best practices](https://docs.nvidia.com/cuda/cuda-c-best-practices-guide/) · Measure bytes and transfer time. |
| G-005 | Copy and compute overlap | Can independent stages overlap on this backend? | [CUDA best practices](https://docs.nvidia.com/cuda/cuda-c-best-practices-guide/) · Measure elapsed time and synchronization. |
| G-006 | Graphics capture surfaces | How many copies occur between capture and inference? | [Windows capture guide](https://learn.microsoft.com/en-us/windows/apps/develop/media-authoring-processing/screen-capture) · Count copies and frame age. |
| G-007 | Shared memory | How does an integrated GPU behave under memory pressure? | [Windows ML providers](https://learn.microsoft.com/en-us/windows/ai/new-windows-ml/supported-execution-providers) · Measure memory and task latency. |
| G-008 | Execution providers | Which CPU, GPU or NPU provider actually runs the model? | [Windows ML providers](https://learn.microsoft.com/en-us/windows/ai/new-windows-ml/supported-execution-providers) · Inspect placement and fallback. |
| G-009 | Model residency | When should a model remain loaded? | [llama.cpp multimodal guide](https://github.com/ggml-org/llama.cpp/blob/master/docs/multimodal.md) · Compare cold and warm task latency with memory. |
| G-010 | Concurrent workloads | Does inference delay the interface or speech? | [WPF threading](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model) · Measure responsiveness under matched load. |

## Apply the findings

Start with [Gpu.cs](https://github.com/Drewlized/Godview/blob/main/src/Gpu.cs), [AdapterBudget.cs](https://github.com/Drewlized/Godview/blob/main/src/AdapterBudget.cs) and [Brain.cs](https://github.com/Drewlized/Godview/blob/main/src/Brain.cs). Identify the relevant stage and compare a compatible backend or scheduling change on the same workload.

Record the application revision, device, runtime, task quality, latency and memory. The [execution ledger](RESEARCH-EXECUTION-LEDGER.md) tracks the individual findings. These are research goals, not measured gains.
