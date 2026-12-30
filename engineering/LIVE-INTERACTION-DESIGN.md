# Live interaction design

[System architecture](SYSTEM-ARCHITECTURE.md) · [Implementation roadmap](ARCHITECTURE-ROADMAP.md) · [Phase dashboard](../PHASES.md)

## What is known

[OpenAI’s Skydive overview](https://openai.com/index/meet-skydive/) and [desktop help](https://help.openai.com/en/articles/20001745-using-skydive-on-mac-and-windows) describe spoken and typed requests, visible desktop work, pointing, interruption and redirection. The help page says work can begin before speech ends. These sources do not establish the internal model, frame rate, capture format or scheduling design.

The [OpenAI computer-use API guide](https://developers.openai.com/api/docs/guides/tools-computer-use) describes a public integration loop with a persistent environment and observations returned to a model. The [Realtime VAD guide](https://developers.openai.com/api/docs/guides/realtime-vad) describes speech-start and speech-stop events for supported API models. Neither establishes that Skydive uses that implementation. The following are hypotheses for GODVIEW to evaluate.

## Candidate design

| Hypothesis | Proposed implementation | Compare |
|---|---|---|
| Temporal context improves grounding | Keep a bounded history of timestamped observations and current window identity. Combine screen images, accessible controls and OCR word bounds. | Single observation against short history on moving targets and overlays |
| Early preparation reduces perceived delay | Warm the local app catalog and prepare a local intent forecast after stable partial speech. Accept only a matching final turn and current context. | Time to first useful action, wasted inference and correction delay |
| Adaptive observation reduces cost | Refresh around changes and before a step. Reduce sampling when the view is unchanged. Retain recent frames for spoken references. | Fixed sampling versus adaptive sampling on frame age, missed changes and resource use |
| Iterative planning handles unfamiliar apps | Select a next step from the current view, observe its result, then continue or ask for clarification. Track progress and completion criteria. | One-step and multi-step task completion on previously unseen interfaces |
| Specialized helpers can improve precision | Use visible control patterns and OCR when available. Use image reasoning for unlabeled icons, drawings and overlays. App-specific adapters remain optional. | Correct targets, abstentions and latency with and without each helper |

## Example timeline

For “open Paint and draw a blue circle,” partial speech can warm app discovery and prepare a tentative interpretation. The finalized request determines whether to launch. After the app opens, inspect its current canvas and controls, choose the next step and observe the result. If the user says “actually, don’t,” cancel pending work. No partial transcript alone authorizes a desktop action.

For “research this topic and save the findings,” maintain the topic, source references, progress and requested destination. Search, read and compare results, then write to the specified destination and verify the saved result. Stop when the requested outcome is satisfied, the user interrupts or a necessary detail is missing.

## Application starting points

- [LivePlanner.cs](https://github.com/Drewlized/Godview/blob/main/src/LivePlanner.cs) holds local forecasts and matches them to final turns.
- [DetailReader.cs](https://github.com/Drewlized/Godview/blob/main/src/DetailReader.cs) and [ScreenText.cs](https://github.com/Drewlized/Godview/blob/main/src/ScreenText.cs) provide screen text observations.
- [Operator.cs](https://github.com/Drewlized/Godview/blob/main/src/Operator.cs) selects a next step from current evidence.
- [TaskOrchestration.cs](https://github.com/Drewlized/Godview/blob/main/src/TaskOrchestration.cs) is a starting point for task state and completion.

The [execution ledger](RESEARCH-EXECUTION-LEDGER.md) tracks individual evidence. Test proposed designs on matched tasks and hardware before marking a production improvement verified.
