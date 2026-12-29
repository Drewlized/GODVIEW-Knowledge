# TURN · Cancellation, conflicting speech and duplicate actions

**Keep a durable operation ID and plan revision through verification. Do not replay uncertain side effects. TaskOrchestration.cs here is the #22 candidate only.**

Astra · Orchestration · PROPOSED  
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#10](https://github.com/Drewlized/Godview/pull/10) · [#22](https://github.com/Drewlized/Godview/pull/22) · P1-05

## Diagnosis

PR #22 recovers the #10 managed boundary. Equal speech revisions with conflicting text must fence both versions until a newer revision resolves intent. A prior verification can become stale during cancellation or a nonconsecutive grant change. A managed atomic comparison does not make native dispatch atomic.

## Implementation and alternatives

Block the verifier in a fixture. Mutate the grant or cancel while blocked, release it, and check that obsolete authorization cannot be consumed. Replay a receipt twice after restart. Include a fresh valid grant as a positive control. Persist progress and completed dependencies separately from conversational memory. After an unknown result reconcile against observed state before another attempt.

## Acceptance, limits and prior failures

Require at most one admitted effect per operation, zero stale admissions and no resurrection of a revoked plan. Record journal latency, cancellation lag and unfinished tasks. Do not claim production wiring or crash consistency from a managed fixture. Check #22 CI and repeat on the exact integration candidate before adoption.

## Evidence

[Live.Understand](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Live.cs#L85) · [Live.SpeechTurn](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Live.cs#L85) · [TaskOrchestration.TryConsumeDispatchAdmission](https://github.com/Drewlized/Godview/blob/54e9a5df6eaec48d158de61d0ef04ec5b002e56e/src/TaskOrchestration.cs#L476) · [TaskOrchestration.InvalidateDispatchAdmission](https://github.com/Drewlized/Godview/blob/54e9a5df6eaec48d158de61d0ef04ec5b002e56e/src/TaskOrchestration.cs#L494)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Atomic comparison · .NET](https://learn.microsoft.com/dotnet/api/system.threading.interlocked.compareexchange) · [Figure 06](../archive/expanded-2026-12-29/figures/01-06.md)

Related · [BROWSER](BROWSER.md) · [ASR](ASR.md) · [SCROLL](SCROLL.md)
