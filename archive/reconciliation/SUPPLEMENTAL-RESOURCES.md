# Phase 01 supplemental resource review

New research leads, reviewed separately from the preserved PDF. These entries do not recover missing original messages. Links were checked at the time of this review. Application changes and hardware results remain open.

The archive column reports exact normalized URL matches in the saved annotation records. A missing match does not establish that the subject was absent.

| Resource | Archive match | Application use | Next check |
|---|---|---|---|
| [Windows ML setup](https://learn.microsoft.com/en-us/windows/ai/new-windows-ml/get-started) | No exact match | Run a small ONNX model on CPU before comparing available providers. | Check Windows build and provider requirements. |
| [Windows ML provider catalog](https://learn.microsoft.com/windows/ai/new-windows-ml/supported-execution-providers) | [169](../expanded-2026-12-29/pages/169.md) | Record installed and available providers separately. | Measure actual placement on the target device. |
| [Windows SDK samples](https://github.com/microsoft/WindowsAppSDK-Samples) | No exact match | Inspect the Windows ML examples for C#, C++ and Python integration patterns. | Adapt a single sample to a disposable project. |
| [Optical flow tutorial](https://docs.opencv.org/4.x/d4/dee/tutorial_optical_flow.html) | [117](../expanded-2026-12-29/pages/117.md) | Compare sparse Lucas–Kanade tracking with fresh detection. | Measure drift and recovery on synthetic sequences. |
| [Hand Landmarker](https://developers.google.com/edge/mediapipe/solutions/vision/hand_landmarker) | No exact match | Compare image, video and live-stream modes with the existing worker. | Measure frame age, jitter and reacquisition. |
| [Screen capture](https://learn.microsoft.com/en-us/windows/apps/develop/media-authoring-processing/screen-capture) | No exact match | Study frame-pool creation and resizing. | Measure frame age and copies across display changes. |
| [WPF threading](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model) | No exact match | Keep expensive work away from the UI dispatcher. | Measure input stalls under inference load. |
| [Bounded channels](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels) | [18](../expanded-2026-12-29/pages/018.md), [64](../expanded-2026-12-29/pages/064.md), [82](../expanded-2026-12-29/pages/082.md) | Explore bounded producer and consumer queues for frame processing. | Compare latest-frame latency and dropped frames. |
| [ONNX performance tuning](https://onnxruntime.ai/docs/performance/tune-performance) | [15](../expanded-2026-12-29/pages/015.md) | Inspect threading and profiling options for the installed runtime. | Compare matched workloads and resource use. |
| [Streaming speech example](https://github.com/ggml-org/whisper.cpp/blob/master/examples/stream/README.md) | No exact match | Study the upstream streaming example as a reference. | Compare transcript accuracy and finalization delay. |
| [Multimodal model guide](https://github.com/ggml-org/llama.cpp/blob/master/docs/multimodal.md) | No exact match | Check model and projector compatibility for the pinned runtime. | Compare visual task accuracy and memory. |
| [Windows ML samples](https://github.com/microsoft/WindowsAppSDK-Samples) | No exact match | Find a runnable upstream example before designing a provider adapter. | Record SDK and hardware prerequisites. |
| [Codex skills](https://learn.chatgpt.com/docs/build-skills) | No exact match | Package repeated research workflows as an on-demand skill. | Check whether a fresh agent selects the skill for the intended task. |
| [Claude skills](https://code.claude.com/docs/en/skills) | No exact match | Compare skill discovery and the platform-specific folder conventions. | Check the installed Claude Code version. |
| [OpenAI prompt engineering](https://developers.openai.com/api/docs/guides/prompt-engineering) | [201](../expanded-2026-12-29/pages/201.md) | Use clear task instructions, relevant context and examples. | Compare results on a fixed set of representative tasks. |
| [Claude prompt engineering](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/overview) | No exact match | Review task-specific prompting patterns and evaluation guidance. | Check output quality across multiple tasks. |
| [Custom GPT setup](https://help.openai.com/en/articles/8554397-creating-and-editing-gpts) | No exact match | Distinguish GPT knowledge uploads from repository agent skills. | Check the product surface and available file limits. |

## Community leads

- [LocalLLaMA discussion of Vulkan and CUDA](https://www.reddit.com/r/LocalLLaMA/comments/1saizts) reports differing results across setups. Use it to identify comparison questions, then measure the actual hardware.
- [Prompting experiences](https://www.reddit.com/r/ChatGPTPromptGenius/comments/1qz2zqq) describe personal workflows. Treat claims as anecdotes and compare them against a fixed task set.
