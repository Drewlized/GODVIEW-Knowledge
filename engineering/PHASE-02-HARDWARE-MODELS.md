> Current authority: [single-lead Astra directive](CURRENT-AUTHORITY.md) supersedes any historical worker restrictions below.

# Phase 02 — hardware and model selection
Status: proposed engineering policy, source-inspected historical baseline, no new runtime measurements.
Reference application revision: [891f4d30](https://github.com/Drewlized/Godview/commit/891f4d30df01198ff995c2a65cba5cbddb1741d6). Refresh before implementation.

## Existing stack
[DrewOrbit.csproj](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) pins .NET 10 Windows x64, WPF, Vortice.Direct3D11 3.8.3, Microsoft.ML.OnnxRuntime.Managed 1.28.0, NAudio.WinMM 2.2.1, System.Speech 10.0.0, Whisper.net and Runtime 1.9.6, sherpa.onnx 1.13.8, SharpCompress 0.50.12. Managed ONNX reference alone does not establish accelerator availability. [Brain.cs](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Brain.cs) contains Vulkan device discovery, CPU option, gaming condition, Qwen placement and model selection (2B/4B/8B/27B and Qwen4). Preserve verified model identities rather than assume labels imply architecture or license.

## Placement and workload policy
| Workload | First candidate | Alternative | Admission evidence |
|---|---|---|---|
| UI, authorization, cancellation | CPU | none | UI queue and cancellation tails |
| Capture and image preprocessing | existing D3D11 path | CPU fallback | copy count, freshness, mixed DPI |
| Local LLM/VLM | existing llama.cpp Vulkan | CPU; CUDA candidate only after compatibility review | actual device placement, TTFT, task accuracy, VRAM |
| ASR | existing pinned CPU/native providers | supported accelerator or streaming alternative | paired corpus, recall, wrong actions, endpoint latency |
| TTS | installed selected voice | compatible alternate only with user selection | first audio, cancellation, named output |
| NPU | optional supported fixed-shape workload | CPU/GPU | operator placement, compilation, transfers, driver compatibility |
| Background indexing | bounded CPU | defer | foreground latency and memory |

Do not change Windows power settings, OBS or other apps. Do not silently switch audio endpoints or remote providers. Prioritize stop, authorization and capture continuity above optional inference. On pressure defer optional work, lower visual refresh within freshness constraints, trim unused caches and only then consider a smaller verified model. Recheck target and permissions after degradation.

## Resource model
Weight lower bound bytes = parameter count * bits / 8; not resident memory. 7B at 4/8/16 bits gives 3.5/7/14 decimal GB before overhead. MoE active parameters do not determine resident weight size. Admission requires measured weights + KV cache + scratch + projector + runtime + concurrent allocations + reserve <= current budget. Use actual DXGI budget and usage, not installed VRAM. CPU fallback also requires RAM and latency admission. Never assume NPU availability or ideal overlap. See [calculator bridge](PHASE-02-CALCULATORS.md).

## Benchmark matrix
Compare CPU-only and existing Vulkan on identical model, quantization, context, prompt, image and seed where supported. Add CUDA/NPU only when runtime and model support are established. Run cold start, warm text, image, concurrent audio, mixed desktop load, cancellation, restart and sustained workloads. Alternate baseline/candidate order; record hardware, driver, runtime digest, model digest, power policy (observed only), sample counts, failures, p50/p95/p99, tokens/s, TTFT, working set, private bytes, VRAM, GC, task correctness and false actions. Report unsupported arms rather than omit them. No universal model winner.

## Historical evidence
[INFER](../knowledge/INFER.md) reports managed allocation/request 4,311,728 -> 1,515,340 bytes on synthetic HTTP, a 64.86% reduction, with slightly worse p99. Not a native GPU benchmark. [ASR](../knowledge/ASR.md) reports failed historical Parakeet job despite speech job passing; cause unresolved. Keep raw and guarded metrics separate. [PERF](../knowledge/PERF.md) requires matched workload and tail latency. [INSTALL](../knowledge/INSTALL.md) requires verified downloads and runtime pins.

## Dependency and model release gate
For each exact artifact record upstream URL, version, SHA256, license text and scope (code/weights/data), redistribution conditions, notices, transitive dependencies, native runtime provenance, vulnerability review and supported hardware. Existing package references are an inventory seed, not a license audit. Generate resolved dependency inventory from the actual Windows build; reconcile native and model files separately. No new runtime, model distribution or updater activation until review. No personal audio or account data in fixtures.

## Next acceptance
Astra owns implementation and integration. Physical device and speaker acceptance requires operator consent. Run [recipes](RECIPES.md) on exact candidate revisions; record evidence in [ledger](../evidence/RUNS.md). No production changes authorized by this document.
