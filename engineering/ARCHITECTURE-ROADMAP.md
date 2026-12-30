# Architecture implementation roadmap

[System architecture](SYSTEM-ARCHITECTURE.md) · [Phase dashboard](../PHASES.md) · [Execution ledger](RESEARCH-EXECUTION-LEDGER.md)

This is a proposed order for integrating the architecture into the existing application. Each row describes a focused outcome and a way to check it. Use the individual ledger for completion and evidence. Inspect the current application revision before changing it.

## P0 · Fresh perception and responsive turns

| Step | Application route | Work | Evidence to record |
|---|---|---|---|
| 01 | [Capture tutorial](tutorials/capture/README.md) | Trace frame production and consumption. Associate frames with window identity, geometry and capture time. | Frame age and capture recovery across resize and display changes |
| 02 | [Tracking tutorial](tutorials/tracking/README.md) | Compare fresh detection with tracking between observations. Expire lost targets and reacquire after movement. | Correct matches, wrong matches, abstentions and reacquisition delay |
| 03 | [Speech tutorial](tutorials/speech/README.md) | Trace audio buffering, partial recognition and final recognition. Compare turn boundaries on identical recordings. | Command accuracy, word error and speech-end-to-final delay |
| 04 | [Voice tutorial](tutorials/voice/README.md) | Exercise interruption while playback and recognition overlap. Associate pending output with its turn. | Stop delay, false interruption rate and recovery after a new request |

## P1 · Combine evidence and decide

| Step | Application route | Work | Evidence to record |
|---|---|---|---|
| 05 | [Models tutorial](tutorials/models/README.md) | Compare text-only and visual inputs for the same requests. Record model, input size and placement. | Answer quality, first response and total latency |
| 06 | [Planning tutorial](tutorials/planning/README.md) | Compare single-step decisions with short plans. Replace a plan when new observations invalidate it. | Task success, repeated steps and correction delay |
| 07 | [Memory tutorial](tutorials/memory/README.md) | Retrieve relevant context with source and time. Compare against a bounded no-memory baseline. | Retrieval relevance, context size and task latency |
| 08 | [Interaction tutorial](tutorials/interaction/README.md) | Compare accessible control patterns with visual targeting on disposable windows. Read back the visible result. | Correct target and result, ambiguous cases and recovery |

## P2 · Integrate and optimize

| Step | Application route | Work | Evidence to record |
|---|---|---|---|
| 09 | [Interface tutorial](tutorials/ui/README.md) | Display listening, observing, acting and waiting states. Show a correction and stop path. | State accuracy and interface responsiveness under load |
| 10 | [GPU guide](GPU-COMPONENTS.md) · [Provider tutorial](tutorials/providers/README.md) | Compare supported device placement and model residency using the same task set. | Actual placement, memory, cold and warm latency |
| 11 | [Performance tutorial](tutorials/performance/README.md) | Compare bounded queues and adaptive observation rates with the baseline. | Missed changes, frame age, p50/p95 task and stop latency |
| 12 | [Evaluation tutorial](tutorials/evaluation/README.md) | Run end-to-end scenarios on the same hardware and revisions. Include device changes and user corrections. | Task completion, failures, resource use and limitations |

## Additional angles

| Area | Guide | Connection to the system |
|---|---|---|
| Optional camera gestures | [Hands](tutorials/hands/README.md) | Landmark input, calibration, loss and reacquisition |
| Windows integration | [Windows](tutorials/windows/README.md) | Device selection, display scaling and application lifecycle |
| Language interoperability | [Languages](tutorials/languages/README.md) | Typed boundaries between the Windows app and model workers |
| Agent instructions | [Prompts](tutorials/prompts/README.md) · [Skills](PROMPTS-AND-SKILLS.md) | Reusable task guidance and evaluation of prompt changes |
| Experience reference | [Skydive goal](goal-map/skydive.md) | Compare observable behaviors such as pointing, correction and stopping |

## Record a result

For each finding, link the relevant archive page and upstream source, name the application revision and changed symbols, and record the baseline, candidate, workload, hardware and limitations. Update the matching [ledger](RESEARCH-EXECUTION-LEDGER.md) entry and regenerate the [phase views](../PHASES.md). A proposed step remains open until evidence supports its disposition.
