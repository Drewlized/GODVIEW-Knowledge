# Implementation record · 2026-12-30

Application revision [711bafbf35d58fc83bec6c78f970562df920cbf0](https://github.com/Drewlized/Godview/commit/711bafbf35d58fc83bec6c78f970562df920cbf0). See the application's [verification record](https://github.com/Drewlized/Godview/blob/711bafbf35d58fc83bec6c78f970562df920cbf0/docs/verification/visual-context-and-timing.md).

## R-001 · Located screen text

The [Windows OCR word API](https://learn.microsoft.com/en-us/uwp/api/windows.media.ocr.ocrword.boundingrect) supplies word bounds. [DetailReader.cs](https://github.com/Drewlized/Godview/blob/711bafbf35d58fc83bec6c78f970562df920cbf0/src/DetailReader.cs), ScreenText.SceneWords and Operator.PlanStep carry bounded word locations into the planner when accessible controls are sparse. The offline coordinate fixture passed. Test actual OCR accuracy, scaling and unfamiliar applications before verifying production behavior.

## R-002 · Partial-turn preparation

[LivePlanner.cs](https://github.com/Drewlized/Godview/blob/711bafbf35d58fc83bec6c78f970562df920cbf0/src/LivePlanner.cs) and Apps.WarmCatalog prepare a local application lookup during stable partial speech. Existing prediction matching rejects changed turns and context. Offline prediction invalidation checks passed. Measure first action and correction delay with real speech.

## R-003 · Decode speed reporting

The [llama.cpp server reference](https://github.com/ggml-org/llama.cpp/blob/master/tools/server/README.md) describes timing fields. [Brain.cs](https://github.com/Drewlized/Godview/blob/711bafbf35d58fc83bec6c78f970562df920cbf0/src/Brain.cs) reads predicted tokens and milliseconds when supplied. A synthetic stream passed the rate and malformed-data checks. Real server speed and the 500 tok/s goal remain unmeasured.

## R-004 · Local model adaptation

The [PEFT integration guide](https://huggingface.co/docs/trl/v0.27.0/en/peft_integration) informed the [local LoRA example](../machine-learning/examples/README.md). The synthetic dataset validator passed with eight training and four validation records and disjoint scenario groups. Training was not run and no adapter is integrated. Next, select a licensed local model and evaluate on a larger independent task set.

## Negative commands and audio intent · 2026-12-30

- [85ddb1a362a6581663469c460e9ed0966c4c1de3](https://github.com/Drewlized/Godview/commit/85ddb1a362a6581663469c460e9ed0966c4c1de3) changes Popup.Run and HoldNegatedSpeech. Check original and rewritten requests, including typed negation. Only spoken fragments arm the six-second hold. Popup.Verify covers split targets, clean follow-ups, literal text and both rewrite directions.
- [d9500a3a7ac4486a90e64c483c2394e8a06b4c82](https://github.com/Drewlized/Godview/commit/d9500a3a7ac4486a90e64c483c2394e8a06b4c82) changes Intent.IsDiscussion and SupportsAudio. Split “don t” is discussion. Require exactly one direction among louder, quieter, mute and unmute, including indirect aliases. Popup.Verify exercises four conflicting requests against all four operations and two clear aliases.

A V8 replay of the extracted command pattern matched seven negative and rejected six control phrases. A separate replay of the audio predicates found two directions for each of four conflicts and one for each of two clear aliases. These checks omit address stripping, .NET regex behavior and dispatcher state. They establish no physical or latency result.

To reproduce, run `pwsh -NoProfile -File tests/Offline.ps1` on Windows. Next replay typed and live turns with output instrumentation. Check that “please don't open” followed by “YouTube” causes zero launches, a fresh “open Paint” remains eligible, and conflicting audio requests cause zero mixer writes. Include expiry, cancellation, changed microphone session and early local routes. Keep P0-04 and P0-05 open.

[Speech tutorial](tutorials/speech/README.md) · [Original page 31](../archive/expanded-2026-12-29/pages/031.md) · [Speech flow](../visuals/topics/speech.svg)

The final transcript can contradict prepared work. Invalidate predictions on a held request. A voice activity detector can segment the utterance but cannot authorize the action. Keep this check local across recognizers. No runtime or license change. R-002 remains in progress and the scorecard has no new matched measurement.

### Windows evidence

[Run 75](https://github.com/Drewlized/Godview/actions/runs/52739974019) passed 147 original offline checks at 85ddb1a. [Run 76](https://github.com/Drewlized/Godview/actions/runs/52740148056) passed 152 at d9500a3, including the additional audio cases. Both runs passed all three jobs, including candidate and baseline startup and restart. The synthetic Paint fallback was skipped. Run 76 also passed 21 preference and 40 update discovery checks. Live device and desktop effects remain unmeasured.
