# Research application playbook — Phase 01 / 02
Current authority: [single lead Astra](CURRENT-AUTHORITY.md). Research is not an implementation mandate. Select compatible techniques and implement complete user-facing slices.

## Capability-driven retrieval
| Goal | Research route | First practical implementation | Evidence required |
|---|---|---|---|
| Skydive-like responsiveness | techniques 8,18,35,36,40,83,85,87,150,154,156 | independent capture, inference and playback loops; bounded queues; interruptible streaming | time to first useful output and verified effect |
| Desktop awareness | 31–50,121–130 | fuse UIA, OCR and changed-region visual observations; track identity and age | moving windows, occlusion, mixed DPI, false target rate |
| Predictive interaction | 53,60–70,128 | predict likely next observation or prefetch read-only context; never pre-authorize an effect | prediction hit rate, wasted work, stale target rejection |
| Reliable action | 51–60,141–160 | typed actions, fresh target validation, scoped authorization, verified result | actual effect, cancellation, duplicate prevention |
| Natural voice | 81–90,125 | independent capture/playback, revision-fenced partials, endpointing and barge-in | paired audio, real device acceptance, latency and recall |
| Local intelligence | 1–30,111–120,150 | reuse compatible resident models; budget admission; task-specific routing | quality, TTFT, VRAM/RAM and contention |
| Memory | 71–80 | provenance-aware retrieval of permitted facts and verified procedures | retrieval relevance, deletion, stale facts and privacy |
| Windows performance | 91–110,151–170 | profile copies, allocations, queue age and dispatcher contention before optimizing | matched workload and tail latency |
| Recovery | 171–190,200 | abstention, circuit breakers, bounded restart and reproducible failure cases | recovery without duplicate effects or leaked workers |

See [all 200 opportunities](IMPLEMENTATION-OPPORTUNITIES.md), [master specification](MASTER-SPECIFICATION.md), [calculators](PHASE-02-CALCULATORS.md) and [hardware policy](PHASE-02-HARDWARE-MODELS.md).

## Rules for applying knowledge
1. Every implementation task must identify relevant technique IDs, archive references or an existing knowledge entry, current source and expected user benefit. If none applies, explain why rather than forcing a technique.
2. Inspect the real application first. Classify each candidate as present, partial, missing, incompatible, or deferred. Do not equate a flag with verified execution.
3. Choose a coherent combination, implement a production vertical slice, and preserve working behavior. Test the changed path and its failure modes; avoid test-only work unless the missing evidence is the actual blocker.
4. Compare actual baseline/candidate evidence. Record source SHA, fixture, environment, measurements, failures and remaining limits. Use calculators as estimates, not measurements.
5. Integrate reviewed changes under current single-lead authority. Record reusable results in the knowledge ledger. Continue with the next highest-value improvement.
6. No speculative or predicted action may bypass authorization. No unnecessary microphone filtering, external audio changes, unauthorized data collection, new dependency adoption without provenance review, or blind overwrite.

## Skydive evidence boundary
Treat observed behavior of a reference assistant as a capability target, not proof of its internal architecture. Streaming speech, parallel perception, temporal reuse, speculative read-only preparation, adaptive routing and incremental synthesis are candidate hypotheses for GODVIEW. Do not claim OpenAI uses any particular model, kernel, tracker or scheduling method without a primary source. Compare observable behavior under matched conditions rather than trying to reproduce unknown internals.

## Phase 01 research expansion and recovery
Original archive remains immutable. 190 original descriptions and native conversation metadata remain unresolved. Add new research in separately labeled entries with date, primary source URL, exact supported claim, limitations, compatibility, license/provenance and application route. Mark hypotheses and contradictory evidence explicitly. Prioritize Windows capture and UIA, temporal tracking and prediction, real-time voice, hardware scheduling, safe action verification, memory retrieval and dependency licensing. Do not label new explanations as recovered originals.

## Phase 02 completion gate
Design baseline published; individual source audit, resolved dependency licenses, independent retrieval and hardware validation remain open. Keep the application moving on authorized improvements while closing these gaps. No claim of full research completeness or release readiness.
