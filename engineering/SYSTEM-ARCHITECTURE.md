# GODVIEW system architecture

![GODVIEW target architecture from observation through reasoning, action and feedback](../visuals/architecture/system-map.svg)

The map describes a proposed architecture for the existing Windows application. The source links below identify places to inspect at application revision `192f716`. They do not certify that every proposed capability is implemented. The [phase dashboard](../PHASES.md) and [execution ledger](RESEARCH-EXECUTION-LEDGER.md) track verification.

Follow the [implementation roadmap](ARCHITECTURE-ROADMAP.md) for the order of work, source routes and acceptance evidence.

See [Live interaction design](LIVE-INTERACTION-DESIGN.md) for predictive preparation, temporal context and testable hypotheses about responsive interaction.

## Read the map

| Area | Meaning | Details |
|---|---|---|
| Eyes | Screen and window observations | [Screen and visual understanding](#eyes-screen-and-visual-understanding) |
| Ears | Microphone input and speech recognition | [Speech input](#ears-and-speech-input) |
| Camera gestures | Optional observation of a person's hands | [Gesture input](#optional-camera-gestures) |
| Brain | Models, retrieval, interpretation and decisions | [Reasoning and search](#brain-reasoning-and-search) |
| Virtual hands | Software interaction with desktop controls | [Desktop actions](#virtual-hands-and-desktop-actions) |
| Voice and display | Spoken responses, pointing and visible progress | [Voice and feedback](#voice-and-visible-feedback) |
| Foundation | State, devices, runtime and measurements | [Shared services](#shared-services) |

“Hands” means the application's ability to act on a desktop. Camera-based hand recognition is a separate, optional input. A task can use virtual hands without a camera.

## First priorities

| Order | Deliverable | Why it comes first | Acceptance |
|---|---|---|---|
| P0 | Fresh screen and window observations, microphone streaming and stop handling | Later decisions depend on timely, correctly attributed input | Measure frame age, transcript accuracy, turn delay and cancellation on repeatable fixtures |
| P1 | Combine speech and screen context, select a next step and show it | Makes “show me where” work across modalities | Measure correct target selection, abstentions and time to first useful feedback |
| P2 | Perform bounded desktop steps and observe the result | A visible effect establishes task progress | Measure task success, wrong-target actions, repeats and recovery after a changed window |
| P3 | Improve model choice, memory, scheduling and adaptive perception | Optimize only after measuring the whole path | Compare matched workloads for success, p50/p95 latency, memory and stop delay |

These priorities are an engineering proposal. Consult the linked ledger before marking any work complete. The [research archive](../archive/expanded-2026-12-29/README.md) contains the matching PDF edition and its page and figure references.

## Eyes, screen and visual understanding

**Input and output.** Capture a selected display or window, attach a monotonic timestamp, bounds, scale and source identity, and produce a fresh observation. Combine pixels with accessible control text and geometry when available. Record uncertainty when the visual and control views disagree.

**Implementation route.** Trace [Live.cs][live], [ScreenText.cs][screen] and [VisualCards.cs][cards]. Compare the existing path with [Windows Graphics Capture](https://learn.microsoft.com/en-us/windows/apps/develop/media-authoring-processing/screen-capture). Use the [capture guide](tutorials/capture/README.md) and [tracking guide](tutorials/tracking/README.md). For a fast loop, keep a bounded latest-frame buffer, discard stale results and reacquire targets after window movement or resizing. Screen coordinates must be mapped using the current display geometry.

**Verify.** Compare frame age, capture copies, target accuracy and abstentions across moving windows, mixed display scales and a suspended capture. Measure whether lower sampling rates save resources without missing changes.

**Research.** [Capture pages](../archive/expanded-2026-12-29/topics/capture.md) · [Tracking pages](../archive/expanded-2026-12-29/topics/tracking.md) · [Visual goal](goal-map/tracking.md)

## Ears and speech input

**Input and output.** Read the selected microphone, buffer short audio segments and emit tentative transcripts followed by a final turn. Keep device identity, timestamps and recognition confidence with the turn. Distinguish user speech from the application's own playback.

**Implementation route.** Inspect [Streaming.cs][stream], [Voice.cs][voice] and [Live.cs][live]. Compare streaming and final recognition on the same audio. Use [WASAPI](https://learn.microsoft.com/en-us/windows/win32/coreaudio/wasapi) for the Windows audio concepts and the [speech tutorial](tutorials/speech/README.md) for the application route. Compare endpoint detection and push-to-talk for different noise conditions. [OpenAI's VAD guide](https://developers.openai.com/api/docs/guides/realtime-vad) illustrates turn events for its API, which is an optional service integration.

**Verify.** Measure word error, intended command accuracy, false starts and time from speech end to final text. Exercise device changes, silence, overlapping speech and interruption. Treat a partial transcript as tentative until an appropriate turn decision is made.

**Research.** [Audio pages](../archive/expanded-2026-12-29/topics/audio.md) · [Speech goal](goal-map/speech.md)

## Optional camera gestures

**Input and output.** A camera may produce hand landmarks, handedness and timestamps. Convert them into an optional gesture intent using a calibrated coordinate system and a loss/reacquisition state.

**Implementation route.** Inspect [Gestures.cs][gestures] and the [hand tutorial](tutorials/hands/README.md). [MediaPipe Hand Landmarker](https://developers.google.com/edge/mediapipe/solutions/vision/hand_landmarker) documents live-stream and video modes. Compare landmarks and geometric filtering with the [Gesture Recognizer](https://developers.google.com/edge/mediapipe/solutions/vision/gesture_recognizer) where classification is useful. Check mirroring and clock conventions before adapting a worker to the existing frame contract.

**Verify.** Measure jitter, frame age, false gestures and recovery with different lighting and camera positions. A missing hand should release the gesture state. Camera input remains optional.

**Research.** [Hand pages](../archive/expanded-2026-12-29/topics/hands.md) · [Hand goal](goal-map/hands.md)

## Brain, reasoning and search

**Input and output.** Combine the user's current intent, recent observations, relevant retrieved material and task state. Produce a bounded next-step proposal with the evidence and target it depends on. Ask for clarification when the target remains ambiguous.

**Implementation route.** Inspect [Brain.cs][brain], [LivePlanner.cs][planner], [Operator.cs][operator] and [WebQuery.cs][search]. Compare local and optional remote model paths using the [models tutorial](tutorials/models/README.md) and [llama.cpp multimodal guide](https://github.com/ggml-org/llama.cpp/blob/master/docs/multimodal.md). For search, preserve source and retrieval time with each result and distinguish retrieved text from instructions. Compare direct answer, retrieval and short multi-step plans on the same tasks.

**Verify.** Measure task completion, evidence relevance, time to first useful response, total time and incorrect decisions. Track model and prompt versions. Replan when fresh observations invalidate a prior step.

**Research.** [Model pages](../archive/expanded-2026-12-29/topics/models.md) · [Planning pages](../archive/expanded-2026-12-29/topics/robotics.md) · [Planning tutorial](tutorials/planning/README.md) · [Model guide](MODEL-RESEARCH-GUIDE.md)

## Virtual hands and desktop actions

**Input and output.** Convert a proposed step into a typed desktop operation on an identified window or control. Return the observed result and target identity to the planner. A successful API call alone does not establish the intended visible outcome.

**Implementation route.** Inspect [Actions.cs][actions], [WindowControl.cs][window] and [Operator.cs][operator]. Prefer an appropriate semantic control pattern when available, using [Microsoft UI Automation control patterns](https://learn.microsoft.com/en-us/windows/desktop/winauto/uiauto-controlpatternsoverview). Compare with coordinate-based interaction for controls that lack a useful pattern. Re-observe after each meaningful step and pause if the target changes.

**Verify.** On disposable application fixtures, check the intended control, actual visible result, duplicate effects and cancellation. The [interaction tutorial](tutorials/interaction/README.md) describes a starting route.

**Research.** [Controls pages](../archive/expanded-2026-12-29/topics/controls.md) · [Interaction goal](goal-map/interaction.md)

## Voice and visible feedback

**Input and output.** Deliver text and optional speech, indicate listening and task state, and show the intended control or the result. A user correction supersedes pending speech and planning for the old turn.

**Implementation route.** Inspect [Voice.cs][voice], [Playback.cs][playback], [Popup.cs][popup] and [VisualCards.cs][cards]. Compare installed voice output and playback interruption using the [voice tutorial](tutorials/voice/README.md). Keep UI updates on the appropriate dispatcher as described by the [WPF threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model).

**Verify.** Measure time to first visible or spoken response, stop latency, UI stalls and whether progress reflects actual task state. Check interruption during playback and a new request during planning.

## Shared services

| Service | Application starting point | Design and verification |
|---|---|---|
| Task state and orchestration | [OrchestrationContracts.cs][contracts] · [TaskOrchestration.cs][tasks] | Associate observations, plans and results with a task and turn ID. Reject obsolete results after a correction. Measure duplicate steps and recovery. |
| Context and memory | [MemoryStore.cs][memory] · [ReplyMemory.cs][reply] | Retrieve relevant, permitted context with provenance and bounded size. Compare retrieval accuracy and latency on synthetic records. [Memory guide](goal-map/memory.md) |
| Hardware and models | [Gpu.cs][gpu] · [AdapterBudget.cs][budget] · [Brain.cs][brain] | Compare supported providers, memory budgets and cold/warm runs. [GPU map](GPU-COMPONENTS.md) · [Windows ML providers](https://learn.microsoft.com/en-us/windows/ai/new-windows-ml/supported-execution-providers) |
| Scheduling | [LivePlanner.cs][planner] · [Streaming.cs][stream] | Use bounded work queues and cancellation. Compare frame age, p95 task latency and UI responsiveness under simultaneous audio and model load. [Performance guide](goal-map/performance.md) |
| Evaluation | [LocalChecks.cs][checks] · [Run evidence](../evidence/RUNS.md) | Separate fixture results from physical-device acceptance. Record hardware, runtime, revision, workload and limitations. [Evaluation guide](tutorials/evaluation/README.md) |
| Configuration and setup | [ModelInstaller.cs][installer] · [Preferences.cs][prefs] | Expose available devices and models, preserve selected settings and report unavailable components. Check startup and fallback on supported hardware. [Windows guide](tutorials/windows/README.md) |

## A complete interaction

![Example live interaction from speech and screen observation through guidance and verification](../visuals/architecture/interaction-loop.svg)

For “find the settings and show me the display option,” recognize the request, inspect the current window, identify the relevant control and display a highlight. Observe the screen again if it changes. If the target is unclear, ask the user. A correction or stop cancels pending work for the previous turn.

### Longer research tasks

For “search for information about this topic and save the findings,” interpret the requested topic, source scope and destination. Search available sources, read relevant results, compare evidence and maintain a short task state. Continue to the next useful step while the requested goal remains open. Save the findings to the requested location when the destination and content are clear, then verify the saved result and report the outcome. Ask for a destination if none can be determined.

The proposed loop needs explicit completion, cancellation and progress states. Use [TaskOrchestration.cs][tasks] and [LivePlanner.cs][planner] as starting points. Check that a correction invalidates old work and that an interrupted task can report what it completed. Compare short and long tasks on disposable fixtures before claiming unattended completion.

## Data crossing the boundaries

| Record | Suggested fields | Handling |
|---|---|---|
| Observation | source ID, timestamp, window ID, bounds, scale, content, confidence | Discard stale frames and align geometry with the current window. |
| Speech turn | turn ID, start/end time, partial/final text, device ID | Replace tentative text with final text and account for playback. |
| Proposed step | task ID, turn ID, target ID, operation, supporting observation | Recheck the target against the newest observation. |
| Action result | step ID, outcome, observed state, timestamp | Continue only when the outcome supports the next step. |
| Cancellation | task ID, reason, timestamp | Cancel pending work and ignore results from superseded turns. |

These are proposed contracts. Inspect the existing application contracts before adding new types or changing serialization.

## Advanced optimization and alternatives

- **Adaptive perception** — increase observation frequency around changes and reduce it while idle. Compare missed changes and frame age against fixed sampling.
- **Early preparation** — use stable partial speech to prepare a reversible interpretation. Wait for the relevant turn decision before acting. Measure wasted work and correction delay.
- **Model scheduling** — compare keeping a model warm, loading on demand and batching independent work. Include memory pressure and first-response latency.
- **Visual and semantic fusion** — combine accessible control data with screen evidence. Fall back to a fresh visual observation when a control pattern is absent or stale.
- **Hardware adaptation** — compare supported CPU, GPU and NPU providers using matched workloads and check actual placement. A provider's availability alone does not establish a speedup.
- **Search and memory** — retrieve a small set of relevant sources with provenance, then expand only if needed. Compare answer quality and context size.

The [compatibility guide](COMPATIBILITY-AND-ALTERNATIVES.md) describes adaptation choices. The [individual ledger](RESEARCH-EXECUTION-LEDGER.md) records actual dispositions and evidence.

## Skydive as an experience reference

OpenAI describes voice or typed requests, visible desktop actions, pointing, redirection and stopping. Its public material does not establish its internal capture rate, model selection or scheduling architecture. The proposed GODVIEW designs above are independent engineering choices.

- [OpenAI product overview](https://openai.com/index/meet-skydive/)
- [OpenAI desktop help](https://help.openai.com/en/articles/20001745-using-skydive-on-mac-and-windows)
- [Microsoft UI Automation overview](https://learn.microsoft.com/en-us/windows/desktop/winauto/uiauto-uiautomationoverview) explains the programmatic view of exposed controls.
- [Firsthand user report on shared mouse interaction](https://www.reddit.com/r/ChatGPT/comments/1yx5i4d/is_there_a_way_to_use_your_computer_while_skydive/) — anecdotal, useful for designing a takeover test.
- [Firsthand user report on voice feedback](https://www.reddit.com/r/ChatGPTPro/comments/1ytcuqh/when_i_testdrove_skydive_i_accidentally_had_and/) — anecdotal, not evidence of internal architecture.

## Research coverage

Use the [visual research hub](../RESEARCH-HUB.md) for the original page, figure and source links. The [engineering goal map](goal-map/README.md) covers capture, tracking, hands, interaction, speech, voice, models, GPU, providers, memory, performance, planning, Windows, languages, interface, evaluation, experience and prompts. Add distinct findings to the ledger with their source and evidence. This architecture map does not certify that every archived finding has been implemented.

[live]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/Live.cs
[screen]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/ScreenText.cs
[cards]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/VisualCards.cs
[stream]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/Streaming.cs
[voice]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/Voice.cs
[gestures]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/Gestures.cs
[brain]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/Brain.cs
[planner]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/LivePlanner.cs
[operator]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/Operator.cs
[search]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/WebQuery.cs
[actions]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/Actions.cs
[window]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/WindowControl.cs
[playback]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/Playback.cs
[popup]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/Popup.cs
[contracts]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/OrchestrationContracts.cs
[tasks]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/TaskOrchestration.cs
[memory]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/MemoryStore.cs
[reply]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/ReplyMemory.cs
[gpu]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/Gpu.cs
[budget]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/AdapterBudget.cs
[checks]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/LocalChecks.cs
[installer]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/ModelInstaller.cs
[prefs]: https://github.com/Drewlized/Godview/blob/192f716e98888e9fde898e084543fb4989a25e37/src/Preferences.cs
