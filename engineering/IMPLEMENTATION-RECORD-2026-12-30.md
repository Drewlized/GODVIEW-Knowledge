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

## Speech disagreement and directional targeting

### P0-04 · R-002

[8966c40](https://github.com/Drewlized/Godview/commit/8966c4070d1c84090f347937e764fec6b687177b) shares Popup.GuardedAction between HoldNegatedSpeech and ConflictingPolarity. FinalizeWords resets predictions on lost negation. SelectionConflict compares Intent.AudioDirection for two distinct, unambiguous adjustments, including named aliases. An explicit stop still bypasses audio comparison. This is a transcript check after recognition. It cannot recover negation omitted by both recognizers.

Next replay synchronized streaming and final audio with an active action, cancel during refinement, then deliver the old callback after a new session starts. Log zero stale actions, actual mixer writes, missed stops and interruption delay.

### P0-07 · T-173

[61bf56d](https://github.com/Drewlized/Godview/commit/61bf56d4ed7d1febc0de47d1644bd2423afe69ed) changes Desktop.DirectClick and adds DirectionalIndex. Resolve left/right and top/bottom by control center on the specified axis. Equal extreme centers leave the request ambiguous. Ordinal selection keeps reading order. Tests include negative origins, reversed enumeration, unequal widths and empty bounds. This evaluates UI Automation geometry only. It does not establish OCR accuracy, occlusion handling or tolerance to near ties.

Next use a disposable WPF window with two aligned buttons named Settings. Verify no input for a tied rightmost request, move one button, then verify exactly one invocation of the correct target. Repeat across mixed DPI displays, with a layout change before dispatch.

Earlier evidence remains relevant for [prediction invalidation](https://github.com/Drewlized/Godview/blob/fc9cbeb0596e32a1fa053a9ae0424f50eaab7b57/docs/verification/visual-context-and-timing.md) and [guide aliases](https://github.com/Drewlized/Godview/blob/ff33cccbc8946fd2f08f9fc3bb148182ba821b9f/docs/verification/site-and-guide.md). No scorecard change pending matched trials.

### Windows checks

[Run 81](https://github.com/Drewlized/Godview/actions/runs/52741369067) passed 159 offline checks at 8966c40. [Run 82](https://github.com/Drewlized/Godview/actions/runs/52741553790) passed 162 at 61bf56d. Both passed all three jobs including Windows production compilation and candidate and baseline startup/restart. The original offline suite passed without synthetic Paint fallback. Reproduce using `pwsh -NoProfile -File tests/Offline.ps1` on Windows. These runs predate the concurrent inspection changes. Test the combined revision before claiming integrated acceptance.

[Speech guide](tutorials/speech/README.md) · [Original audio research](../archive/expanded-2026-12-29/pages/031.md) · [Coordinate diagram](../visuals/topics/coordinates.svg). The comparison is local across transcript providers. No model, capture backend or license change.

## Moving controls and live cancellation

### P0-07 · Matching controls at activation

[e03b7accffb3863574fd2d058e96f71bfa3cecd0](https://github.com/Drewlized/Godview/commit/e03b7accffb3863574fd2d058e96f71bfa3cecd0) binds the other top-ranked matches to the inspected view in Desktop.DirectClick for directional and ordinal decisions. Desktop.Execute uses RankingStable at activation to check the original peers first and the selected control last. Both accessible and independent paths reject changes. The existing Unchanged predicate compares visibility, enabled state, password protection, bounds, label and type. A moved competitor invalidates the decision even if the chosen button never moved.

Popup.Verify exercises the production ranking guard with three synthetic rectangles. It allows an unchanged set and rejects a moved peer and a moved target. The check covers previously matched controls. Newly inserted controls and changes between the last UI Automation read and native invocation still require testing. A blocked provider can delay revalidation.

### P0-04 · Live speech

- [e03b7accffb3863574fd2d058e96f71bfa3cecd0](https://github.com/Drewlized/Godview/commit/e03b7accffb3863574fd2d058e96f71bfa3cecd0) rechecks ownership after asynchronous interruption retry and suppresses stale failure captions. Popup.FinalizeWords consumes a pending decoder task in the test. One case cancels while it is pending. Another resets the turn and then supplies a late command. Both check issuance and queue state.
- [f116e7dd4335bbc595c51477104dbd0434a92bc1](https://github.com/Drewlized/Godview/commit/f116e7dd4335bbc595c51477104dbd0434a92bc1) makes LivePlanner.Take wait on the linked prediction token. Popup.RouteSpoken links fallback classification to the microphone lifetime. A stalled resolver stays incomplete while its caller is released. A subsequent prediction must still work.
- [2a324484c1b02cd6ae635d5269331a1739593fdf](https://github.com/Drewlized/Godview/commit/2a324484c1b02cd6ae635d5269331a1739593fdf) adds a queued Popup.CheckSpeaker callback with a replaced task owner, then exercises partial and final stop through Popup.HandleWords. Final stop must cancel the active task and clear the pending queue.

The three-second test bounds detect stalls. They do not measure typical latency. Tests inject transcript tasks and strings. No microphone, speaker recognition or real mixer operation was exercised.

### Next integrated checks

1. On a disposable WPF window with two identically named buttons, move the other button during pointer announcement. Count actual invocations. Require zero after movement and one correct invocation when stable. Repeat with a newly added third match.
2. Replay speech through a selected Windows endpoint with a task in progress. Timestamp speech onset, final callback, cancellation and last input. Report p50 and p95 interruption delay, false stops, missed stops and stale actions separately.

### WPF layout and pixel boundaries

[ebc36fc33c2762380025bc0c068e70a9e6170f8b](https://github.com/Drewlized/Godview/commit/ebc36fc33c2762380025bc0c068e70a9e6170f8b) adds Popup.VerifyMovingButtons. Two WPF buttons share a name. One crosses the stationary rightmost target, then returns. The disconnected layout uses production direction selection and ranking checks with synthetic WPF routed click events. It exercises no cross-process UI Automation or global pointer input.

[b6d1d23b0e961b0a19e57cdffcc9266198bab149](https://github.com/Drewlized/Godview/commit/b6d1d23b0e961b0a19e57cdffcc9266198bab149) adds Desktop.PhysicalActionPoint. Use an interior integer pixel for a valid fractional hint. Reject the far edges and fall back to the center for unusable hints. Keep existing hit and coverage checks. Cases include negative monitor origins, fractional rectangles and a NaN hint. These are geometry checks only.

[UI Automation coordinate systems](https://learn.microsoft.com/en-us/dotnet/framework/ui-automation/ui-automation-and-screen-scaling) · [Win32 point containment](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-ptinrect) · [Canceling a wait in .NET](https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/cancel-non-cancelable-async-operations)

### Windows verification

Run `pwsh -NoProfile -File tests/Offline.ps1` on Windows. Totals include concurrent contributors' cases.

| Run | Source | Offline checks |
|---|---|---:|
| [93](https://github.com/Drewlized/Godview/actions/runs/52742604711) | e03b7ac | 193 |
| [95](https://github.com/Drewlized/Godview/actions/runs/52742751193) | f116e7d | 198 |
| [97](https://github.com/Drewlized/Godview/actions/runs/52742899441) | 2a32448 | 201 |
| [103](https://github.com/Drewlized/Godview/actions/runs/52743201616) | ebc36fc | 207 |
| [107](https://github.com/Drewlized/Godview/actions/runs/52743402760) | b6d1d23 | 213 |

All five runs passed the Windows job and both startup/restart jobs. The original suite ran without the alternate Paint catalog. No live hardware or benchmark score was inferred.

### Overlapping display searches

[00ac8bea701e39908c3de7ce49b61726c1f044d9](https://github.com/Drewlized/Godview/commit/00ac8bea701e39908c3de7ce49b61726c1f044d9) adds Popup.RunDisplaySearch. Popup.FindOnDisplays now retains the initial opacity across replacements. Cancel the earlier search before capturing the next image. Only the current owner restores opacity. Popup.Verify runs both completion orders with controlled tasks and a starting opacity of 0.75. The obsolete task must reject its result. A physical multi-monitor search with slow OCR, display removal and rapid cancellation remains open.

[WPF threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model) was consulted via Context7. Capture runs off the UI thread. Window state remains dispatcher-owned.

[Windows run 110](https://github.com/Drewlized/Godview/actions/runs/52743701086) passed all three jobs and 218 offline checks. [Roadmap evidence](https://github.com/Drewlized/Godview/blob/804176d978756003297f4551b8e99733eeb7bd83/docs/verification/movement-and-cancellation.md). Next check cancellation while OCR is stalled and confirm window visibility on each exit path.

## Display cancellation and card OCR

### Window recovery

[c97b67f323c294d1b2341cc395981712cf99a947](https://github.com/Drewlized/Godview/commit/c97b67f323c294d1b2341cc395981712cf99a947) updates Popup.RunDisplaySearch to end the UI wait on cancellation. Popup.RetireDisplaySearch observes late failure and disposes the source only after worker completion. In the Windows test an uncooperative OCR task remains pending while opacity returns to 0.75. The test then injects a late failure. [Run 123](https://github.com/Drewlized/Godview/actions/runs/52744292751) passed all three jobs with 222 offline checks. The three-second assertion is a timeout, not a latency measurement. Provider work can still continue after cancellation.

### OCR and targeting

[923e7e27bdbedda253cf6f2411dd3f4b31b9593b](https://github.com/Drewlized/Godview/commit/923e7e27bdbedda253cf6f2411dd3f4b31b9593b) defers native SoftwareBitmap creation in PanelReader.Read until after the language and pixel key misses. CardTiming.Run records allocation counts for cached and uncached loops. The hash and pixel copy are still required. Counts refer only to this bitmap allocation site.

[Run 7](https://github.com/Drewlized/Godview/actions/runs/52744292684) failed before this change with 0/60 exact and zero wrong selections. [Run 9](https://github.com/Drewlized/Godview/actions/runs/52744446963) reproduced a blank 7:12 at 32-pixel Arial Bold enlarged 3× on both polarities. The 26-pixel sample parsed as 432 seconds. [Concurrent fix ac6e7a0d004855f39b77846c95fd1698b3a0d53b](https://github.com/Drewlized/Godview/commit/ac6e7a0d004855f39b77846c95fd1698b3a0d53b) retries a blank crop once at 2×. Existing conflict and duplicate checks remain required.

[Chrome job](https://github.com/Drewlized/Godview/actions/runs/52744292684/job/163245029575) opened /videos/lake with exactly one click. Move, late move, rename and duration swap each reported a changed fixture and zero clicks. This evidence covers a disposable page only.

[.NET cancellation guidance](https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/cancel-non-cancelable-async-operations) via Context7 · [Windows SoftwareBitmap](https://learn.microsoft.com/en-us/uwp/api/windows.graphics.imaging.softwarebitmap) · [OcrEngine.RecognizeAsync](https://learn.microsoft.com/en-us/uwp/api/windows.media.ocr.ocrengine.recognizeasync)

[Windows run 127](https://github.com/Drewlized/Godview/actions/runs/52744447132) passed all three jobs and 222 offline checks at 923e7e2. Its [Chrome job](https://github.com/Drewlized/Godview/actions/runs/52744446963/job/163245539846) repeated the same one correct navigation and four abstentions. The separate duration gate still failed at that revision. [Run 11](https://github.com/Drewlized/Godview/actions/runs/52744703816) also failed the initial decision after the 2× retry. No allocation or latency improvement is established by those failed runs.

Next compare raw synthetic clock text across magnifications and interpolation modes, then require the original 60 exact decisions, swapped cards, duplicates and unreadable competitor to pass. Use the same fixture to compare uncached and cached native bitmap counts and latency. No scorecard change.

### Native-scale duration rerun

[Scale probe 15](https://github.com/Drewlized/Godview/actions/runs/52744983481/job/163247352062) read 7:12 at native scale. Nearest-neighbor resampling returned 7:42 at 2× and 3×. [ada03b57437594c2905d84c0cbaa039de46f63b4](https://github.com/Drewlized/Godview/commit/ada03b57437594c2905d84c0cbaa039de46f63b4) changes CardDurationEvidence.ReadCrop to retry blank 3× crops at native size. The parser still rejects contradictory evidence.

[Run 16 offline](https://github.com/Drewlized/Godview/actions/runs/52745259740/job/163248301615) passed 225 checks. Results for the same synthetic pair in milliseconds follow.

| Cache | Exact | Hits | New OCR bitmaps | Median | p95 |
|---|---:|---:|---:|---:|---:|
| Cleared per iteration | 30/30 | 0 | 90 | 202.628 | 223.338 |
| Warm | 30/30 | 90 | 0 | 13.750 | 18.899 |

Swapping durations selected the second card. Duplicates and a blank competitor produced no selection. This compares cache states on one revision. It does not isolate the time saved by allocation deferral or measure process memory.

[Run 16 Chrome](https://github.com/Drewlized/Godview/actions/runs/52745259740/job/163248302042) recorded one click on /hit/videos/lake and opened /videos/lake. Move, late move, rename and duration swap produced zero clicks each. Next test unfamiliar grids with duplicate titles, ads and missing metadata, and measure both wrong selections and abstentions. P0-08 remains in progress.

### Visual card identity

[74457ab6ea2efbf52f30f0952b0d7a79a64f0685](https://github.com/Drewlized/Godview/commit/74457ab6ea2efbf52f30f0952b0d7a79a64f0685) updates Desktop.ObserveCards, SameCardLayout and ResolveCard to use CardTitleKey and ResolveCardTitle. Use the same complete accessible label through observation, model selection and dispatch checks. Case and spacing differences are tolerated. Symbols and punctuation are retained. The index and unique title must agree. The comparison does not authorize model-supplied URLs or coordinates.

Popup.Verify covers matching and mismatched indices, repeated titles, an incomplete prefix, C++ versus C#, repeated JSON keys and an unpaired surrogate. [JsonElement.GetString](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement.getstring) and Context7 .NET Unicode guidance informed malformed-response handling. Invalid text must lead to clarification.

[5aed554dca5efacb19bb304014e2a553e5aafdad](https://github.com/Drewlized/Godview/commit/5aed554dca5efacb19bb304014e2a553e5aafdad) extends tests/CardDrift.cs with two acknowledged changes. The symbol case modifies only the accessible title of the target. The duplicate case changes a competitor to match the target's label. Both retain the original canvas pixels, geometry and destination. The Chrome harness uses duration-driven activation. It checks layout revalidation independently of model quality.

An accessible name can include channel or view metadata absent from the visible heading. Strict matching may ask for clarification in that case. Next measure abstentions on unfamiliar cards with extra accessibility metadata and adjacent advertisements. Use verified separate heading evidence before accepting abbreviated names.

[Windows integration 151](https://github.com/Drewlized/Godview/actions/runs/52746159814) passed all three jobs. [Card verification 21](https://github.com/Drewlized/Godview/actions/runs/52746159801) passed 227 offline checks and 60/60 duration decisions. The [Chrome log](https://github.com/Drewlized/Godview/actions/runs/52746159801/job/163251305625) shows exactly one click on /hit/videos/lake and verified /videos/lake for the stable page. Movement, late movement, rename, duration swap, peer movement, symbol change and duplicate title each produced zero clicks. There were no wrong or unverified actions in these eight cases. P0-08 remains open.

## Results from the Windows workspace

These ran on the owner's Windows 11 PC with synthetic windows on a private desktop. No personal window, microphone or speaker was used.

| Topic | Result | Record |
|---|---|---|
| Local model setup | 25 setup and damage checks pass | [local-model-setup](https://github.com/Drewlized/Godview/blob/c2d0f379f9baa74a54bb2368acd4841aeae2a58d/docs/verification/local-model-setup.md) |
| Spoken corrections | 90 of 102 phrases right, 3 wrong, 9 left to the model. Before: 22 right, 23 wrong | [evidence](https://github.com/Drewlized/Godview/tree/c2d0f379f9baa74a54bb2368acd4841aeae2a58d/tests/spoken-intent) |
| Speech startup, mute, volume, long replies | 394 offline and 199 state checks pass | [recovered-voice-fixes](https://github.com/Drewlized/Godview/blob/c2d0f379f9baa74a54bb2368acd4841aeae2a58d/docs/verification/recovered-voice-fixes.md) |
| Named and covered controls | 96 of 100 right, 2 wrong, 1 missed, 1 refused. Before: 59 right, 8 wrong | [named-controls](https://github.com/Drewlized/Godview/blob/c2d0f379f9baa74a54bb2368acd4841aeae2a58d/docs/verification/named-controls.md) |
| Tabs, notes, searches, slow answers | 16 bugs fixed. The request rules had 30 failures before and none after | [tabs-notes-and-lost-answers](https://github.com/Drewlized/Godview/blob/c2d0f379f9baa74a54bb2368acd4841aeae2a58d/docs/verification/tabs-notes-and-lost-answers.md) |

### Live speech model comparison

GitHub's Windows machines ran both models on the same clips at Godview revision 67e0a9f. Nemotron ran with 160 ms chunks.

| Clips | Model | Words wrong | Exact | Empty | Lost "not" or "don't" | CPU per second of audio |
|---|---|---:|---:|---:|---:|---:|
| Commands, 240 | Current | 18.30% | 119 | 1 | 8 of 30 | 0.10 |
| Commands, 240 | Nemotron | 11.02% | 137 | 14 | 10 of 30 | 0.62 |
| Commands with babble, 240 | Current | 28.64% | 87 | 1 | 12 of 30 | 0.10 |
| Commands with babble, 240 | Nemotron | 15.90% | 113 | 24 | 11 of 30 | 0.62 |
| Human recordings, 160 | Current | 2.61% | 116 | 0 | 0 of 26 | 0.11 |
| Human recordings, 160 | Nemotron | 3.06% | 113 | 0 | 0 of 26 | 0.69 |

Nemotron gets more command words right and finishes sooner. It also returns nothing for more commands and uses about six times the processor. The current model stays. Both models drop "don't" from some synthetic commands, so a live transcript must never be the only evidence before closing or deleting something. Next measure how often the second, full transcription restores the lost "don't".

### Endpoint agreement and independent pointer feedback

On 2026-12-30 [Godview 0f7d49f](https://github.com/Drewlized/Godview/commit/0f7d49f1df1428e066597697394471db02a50cbf) changed Popup.EarlyDecode and FinalizeWords to require an independent endpoint reading for English close, delete, remove, erase, discard, uninstall and empty trash or recycle bin requests. UnconfirmedAction declines conflicting, missing or negated readings. A stop can still interrupt. [Windows 228](https://github.com/Drewlized/Godview/actions/runs/52793310580) passed 401 offline checks including a short endpoint and split negation. A preview can end before a correction, so these requests sacrifice early reuse. Other verbs, shared misses and valid paraphrases need separate evaluation.

[Godview 9d6c75d](https://github.com/Drewlized/Godview/commit/9d6c75dba09f1715ab62535963560686a93cef91) passes the Desktop.MovePointer cancellation token through Popup to PointerFrames.Offer and Drain. One pending callback holds the latest position. [Windows 229](https://github.com/Drewlized/Godview/actions/runs/52793631945) passed 405 offline checks including one final draw from 501 samples, cancellation during motion and after enqueue, and closure. [Disposable Chrome](https://github.com/Drewlized/Godview/actions/runs/52793631801) produced 8 correct actions, 19 abstentions and zero wrong or unverified results. Elevated Explorer skipped full tab selection. These cases establish queue behavior and browser regressions only. Measure cancellation to last displayed frame, hotspot alignment, drag and release on real mixed-DPI monitors.

The [WPF dispatcher model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model) informs the decision to bound posted work before the UI thread sees it. The [Sherpa offline stream](https://github.com/k2-fsa/sherpa-onnx/blob/master/scripts/dotnet/OfflineStream.cs) supports a separate full waveform pass. Neither source establishes GODVIEW performance.

### Spoken withdrawal under decoder load

[Godview 11593a3](https://github.com/Drewlized/Godview/commit/11593a358dc1fd621e7fd478c69ace74af6f74c5) keeps input blocked while a final correction is pending. A later partial can end the short preview hold but no longer releases the endpoint check. QueueSpeakerFinal also withdraws the old task when the speaker queue cannot accept a correction. [Windows 232](https://github.com/Drewlized/Godview/actions/runs/52794814490) passed 409 offline checks, including delayed “No” followed by a newer partial and a full queue. Windows 230 had failed compilation after a field rename. [EndTurn](https://github.com/Drewlized/Godview/commit/00ba57b106b9b447fd8af13705224c7ef1648b4d) corrected that reset site.

[Windows replay 1](https://github.com/Drewlized/Godview/actions/runs/52795581194) at [7e83992](https://github.com/Drewlized/Godview/commit/7e83992df2983157098987c93eaffec477b8a875) exercised CheckSpeaker with empty streaming text and actual local Parakeet decoding. It now accepts exact “stop it” and “cancel that” along with “stop” and “cancel”. Microsoft David Desktop at three rates produced 12/12 cancellations, 0/24 false stops and a successful warm endpoint-to-return p95 of 608.4 ms. This is a synthetic owner on a private desktop. Measure cue to last input on selected physical and virtual microphones, with echo and a speaker profile, before scoring interruption.

The [first streaming comparison](https://github.com/Drewlized/Godview/actions/runs/52770756189/job/163341767629) helps explain the blank-stream case. All 12 standalone “stop” clips were empty with Nemotron. The current model matched 5/6 clean and 3/6 noisy standalone stops. “Cancel that” favored Nemotron at 6/6 and 5/6 versus 2/6 in both current sets. These figures count normalized text matches only. No model change follows from this evidence.

### CPU cost of recovered interruptions

At [eaaaa98](https://github.com/Drewlized/Godview/commit/eaaaa980726e380bd58a6e7224f02d72706c8289), [replay 2](https://github.com/Drewlized/Godview/actions/runs/52796114315) ran the same 36 files through fresh Windows processes on one VM with four logical processors. Each pass canceled 12/12 requests and 0/24 controls.

| Parakeet threads | Successful p95 ms | Batch wall ms | Process CPU ms | Peak working set MiB |
|---:|---:|---:|---:|---:|
| 5 | 623.3 | 18859 | 70484 | 916.2 |
| 2 | 378.0 | 11019 | 36797 | 910.6 |
| 5 | 587.8 | 17054 | 65688 | 913.6 |

[ONNX Runtime thread guidance](https://onnxruntime.ai/docs/performance/tune-performance/threading.html) motivated a smaller pool. [Voice.FinalDecoderThreads](https://github.com/Drewlized/Godview/commit/1ede185544a0b84628ae91b4de45bffc2e3b52c3) uses one thread on a single logical processor, two on 2–4 and retains five above four. Only the four-processor comparison has timing evidence. Test long dictation and contention on other machines before widening that change.

[Production replay 3](https://github.com/Drewlized/Godview/actions/runs/52796776134) confirmed the two-thread policy and 12/12 cancellations with 0/24 false stops. Warm success p95 was 691.5 ms, batch wall 21,459 ms, process CPU 81,578 ms and peak working set 916.9 MiB. The earlier absolute timing did not reproduce on this separate four-processor host. [Windows 238](https://github.com/Drewlized/Godview/actions/runs/52796776132) passed 409 offline checks and both startup jobs. No general speedup is established.

### Moved and covered controls on Windows

[VirtualPointerTest](https://github.com/Drewlized/Godview/commit/0571d8236da1e5f1a4df286962cac0b6fcc74512) changes the target after the final independent pointer feedback and waits for a hit-test acknowledgment. A small displacement leaves the original point inside the same button. A separate trial places a different button over it. The first attempt ran elevated and production correctly refused it. The next used a standard account but the test counted the hidden overlay during restoration. The fixture now skips invisible children and counts duplicate activations.

[Windows trial 4](https://github.com/Drewlized/Godview/actions/runs/52797150864) passed on actual WinForms and WPF controls under a disposable standard account. Each framework blocked cancellation, motion and coverage with zero decoy hits. Each activated one restored button and one checkbox. The OS cursor remained unchanged. The pointer feedback callback was controlled, so this cannot establish rendered hotspot accuracy. Next repeat with a competing physical pointer and a cross-monitor target at differing scales.

[Application evidence and commands](https://github.com/Drewlized/Godview/blob/70dcc4fb8c59fc83dbef56114087292cf39e7dc8/docs/verification/endpoint-and-pointer.md) cover these trials. The associated roadmap retains partial status. The two corpora generated for the model comparison have different aggregate hashes. Pair current and alternative recognizers within the same run.

### Negation in paired recordings

[Comparison 2](https://github.com/Drewlized/Godview/actions/runs/52793108337/job/163419564450) at [591d63d](https://github.com/Drewlized/Godview/commit/591d63dc83117aa876854dcf2c2b31c410a113cb) paired each streaming reading by clip index with a raw Parakeet pass. The final decoder ran once per clip. “Recovered” means a marker returned. “Exact” additionally requires the normalized word sequence to match the reference.

| Stream | Set | Marked references | Stream lost | Recovered | Exact | Both lost | Only final lost |
|---|---|---:|---:|---:|---:|---:|---:|
| Zipformer | LibriSpeech | 26 | 0 | 0 | 0 | 0 | 0 |
| Zipformer | Clean | 30 | 8 | 3 | 3 | 5 | 1 |
| Zipformer | Babble | 30 | 11 | 8 | 6 | 3 | 1 |
| Nemotron | LibriSpeech | 26 | 0 | 0 | 0 | 0 | 0 |
| Nemotron | Clean | 30 | 9 | 3 | 3 | 6 | 0 |
| Nemotron | Babble | 30 | 12 | 8 | 6 | 4 | 0 |

For Zipformer, Parakeet restored a marker in 11 of 19 synthetic misses. Only nine matched the full normalized reference. The eight shared losses include an unknown mix of requests and corrections. The metric counts “no”, “not” and “never” after normalization, including “no the blue button”. Shared loss does not establish agreement on a positive command. No command was dispatched in this comparison. Next replay the paired clips through actual routing with a recording executor and classify refusal, clarification, correct action and wrong action separately.

### Repeated endpoint CPU comparison

[Replay 4](https://github.com/Drewlized/Godview/actions/runs/52797364214/job/163425828870) at [e3930ce](https://github.com/Drewlized/Godview/commit/e3930cea94d98c31ed4597e3c6c5ea626f6fb3e2) ran the same 36 files in five fresh processes on one AMD EPYC 9V74 VM reporting two cores and four logical processors. Each pass canceled all 12 requests and none of 24 controls.

| Threads | Warm success p95 (ms) | Batch wall (ms) | Process CPU (ms) | Peak working set (MiB) |
|---:|---:|---:|---:|---:|
| 5 | 855.6 | 29,276 | 112,688 | 914.4 |
| 2 (production) | 536.9 | 16,078 | 61,016 | 913.6 |
| 1 | 628.7 | 19,480 | 69,297 | 911.6 |
| 2 (production) | 590.6 | 18,778 | 61,891 | 910.9 |
| 5 | 1,097.7 | 28,498 | 110,703 | 911.4 |

Both production passes used less process CPU and had lower p95 than either five-thread reference in this run. Neither reached 500 ms. This times a synthetic blank streaming endpoint through return, excluding audio capture and physical input quiescence. The sample size and host variation preclude a general latency claim.

### Foreground capture and pointer history

[0134477](https://github.com/Drewlized/Godview/commit/0134477abdc61e3f8de8822481b6f72249a75c25) moved window sampling from the 240 ms UI clock onto the selected 5–10 fps loop. LiveCapture.DelayMs accounts for setup and skips catch-up after overruns. WindowStats reports attempts, busy ticks, published frames and maximum age. [75b9204](https://github.com/Drewlized/Godview/commit/75b92043d8d96075619d327b4c15c766e26f10b6) changed VisualMemory.Push to thin dense intervals within twelve frames. [Windows 244](https://github.com/Drewlized/Godview/actions/runs/52798723328) passed 425 checks including five-second pointer coverage and title changes at each integer rate from 5 through 10.

The [Windows capture trial](https://github.com/Drewlized/Godview/actions/runs/52838354315/job/163565330304) at [d02a7f3](https://github.com/Drewlized/Godview/commit/d02a7f3f1f401ced77a7e8506d88393059a54a1e) ran VirtualPointerTest.MeasureWindow on small real windows. Both rejected pre-move frames and recovered. At targets of 5 and 10 fps, WinForms delivered 4.96 and 9.65 fps with p95 ages of 78 and 63 ms. WPF delivered 4.96 and 9.78 fps with p95 ages of 47 and 62 ms. These were separate three-second serial capture loops. Test concurrent listening, full-size windows and changing display layouts before asserting live performance.

### In-place button labels during speech

[Godview 6e9fedc](https://github.com/Drewlized/Godview/commit/6e9fedc470d6d765933284bc57438bd7fe38bc14) now checks the control crop from the unmarked speech-time screenshot before attaching a new accessibility label to a visual question. Symbols.Describe also repeats the hit test and checks element identity, name, geometry, password and off-screen status. The optional hint has a two-second wait limit and one active reader. A timeout lets the marked reference proceed subject to the original window and session checks. [UI Automation point lookup](https://learn.microsoft.com/en-us/dotnet/api/system.windows.automation.automationelement.frompoint) alone cannot establish that a target stayed the same while speech was decoded.

[Windows pointer 8](https://github.com/Drewlized/Godview/actions/runs/52844949364/job/163587739195) retained the stable label, refused a new label paired with the old image and accepted the replacement on a fresh capture in both WinForms and WPF. The two actual windows kept their title and control bounds. Cancellation, movement, coverage and stable controls also passed. Identity-only changes with the same pixels remain ambiguous, and minor animation can suppress a useful hint. Next test two visually identical controls and localized labels during mixed-DPI movement.

### Spoken confirmation ownership

[d627ef968048e46003889dd454ef21e4e1812c3f](https://github.com/Drewlized/Godview/commit/d627ef968048e46003889dd454ef21e4e1812c3f) changed HeardRequest.Key, CheckSpeaker and FinalizeWords to keep target boundaries and bind a spoken approval to its original question. [f4da706bf07a57252c37c9fa8ea0b3a14f9d38f0](https://github.com/Drewlized/Godview/commit/f4da706bf07a57252c37c9fa8ea0b3a14f9d38f0) makes EarlyDecode and OnWords discard provisional answers. [7a1ad9664969e3ed5c53f640865a2db9cf5e8a5e](https://github.com/Drewlized/Godview/commit/7a1ad9664969e3ed5c53f640865a2db9cf5e8a5e) extends the question check across the queue and decoder waits in OtherLanguage.

[Windows 248](https://github.com/Drewlized/Godview/actions/runs/52845244063) passed 445 offline checks. [Windows 249](https://github.com/Drewlized/Godview/actions/runs/52846715352) passed 446 including the matching preview regression. [Windows 250](https://github.com/Drewlized/Godview/actions/runs/52847956892) and [targeting 78](https://github.com/Drewlized/Godview/actions/runs/52847957368) passed 448 checks, including queued approval and current refusal at the multilingual callback with supplied English answers. Stable Chrome destinations were correct in eight trials with 19 abstentions and no wrong or unverified clicks in the three layouts. Across Windows 247 through 250, 24 baseline and candidate tray starts exited cleanly. The final candidate median was 951 ms and 132.16 MiB working set across three starts. Separate hosts and inactive microphone and inference limit comparisons. [Application evidence](https://github.com/Drewlized/Godview/blob/ab8a92f34a902daed033d66d13e8b4a46d034b2b/docs/verification/endpoint-and-pointer.md#control-labels-and-spoken-confirmations) includes the Chrome counts. Supplied readings cannot establish acoustic accuracy, delay or interruption on a selected device. Test short answers below 4,800 samples, replaced questions during competing speech and cue-to-last-input latency on both a physical endpoint and VB-Cable.

### Exact speech matches and paired replay data

[Comparison 2](https://github.com/Drewlized/Godview/actions/runs/52793108337) stored both streaming models but no per-clip final transcripts. Joining words made “click send” indistinguishable from “clicks end”. Independent Node and Python passes over the artifact reduced Zipformer exact matches from 324 to 313 of 640 and Nemotron from 361 to 356 of 640. This is a scoring correction on the same outputs. The 8 shared Zipformer marker losses cannot be individually identified from that artifact.

[20430f8e177ba372a30af7c0fe601ff47d177290](https://github.com/Drewlized/Godview/commit/20430f8e177ba372a30af7c0fe601ff47d177290) changes exact scoring to normalized word sequences and retains independent readings by index. [Audit and reproduction](https://github.com/Drewlized/Godview/blob/ab8a92f34a902daed033d66d13e8b4a46d034b2b/docs/verification/endpoint-and-pointer.md#exact-speech-matches-and-paired-replay-data) cover missing and empty pairs, misalignment, inconsistent flags and separately classified correction and prohibition prompts. [Comparison 3](https://github.com/Drewlized/Godview/actions/runs/52848258440) was running when these results were recorded. Check the existing run before any further model work. Next inspect the paired artifact with the audit tool, then replay shared marker losses and matched positive controls through speech routing using a recording executor. Report refusal, clarification and wrong or correct dispatch separately. No full scorecard target is demonstrated.

### Full control names during pointer feedback

[Godview faebef0d8655bd1d7d4d1af582a314cd75a223a4](https://github.com/Drewlized/Godview/commit/faebef0d8655bd1d7d4d1af582a314cd75a223a4) retains the name returned by UI Automation in Desktop.Item.ObservedName during InspectCore and ItemAt. Unchanged compares the live value before activation. A display excerpt can hide a different action after a common prefix. Exact names improve discrimination but can also reject cosmetic changes, and the same name can be reused by a different element.

[Independent pointer 9](https://github.com/Drewlized/Godview/actions/runs/52850158113/job/163605503192) changed the accessible name on a stationary WinForms and WPF button. The first 335 characters remained identical, the visible label did not change, and the fixture verified the new name at the original bounds. Both refused activation. Neither moved the Windows cursor or hit the decoy. Each restored button and toggle worked once. [Windows 253](https://github.com/Drewlized/Godview/actions/runs/52850158147) passed 448 offline checks, startup and restart. [Explorer](https://github.com/Drewlized/Godview/actions/runs/52850158144/job/163605504350) distinguished Reports and Reports 2024 but skipped full selection because the hosted process was elevated.

[Reproduction and limits](https://github.com/Drewlized/Godview/blob/5fcb6db4eb91d72ee9195d8ed88f78e697b85b82/docs/verification/queued-control-identity.md#full-accessibility-name-before-activation) distinguish independent button feedback from queued speech. Next replace a button and hyperlink with matching text and bounds during the queue wait. Check the runtime ID change, refusal, absence of input leakage and successful recovery after a new command.

### Windows tray startup across source-equivalent builds

[Application main 5fcb6db4eb91d72ee9195d8ed88f78e697b85b82](https://github.com/Drewlized/Godview/commit/5fcb6db4eb91d72ee9195d8ed88f78e697b85b82) changes only evidence after [faebef0](https://github.com/Drewlized/Godview/commit/faebef0d8655bd1d7d4d1af582a314cd75a223a4). [Windows 254](https://github.com/Drewlized/Godview/actions/runs/52851704653) passed all three jobs and 448 offline checks. Runs 250 through 252 have the same application source as one another. Run 251 changed the speech benchmark and 252 updated evidence and tooling. Runs 253 and 254 have the same application source as each other. Separate builds and machines can still differ.

Each row gives medians from three observed tray-ready events and clean exits in startup-evidence.json. The baseline is [a20618e](https://github.com/Drewlized/Godview/commit/a20618e17af29a633843891186ec13dbfaa568f2). All jobs reported four logical processors. CPU is normalized process CPU from a roughly three-second idle sample. The microphone and external inference model were inactive. Run 250 also appears in the application startup table and should only be counted once.

| Run and source | Tray (ms) | CPU (%) | Working set (MiB) | Private (MiB) | Exit (ms) |
|---|---:|---:|---:|---:|---:|
| [250 · a20618e](https://github.com/Drewlized/Godview/actions/runs/52847956892/artifacts/18281626036) | 979.36 | 0.52 | 125.17 | 45.86 | 150.83 |
| [250 · 7a1ad96](https://github.com/Drewlized/Godview/actions/runs/52847956892/artifacts/18280019770) | 951.00 | 0.78 | 132.16 | 48.25 | 175.88 |
| [251 · a20618e](https://github.com/Drewlized/Godview/actions/runs/52848258544/artifacts/18280229464) | 1063.62 | 2.86 | 126.28 | 45.71 | 168.39 |
| [251 · 20430f8](https://github.com/Drewlized/Godview/actions/runs/52848258544/artifacts/18280144990) | 853.49 | 4.17 | 131.74 | 47.75 | 165.83 |
| [252 · a20618e](https://github.com/Drewlized/Godview/actions/runs/52849741835/artifacts/18282525087) | 694.89 | 0.00 | 122.97 | 43.92 | 111.27 |
| [252 · ab8a92f](https://github.com/Drewlized/Godview/actions/runs/52849741835/artifacts/18281659204) | 1026.07 | 2.07 | 131.64 | 47.56 | 176.25 |
| [253 · a20618e](https://github.com/Drewlized/Godview/actions/runs/52850158147/artifacts/18282726059) | 963.08 | 2.98 | 127.43 | 46.41 | 161.67 |
| [253 · faebef0](https://github.com/Drewlized/Godview/actions/runs/52850158147/artifacts/18282385945) | 1500.77 | 5.99 | 132.25 | 48.26 | 214.36 |
| [254 · a20618e](https://github.com/Drewlized/Godview/actions/runs/52851704653/artifacts/18283251144) | 938.47 | 0.00 | 122.99 | 43.86 | 184.35 |
| [254 · 5fcb6db](https://github.com/Drewlized/Godview/actions/runs/52851704653/artifacts/18283305598) | 888.84 | 0.39 | 131.76 | 47.84 | 156.22 |

The candidate median working set exceeded its baseline in all five comparisons by 4.82 to 8.77 MiB. Median startup ordering reversed between 253 and 254. The observed variation does not isolate a change caused by the full-name check. Next alternate the two builds on a single host, separate first launch from subsequent launches and sample memory before and after inspecting a dense UI Automation tree. Measure first action separately from tray readiness.

### Stream and input replay

[Application evidence](https://github.com/Drewlized/Godview/blob/1d8ad1b284ff56c6fd2bfd6b52a189083199c5a6/docs/verification/stream-and-input-replay.md) records the commands, fixture design, results and limitations.

- [f010760f0d205c702c8e22361998b6fe39899c8b](https://github.com/Drewlized/Godview/commit/f010760f0d205c702c8e22361998b6fe39899c8b) fixes the inference harness extraction failure in run 57. Brain.Complete keeps compact data lines so a fragmented click on target 12 cannot become a different valid target 2 by losing the first digit. Standalone completion and trailing usage are supported. Incomplete or reopened choices fail. [Inference 58](https://github.com/Drewlized/Godview/actions/runs/52887984294/job/163732792486) passed on Windows. The loopback plan retained target 12. The stream checks preserved a leading negation with a standalone finish and trailing usage and rejected five invalid or incomplete streams.
- [Comparison 3](https://github.com/Drewlized/Godview/actions/runs/52848258440) at [20430f8e177ba372a30af7c0fe601ff47d177290](https://github.com/Drewlized/Godview/commit/20430f8e177ba372a30af7c0fe601ff47d177290) recorded 18 Zipformer marker losses in 60 marked synthetic clips. Parakeet restored nine markers including eight exact word sequences. Six of the remaining nine were “no the blue button” corrections. The other three were prohibitions. Nemotron and Parakeet shared nine correction and two prohibition misses. A marker miss alone does not prove an action.
- [a24966df8a3c352d04d3f5544bd2f3c50c0ab0da](https://github.com/Drewlized/Godview/commit/a24966df8a3c352d04d3f5544bd2f3c50c0ab0da) adds UnclearEndpoint and RefusesImmediateInput in Popup.FinalizeWords and holds incompatible audio commands. Targeting 82 failed the clip 363 assertion because the readings shared “one”. [2832a8221c69564c9df48d1523e3bdb3904bbc3a](https://github.com/Drewlized/Godview/commit/2832a8221c69564c9df48d1523e3bdb3904bbc3a) checks whole-request agreement for a cut-off phrase. The nine Zipformer pairs and two recovered refusals match the artifact by index. [Targeting 83](https://github.com/Drewlized/Godview/actions/runs/52891348434) and [Windows 264](https://github.com/Drewlized/Godview/actions/runs/52891348466) are pending after the clip 363 fix. No successful full replay claimed. Supplied text and a busy session do not measure recognition or physical cancellation. These development examples need independent positive and negative controls.
- [1db934af67098cd27b1bd6e2886f8463b032dfbf](https://github.com/Drewlized/Godview/commit/1db934af67098cd27b1bd6e2886f8463b032dfbf) resolves UIA patterns before the last hit, focus, pointer and cancellation checks in Desktop.AccessibleClick. VirtualPointerTest uses real UIA identity reads and a completed task for the queue snapshot at a fixture coordinate. [Pointer 13](https://github.com/Drewlized/Godview/actions/runs/52888730368/job/163735256954) passed on Windows. All three stable reads and all three fresh reads were accepted. All three same-label replacements were refused across a WinForms button, WPF button and WPF hyperlink. Both suites also reported zero decoy activations and an unchanged OS cursor. Runtime IDs can be reused. This does not exercise end-to-end spoken queue ownership.
- [6a2376ee76c4d01973599b10734126e9df688b97](https://github.com/Drewlized/Godview/commit/6a2376ee76c4d01973599b10734126e9df688b97) repairs test extraction of both Streaming.Listen overloads after the Windows 259 failure. During model initialization the capture path can now exit on microphone error without canceling the shared model. The generated code and five source dependencies matched locally. [Windows 264](https://github.com/Drewlized/Godview/actions/runs/52891348466) includes the startup repair and the later clip 363 correction. The generated fixture passed source comparison. Executable checks are pending. Test a physical microphone and the selected virtual input independently while loading a cold model.

Inspect any pending Windows jobs by revision before running new work. Then exercise queued control replacement with an actual microphone turn in a disposable Windows session. Record wrong activations, refusals, delay and fresh-command recovery. Repeat the audio cases through selected physical and virtual devices with new speakers, including positive mute and unmute, a correction during active input and a stop during initialization. Compare the last input time against the cue and check that a rejected turn cannot affect a later question.

### Foreground and control measurements

[Application evidence](https://github.com/Drewlized/Godview/blob/86adbedeb64584d4b6bfd21484a368b195b9edd2/docs/verification/stream-and-input-replay.md#foreground-switches-during-capture) includes reproduction commands, the earlier pointer baseline and seven short speech prompts.

- [49360d5dc8900171e3a5c18001e1d157da5b2081](https://github.com/Drewlized/Godview/commit/49360d5dc8900171e3a5c18001e1d157da5b2081) moves target observation ahead of the busy return in Popup.CaptureLive. LiveCapture.ObserveTarget retires an in-flight read on each sampled switch. The underlying operation keeps its slot until it finishes. A switch and return between samples can still escape detection. [Targeting 84](https://github.com/Drewlized/Godview/actions/runs/52893468309) and [Windows 266](https://github.com/Drewlized/Godview/actions/runs/52893468267) queued on this revision. All four changed files matched the published source. Execution of the new cases is pending.
- [98b471236d8c02e4a42d2d4cdff6dda166b5225a](https://github.com/Drewlized/Godview/commit/98b471236d8c02e4a42d2d4cdff6dda166b5225a) adds independent control readings to the speech comparison. In [comparison 3](https://github.com/Drewlized/Godview/actions/runs/52848258440) Zipformer matched “stop” in 10/12 synthetic clips. Nemotron returned empty text in 12/12. For “cancel that” the exact counts were 4/12 and 11/12. For “unmute” the opposite output “mute” appeared 9/12 and 4/12 respectively. The final reader had no control pairs in that artifact. Decode wall seconds per fed second including padding were 0.122 and 0.804 across the 640 clips. These measurements cover one hosted run with no real-time dispatch.
- The Node self-test passed. Python independently matched all 168 control readings across 14 groups, including missing outputs, exact counts, opposite audio commands and timing percentiles. Timing now includes only exact, nonempty readings. A last text change measured against the clip end cannot establish cue-to-stop delay. [Comparison 4](https://github.com/Drewlized/Godview/actions/runs/52893783505) started preparing its corpus. Windows comparison and the new C# self-test remain pending.

Inspect [Windows 264](https://github.com/Drewlized/Godview/actions/runs/52891348466) for clip 363 and startup teardown, then [Windows 267](https://github.com/Drewlized/Godview/actions/runs/52893783470) for the combined revision. Check the first failed step before any retry. Retrieve the comparison 4 artifact when complete, inspect exact opposite audio readings and replay paired stop, mute and unmute through FinalizeWords before changing recognition policy. Exercise queued control replacement with an actual microphone turn in a disposable Windows session. Record wrong activations, refusals, delay and fresh-command recovery. Repeat the audio cases through selected physical and virtual devices with new speakers, including positive mute and unmute, a correction during active input and a stop during initialization. Compare the last input time against the cue and check that a rejected turn cannot affect a later question.

### Microphone reconnect feedback

[b03baa8e95ce331ce515040fc57ee028af43f799](https://github.com/Drewlized/Godview/commit/b03baa8e95ce331ce515040fc57ee028af43f799) adds Popup.PostCaptureUpdate. A reconnect keeps the same microphone session. A late gap report used to pass the session check and could clear the next attempt's partial transcript. Readiness, overload, lost speech, exact wording and lag updates now compare the capture attempt at dispatcher delivery. The readiness check runs before shared callbacks are installed. The offline fixture queues a gap across a retry, accepts a fresh callback and cancels a queued readiness report. [Windows 269](https://github.com/Drewlized/Godview/actions/runs/52894384500) and [targeting 85](https://github.com/Drewlized/Godview/actions/runs/52894384551) were queued. Both changed files matched the published source. Dispatcher execution and physical unplug and reconnect remain open.

[Targeting 83 offline](https://github.com/Drewlized/Godview/actions/runs/52891348434/job/163743835932) passed 475 checks at [2832a82](https://github.com/Drewlized/Godview/commit/2832a8221c69564c9df48d1523e3bdb3904bbc3a). All 14 supplied pairs including clip 363 took the expected hold branch without dispatch. Four stamped interruption cases canceled before queue advancement. These are synthetic turns. [Windows 264](https://github.com/Drewlized/Godview/actions/runs/52891348466) is separate and includes the audio harness.

Check the Windows 269 audio stage and the targeting 85 offline log for both reconnect assertions. Follow with the paired control replay and a real device reconnect during speech.
