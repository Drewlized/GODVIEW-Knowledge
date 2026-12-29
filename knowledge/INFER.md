# INFER · Local llama.cpp model startup and allocation pressure

**Separate missing runtime, failed file verification, worker replacement and device capacity. The canonical source contains ScreenUrlWriter and the verifier pin path.**

Astra · Inference · EXPERIMENTALLY TESTED  
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#9](https://github.com/Drewlized/Godview/pull/9) · [#21](https://github.com/Drewlized/Godview/pull/21) · P0-16

## Diagnosis

Inspect the selected runtime directory, llama-server.exe, model shards and projector. Record model identity, quantization, context, device selection and actual launch arguments. Stop and await the previous worker before replacement. Keep the verified file handles alive through handoff. A cached size or warm HTTP response cannot replace integrity checks.

## Implementation and alternatives

Use the controlled #21 workload first. Compare identical image payloads and streaming responses against the historical baseline. Cancel a sibling read on failure, drain owned tasks and prevent an old startup from retiring a newer worker. Validate structured output before dispatch. Route deterministic commands without model calls only when intent and authority are unambiguous.

## Acceptance, limits and prior failures

Managed bytes/request fell from 4,311,728 to 1,515,340 on synthetic HTTP. Tail p99 rose slightly. Repeat with real weights, CPU-only and available GPU offload, concurrent audio and memory pressure. Report VRAM independently from server working set, time to first token, tokens/s, errors and Gen2 collections. No GPU speedup follows from the HTTP fixture.

## Evidence

[Brain.StartCore](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Brain.cs#L218) · [Brain.ScreenUrlWriter](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Brain.cs#L400) · [Brain.StopWorker](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Brain.cs#L228) · [Brain.GenerateCore](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Brain.cs#L382) · [ModelSafety.VerifyAndPin](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/ModelSafety.cs#L81)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Figure 24](../archive/expanded-2026-12-29/figures/01-24.md)

Related · [INSTALL](INSTALL.md) · [PERF](PERF.md) · [TURN](TURN.md)
