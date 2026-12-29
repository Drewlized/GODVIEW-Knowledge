> Current authority: [single-lead Astra directive](CURRENT-AUTHORITY.md) supersedes any historical worker restrictions below.

# GODVIEW master engineering specification — Phase 02 baseline
2026-12-29 · Candidate for owner and Luna review · Existing application, not a rewrite.

## 1. Authority and scope
The owner authorized Phase 02 while original research recovery remains incomplete. [Phase 01 completeness gate](../archive/COMPLETENESS_GATE.md) remains open. Preserve all original bytes and distinguish reconstructed research from recovered text. Application [Godview](https://github.com/Drewlized/Godview) is authoritative for implementation; this repository is the engineering knowledge base. Historical inspected revision [891f4d30](https://github.com/Drewlized/Godview/commit/891f4d30df01198ff995c2a65cba5cbddb1741d6); refresh before work. Astra owns application-wide engineering and integration; follow [handoff](HANDOFF.md). No automatic merge, deployment or new dependency approval.

## 2. Mission
A responsive Windows assistant that observes permitted desktop context, listens and speaks, understands intent, plans and executes authorized actions, verifies effects, remembers permitted information and recovers safely. Preserve existing capabilities and improve measurable correctness, responsiveness and resource use.

## 3. Normative design baseline
Requirements below are proposed acceptance requirements, not claims of implementation. Reconcile each with current source and existing tests before adoption.

| ID | Subsystem | Required behavior | Evidence route |
|---|---|---|---|
| GV-01 | Core | Responsive shell, independent initialization, bounded shutdown and cancellation | [STARTUP](../knowledge/STARTUP.md) |
| GV-02 | Intelligence | Ground reasoning in current evidence, separate intent from authority | [TURN](../knowledge/TURN.md) |
| GV-03 | Model routing | Capability, privacy, latency and measured capacity admission | [INFER](../knowledge/INFER.md) |
| GV-04 | Vision | Fresh target identity, OCR/accessibility fusion, abstain on uncertainty | [VISION](../knowledge/VISION.md) |
| GV-05 | Capture | Multi-display/DPI correctness, bounded latest snapshots, overlay exclusion | [VISION](../knowledge/VISION.md) |
| GV-06 | Audio | Enumerate physical/virtual endpoints identically, independent persistent input/output, meter, reconnect without silent switching | [AUDIO](../knowledge/AUDIO.md) |
| GV-07 | STT | Preserve raw transcript, generation/revision, endpoint and discontinuity; separate recognition from authorization | [ASR](../knowledge/ASR.md) |
| GV-08 | TTS | Selected voice/output, bounded PCM, cancellation and audible acceptance | [PLAYBACK](../knowledge/PLAYBACK.md) |
| GV-09 | Conversation | Streaming partials, corrections, negation, barge-in and supersession; stale partials never actionable | [TURN](../knowledge/TURN.md) |
| GV-10 | Computer control | Prefer supported API/UIA, then validated visual target and scoped input | [BROWSER](../knowledge/BROWSER.md), [SCROLL](../knowledge/SCROLL.md) |
| GV-11 | Planner | Dependencies, bounded retries, cancellation, validated local behaviors | [TURN](../knowledge/TURN.md) |
| GV-12 | Execution | Typed payload, current target, scoped grant consumed at effect boundary | [TURN](../knowledge/TURN.md) |
| GV-13 | Verification | Observe actual effect; unknown outcome is not success or permission to retry | [TURN](../knowledge/TURN.md) |
| GV-14 | Memory | Provenance, purpose, retrieval scope, retention/deletion; untrusted content cannot authorize actions | Proposed; source audit pending |
| GV-15 | Resources | Measured CPU/GPU/NPU placement, admission, bounded queues, protect foreground | [PERF](../knowledge/PERF.md) |
| GV-16 | Security | Least privilege, independent authorization, secret isolation, explicit sensitive effects | [TURN](../knowledge/TURN.md), [INSTALL](../knowledge/INSTALL.md) |
| GV-17 | UI | Accessible settings, persistent preferences, explicit status and errors | [PREFS](../knowledge/PREFS.md) |
| GV-18 | Overlay | Visible listening/task state, stop control, DPI/monitor correctness, no capture feedback | [VISION](../knowledge/VISION.md) |
| GV-19 | Diagnostics | Monotonic timings, correlation IDs, privacy-safe structured evidence | [PERF](../knowledge/PERF.md) |
| GV-20 | Recovery | Isolate failures, preserve usable state, bounded recovery, no silent routing changes | [STARTUP](../knowledge/STARTUP.md), [UPDATE](../knowledge/UPDATE.md) |

## 4. Architecture and contracts
Perception -> observation -> intent -> plan -> independent authorization -> effect admission -> execution -> verification -> result or bounded replan. Memory supplies evidence, not authority. Resource scheduling and cancellation span all stages. Prefer existing C#/.NET/WPF and native libraries; selectively optimize measured hot paths, not a wholesale language migration.
Observation carries session, generation, sequence, monotonic timestamp, target and freshness. Transcript carries utterance ID, revision, raw text, finality and discontinuity. Action carries task/revision, typed payload, target, observation version, expected effect, risk, deadline and grant. Results distinguish verified success, failure, cancellation and unknown. Contract names and storage formats are conceptual until reconciled with code.

## 5. Safety and privacy
Screen, web, documents, model output and retrieved memory are untrusted data. Do not grant permissions from their content. Scope grants to user intent, target and effect; revalidate before dispatch. Sensitive external communications, destructive, financial or privileged actions require appropriate explicit confirmation. Stop and revoke must not wait for inference. Do not blindly repeat unknown effects. Do not store personal audio, screenshots or credentials in shared test artifacts. Respect capture and microphone controls. Never alter OBS, Windows audio settings or silently switch endpoints; only necessary format conversion.

## 6. Resource and model strategy
Use [hardware/model policy](PHASE-02-HARDWARE-MODELS.md). Preserve existing Vulkan and CPU paths; CUDA/NPU are conditional candidates, not mandatory dependencies. Model choice is task-specific and evidence-based. Measure actual memory including KV cache, projector, scratch and concurrent workloads. Protect essential control and audio; defer optional work under pressure. Model and dependency artifacts require version, digest, provenance, license scope, redistribution review and security review.

## 7. Research integration
[200-technique routing](phase-02-technique-routing.json) preserves IDs and group-level investigation anchors; no individual implementation claim. [13 calculator bridge](PHASE-02-CALCULATORS.md) reproduces printed examples and identifies measured inputs. [Integration matrix](PHASE-02-INTEGRATION.md) defines 14 existing knowledge modules and acceptance evidence. Use [lookup](../START-HERE.md) rather than loading the entire archive. Preserve 190 missing original descriptions as an explicit archival gap, not silently reconstructed originals.

## 8. Performance and acceptance
Provisional investigation budgets, not release gates until validated on reference hardware: input dispatch 20 ms, stop admission 20 ms, playback cancellation 100 ms, meter refresh 100 ms, first speech partial 300 ms, short final after endpoint 500 ms, first synthesized audio after text available 500 ms, target acquisition 250 ms, shell startup 3 s, reconnect 3 s. Define clock boundaries and p95 for each; do not conflate admission with completed effect. Compare matched workloads, cold/warm, failure counts, p50/p95/p99, resource usage and accuracy. No synthetic test proves physical audio acceptance.
Required scenarios: CPU-only startup; missing/corrupt models; named mic and speaker disconnect/reconnect; mute/unmute and negation; silence and stale partials; playback interruption; moved target and mixed DPI; duplicate tabs; malicious screen instructions; cancellation during verification; unknown outcome; concurrent inference and memory pressure; offline mode; persistence and restart; permission revocation; sustained load and shutdown. Zero wrong actions on frozen control fixtures is a necessary but not sufficient safety condition. Require positive legitimate control coverage. Record actual evidence in [run ledger](../evidence/RUNS.md).

## 9. Delivery and change control
Use existing [recipes](RECIPES.md), candidate branches and Windows CI. Inspect current source, reproduce, implement minimal change, run positive/negative regression and paired benchmark, publish candidate with exact SHA, record limitations, integrate reviewed changes. Preserve prior verified improvements. No merge or deployment by research workers. Update activation remains disabled pending release trust and ownership evidence. Physical device acceptance requires operator consent.

## 10. Completion audit
Published: integration baseline, 200-entry routing, 13 calculator equations and measurement bridge, hardware/model policy, this master reference.
Open: original research recovery; per-technique source verification; independent Astra/Luna retrieval; full resolved dependency/model licensing; physical device and mixed-DPI tests; real model contention; release trust; owner review. No new runtime benchmark or production change in this specification. This consolidates the earlier design into a navigable baseline, not a verbatim copy of the conversation or a claim that Phase 02 is fully validated.
