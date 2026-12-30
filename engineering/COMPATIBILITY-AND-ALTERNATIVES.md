# Compatibility and alternatives

## Approach

Start with the current GODVIEW implementation. Identify the exact mismatch in data format, API, runtime, hardware or timing. Investigate a documented configuration, typed adapter, conversion or separate worker before replacing a working component. Measure the cost of the adaptation as well as its benefit.

The inspected [Windows project](https://github.com/Drewlized/Godview/blob/main/src/DrewOrbit.csproj) uses .NET 10, WPF, Vortice, managed ONNX Runtime, NAudio, Whisper.net and sherpa-onnx. A managed package reference alone does not prove a native execution provider is installed. Refresh the project and runtime versions before implementing.

## Component decisions

### Local language and vision inference

- **Current starting point** — [Brain.cs](https://github.com/Drewlized/Godview/blob/main/src/Brain.cs) and the [hardware policy](PHASE-02-HARDWARE-MODELS.md).
- **Options** — Retain the existing llama.cpp path. Compare supported CPU and Vulkan builds. CUDA is a candidate for compatible NVIDIA hardware and models. Check the [llama.cpp build guide](https://github.com/ggml-org/llama.cpp/blob/master/docs/build.md) and [multimodal guide](https://github.com/ggml-org/llama.cpp/blob/master/docs/multimodal.md).
- **Prerequisites** — Match the executable, model format and projector. A CUDA build needs compatible NVIDIA drivers and CUDA libraries. Pin the versions for the chosen build.
- **Adaptation** — Keep the application request format stable while a backend adapter translates model options and normalizes results. Keep the working backend available.
- **Decision check** — Compare the same visual and text tasks, cold and warm startup, peak memory and first-content latency.

### ONNX and Windows acceleration

- **Current starting point** — [Project dependencies](https://github.com/Drewlized/Godview/blob/main/src/DrewOrbit.csproj) and [adapter budget](https://github.com/Drewlized/Godview/blob/main/src/AdapterBudget.cs).
- **Options** — Compare CPU execution with [Windows ML](https://learn.microsoft.com/en-us/windows/ai/faq), [DirectML](https://onnxruntime.ai/docs/execution-providers/DirectML-ExecutionProvider.html) or [CUDA](https://onnxruntime.ai/docs/execution-providers/CUDA-ExecutionProvider.html) where applicable. ONNX Runtime describes DirectML as in sustained engineering and points new Windows development toward WinML.
- **Prerequisites** — Check OS support, native runtime and provider versions, driver requirements, model operators and tensor shapes. CUDA package requirements vary by release.
- **Adaptation** — Isolate session creation and provider selection. Check actual operator placement and retain a CPU path when a provider cannot run the model.
- **Decision check** — Compare output tolerance, task accuracy, startup, memory and fallback behavior on the target hardware.

### Hand landmarks

- **Current starting point** — [Gestures.cs](https://github.com/Drewlized/Godview/blob/main/src/Gestures.cs) and the [hand tutorial](tutorials/hands/README.md).
- **Options** — Compare [MediaPipe Hand Landmarker](https://developers.google.com/edge/mediapipe/solutions/vision/hand_landmarker) with the existing landmark worker. The [Gesture Recognizer](https://developers.google.com/edge/mediapipe/solutions/vision/gesture_recognizer) also supplies gesture categories.
- **Prerequisites** — Inspect the separately installed camera worker and model bundle. The checked-out application source expects a worker beside the executable.
- **Adaptation** — Translate the landmark order, aspect ratio, coordinates and monotonic time into the existing `HandFrame` format. Preserve preview, stale-frame handling and calibration.
- **Decision check** — Compare jitter, lost-hand recovery and false gesture detections on synthetic frames and a consenting physical setup.

### Desktop capture

- **Current starting point** — [Live.cs](https://github.com/Drewlized/Godview/blob/main/src/Live.cs) and the [capture tutorial](tutorials/capture/README.md).
- **Options** — Compare the current capture path with [Windows Graphics Capture](https://learn.microsoft.com/en-us/windows/apps/develop/media-authoring-processing/screen-capture).
- **Prerequisites** — Check Windows API availability, display geometry and frame-pool behavior on resize.
- **Adaptation** — Normalize frame dimensions, timestamp and coordinate space at the capture boundary. Keep frame ownership explicit and discard stale observations.
- **Decision check** — Measure frame age, copies, resource use and multi-display correctness.

### Speech recognition

- **Current starting point** — [Streaming.cs](https://github.com/Drewlized/Godview/blob/main/src/Streaming.cs) and [Voice.cs](https://github.com/Drewlized/Godview/blob/main/src/Voice.cs).
- **Options** — Compare the existing [Whisper.net](https://github.com/sandrohanea/whisper.net) and [sherpa-onnx](https://github.com/k2-fsa/sherpa-onnx) paths for streaming and final recognition.
- **Prerequisites** — Pin compatible model files, runtime versions, sample rate and channel format.
- **Adaptation** — Normalize audio at the boundary and retain utterance IDs, partial revisions and finality when combining results.
- **Decision check** — Replay matched synthetic utterances. Measure word error, intended commands, false actions and finalization delay.

### Native interoperability

- **Current starting point** — [The .NET project](https://github.com/Drewlized/Godview/blob/main/src/DrewOrbit.csproj) and existing C# components.
- **Options** — Prefer managed code for ordinary work. Compare a native library or separate worker for a measured hot path. Consult [.NET native interoperability](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/).
- **Prerequisites** — Match process architecture, ABI, ownership rules and library versions.
- **Adaptation** — Use a small typed boundary with explicit data ownership, cancellation and error results. Include serialization or copying in timings.
- **Decision check** — Compare equivalent outputs and end-to-end latency before accepting the added dependency.

## Plan ahead

For each candidate, record the target user outcome, current revision, required dependencies, supported hardware, input and output contract, fallback, resource budget and unresolved assumptions. Separate predicted gains from measured gains. Review the [individual ledger](RESEARCH-EXECUTION-LEDGER.md) before creating a new entry.

Use the [goal map](goal-map/README.md) and [tutorial index](tutorials/README.md) for other components. Add a candidate when new evidence warrants one. Record why an alternative was accepted, deferred or rejected and what would change that decision.
