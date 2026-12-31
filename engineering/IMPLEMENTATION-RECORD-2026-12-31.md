# Implementation record · 2026-12-31

## Control replay and speech retries

[Application evidence](https://github.com/Drewlized/Godview/blob/c143794ff14de6262d652b202135bd6e1e333668/docs/verification/controls-and-retries.md) records reproduction steps, raw counts and limits. [Earlier Windows checks](https://github.com/Drewlized/Godview/blob/c143794ff14de6262d652b202135bd6e1e333668/docs/verification/stream-and-input-replay.md) now include successful startup retirement, target switches and dispatcher reconnect results.

### Settings on Windows

[Windows 274](https://github.com/Drewlized/Godview/actions/runs/52907459773) at [213653ce01e9ae6661c7509b6ed95c0386113685](https://github.com/Drewlized/Godview/commit/213653ce01e9ae6661c7509b6ed95c0386113685) exposed outdated field access in two test paths and the renamed application executable in the startup comparison. [32f1058a8e4f821bc5601e383f17f36a6aaafead](https://github.com/Drewlized/Godview/commit/32f1058a8e4f821bc5601e383f17f36a6aaafead) reads both real settings properties in isolated profiles, exercises Voice.Loudness through Metered.Read and selects the old executable only for the pinned baseline. [Windows 275](https://github.com/Drewlized/Godview/actions/runs/52933005998) passed candidate and baseline startup, WPF device selection and recovery, persistence and fake audio callbacks. The queued second sample changed from −12000 to −6000 at 50 percent. No hardware was opened by that test.

### Recognition and interruption

[Speech comparison 4](https://github.com/Drewlized/Godview/actions/runs/52893783505) at [98b471236d8c02e4a42d2d4cdff6dda166b5225a](https://github.com/Drewlized/Godview/commit/98b471236d8c02e4a42d2d4cdff6dda166b5225a) completed. The Node scorer and independent Python checks agreed on 168 synthetic control readings across the two live models. The shared final recovered all eight Zipformer and three Nemotron substitutions of “mute” for “unmute”. Isolated “stop” was empty on 12/12 Nemotron clips despite lower babble word error (16.28% versus Zipformer 28.83%). Decode wall seconds per fed second on babble were 0.951 and 0.134 respectively. This does not justify switching the default. Compare the [speech tutorial](tutorials/speech/README.md) and [original model notes](../archive/expanded-2026-12-29/pages/220.md).

[813912464db013d32fa714383111ab9be127c6b5](https://github.com/Drewlized/Godview/commit/813912464db013d32fa714383111ab9be127c6b5) preserves the full correction and gates the unverified retry separately. Popup.FallbackAgrees rejects opposite bare controls even when their spelling is close. [Windows 276](https://github.com/Drewlized/Godview/actions/runs/52933172395) passed 482 offline checks including three held raw pairs and two matching controls.

[b503e9903199f294b98ab57a8e3a0420629e5469](https://github.com/Drewlized/Godview/commit/b503e9903199f294b98ab57a8e3a0420629e5469) keeps input suspended after a multiword stop while the live decoder revises it. [Windows 278](https://github.com/Drewlized/Godview/actions/runs/52933731516) passed 492 offline checks. In [targeting 91](https://github.com/Drewlized/Godview/actions/runs/52933731534/job/163882613245) six stamped final callbacks took 0.642–2.594 ms to drain the synthetic queue. Recognition time and physical cessation were excluded.

### Visual grounding

[fc95b45fcba24af07c9237199ac7b4ac31df383e](https://github.com/Drewlized/Godview/commit/fc95b45fcba24af07c9237199ac7b4ac31df383e) retains verified accessible names on wider controls without classifying an entire row as an icon. [Pointer 16](https://github.com/Drewlized/Godview/actions/runs/52933444526) passed two 330-pixel button tests, each with a text change in the same rectangle, stale refusal, cancellation and recovery. The three same-label replacements were also refused. The [original grounding notes](../archive/expanded-2026-12-29/pages/029.md) motivated comparing just the control region.

[5504bfb248446f21d510d8843f30797ffb8b000d](https://github.com/Drewlized/Godview/commit/5504bfb248446f21d510d8843f30797ffb8b000d) compares channels in locked bitmap rows for 24-bit RGB and 32-bit ARGB. [Pointer 17](https://github.com/Drewlized/Godview/actions/runs/52934021194) passed. 330 × 45 equal crops on Windows, 31 paired samples per format and fixture. Median row comparison 4.6–8.0 µs versus 4154.6–10412.5 µs scalar. This excludes capture, UI Automation and dispatch. [Windows 279](https://github.com/Drewlized/Godview/actions/runs/52934021074) passed all three jobs including 492 offline checks.


### Next action

Use the selected microphone and VB-Cable separately to interrupt a queued click as its control changes. Record cue-to-last-input time, audio cessation, activation count, abstention and fresh-command recovery on mixed-DPI displays. Repeat with a benign media request. Collect at least 20 integrated trials per scorecard dimension. No acceptance boxes changed.

## Focus changes and blank endpoints

### Action primitives

[3f9c194ef26ed91d8fac44d2aea503483add40f9](https://github.com/Drewlized/Godview/commit/3f9c194ef26ed91d8fac44d2aea503483add40f9) checks focus and draft contents after application callbacks. Desktop.Execute and InsertFocused now use both UI Automation identity and [Windows thread focus](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getguithreadinfo). Native handles alone cannot separate WPF fields in one window. A focus switch after validation is still possible.

[Windows pointer 18](https://github.com/Drewlized/Godview/actions/runs/52935040957) blocked redirected input twice per window, preserved the user's draft, canceled a write and delivered exactly the expected text on retry in both frameworks. [Reproduction and limits](https://github.com/Drewlized/Godview/blob/83572ee47f16a716bc2dc6cfcee69277e42bcd1b/docs/verification/controls-and-retries.md#keyboard-focus-at-dispatch) include Windows 281 and Chrome and Explorer tab runs. Next use a temporary Windows 11 Notepad document to test the RichEditD2DPT route and selection changes.

### Barge-in and fault injection

[d6fcf4cfd6a7161d59c6c773281f25056dfaab63](https://github.com/Drewlized/Godview/commit/d6fcf4cfd6a7161d59c6c773281f25056dfaab63) shares explicit verbs from StopRequest.Whole with Popup.OnWords. Twelve noisy revisions kept input blocked and canceled before queue advance. Seven non-interruptions stayed outside the grammar. Windows callback times omit recognition and native completion.

[a641949b3beef29e1a81282798abdfe515e9a499](https://github.com/Drewlized/Godview/commit/a641949b3beef29e1a81282798abdfe515e9a499) tests CheckSpeaker on paired final readings. Twelve of 17 empty Nemotron readings led to cancellation in text replay with the independent final, including three “Wait stop.” readings. The remaining five left work running. None added a new action. The tests used zeroed sample buffers, bypassed the speaker filter and measured no microphone latency. On clips 301, 302 and 307 Zipformer heard STOP. Neither alternative supplied a clear interruption for clips 293 and 315. Pair those five with new negative controls before evaluating any fallback decoder. See the [test method and missing cases](https://github.com/Drewlized/Godview/blob/83572ee47f16a716bc2dc6cfcee69277e42bcd1b/docs/verification/controls-and-retries.md#task-verbs-and-blank-endpoints). The [offline analyzer](https://github.com/Drewlized/Godview/blob/83572ee47f16a716bc2dc6cfcee69277e42bcd1b/tools/paired-speech.cjs) checks duration consistency and lists the paired interruption gaps separately. A final transcript match alone gives no action credit.

Next measure these phrases on held-out speech with output active, comparing the named physical input and virtual cable at fixed gain. Retain missed stops in the denominator and measure from cue to last input and audio. Scorecard and phase completion remain unchanged.

## Paired audio and pointer questions

### Speech input

[0e488253744283134ee131ab16df0c41aeb5a6b7](https://github.com/Drewlized/Godview/commit/0e488253744283134ee131ab16df0c41aeb5a6b7) ran the [matched comparison](https://github.com/Drewlized/Godview/blob/fe8464d182ee2bec8430c9cef1de84a526c9ed82/docs/verification/interruptions-and-pointed-questions.md#matched-audio) on Windows. It follows the [speech tutorial](tutorials/speech/README.md) and [original audio requirements](../archive/expanded-2026-12-29/pages/031.md). Zipformer recognized 21 of 36 interruptions. Parakeet recognized 28, or 30 with 160 ms of leading silence and 320 ms of trailing silence. The padded version lost two previous successes and raised median decoder time from 713.46 to 1001.23 ms. No variant classified any of the 32 negative controls as an interruption. These controls used one synthetic voice at two rates. No runtime or model change was accepted.

On the five original gaps Zipformer covered 301, 302 and 307. Padding covered 302 and 315. All missed 293. Neither original decoder recognized 319 in the wider set. These are grammar classifications only. Preserve the default and measure end-to-end effects before trying any combined policy. The [replay procedure](https://github.com/Drewlized/Godview/blob/fe8464d182ee2bec8430c9cef1de84a526c9ed82/docs/verification/interruptions-and-pointed-questions.md#reproduction) links both artifacts and the analyzer.

[0fc60cd073ee86dae12ccfc3e18be9c6013d74f0](https://github.com/Drewlized/Godview/commit/0fc60cd073ee86dae12ccfc3e18be9c6013d74f0) changes Streaming.Feed.ForegroundWords and Popup.CheckSpeaker. Late revisions within the candidate window supersede premature stop guesses. Three matched negations released the hold. Four mismatches, questions or expanded requests stopped work. [Windows 286](https://github.com/Drewlized/Godview/actions/runs/52982601179) passed 550 offline checks.

### Visual questions and cancellation

[3b0828800aec34b4a0e1a2aad3a8c0bea97ff6b9](https://github.com/Drewlized/Godview/commit/3b0828800aec34b4a0e1a2aad3a8c0bea97ff6b9) runs the marked-image and local accessibility paths together. [WinForms and WPF](https://github.com/Drewlized/Godview/blob/fe8464d182ee2bec8430c9cef1de84a526c9ed82/docs/verification/interruptions-and-pointed-questions.md#pointed-questions) produced a current label and withheld changed labels on old pixels. One local preparation per fixture took 39.40 and 50.51 ms. The 350 ms limit covers optional evidence only. See Microsoft's [UI Automation threading guidance](https://learn.microsoft.com/en-us/dotnet/framework/ui-automation/ui-automation-threading-issues) and [Task.WaitAsync](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync).

[d6dc8bb627d75bdbdfbea7b943f0b8f3d75b8f0c](https://github.com/Drewlized/Godview/commit/d6dc8bb627d75bdbdfbea7b943f0b8f3d75b8f0c) binds pending requests to the provider choice before model admission. [e748621bd5fe7e14579942e532c62cba7b7d39fd](https://github.com/Drewlized/Godview/commit/e748621bd5fe7e14579942e532c62cba7b7d39fd) quotes UIA names and places the offline cutoff after mock provider tests. [Windows 289](https://github.com/Drewlized/Godview/actions/runs/52983658839) passed 563 offline checks including the actual provider switch assertions. [Pointer 20](https://github.com/Drewlized/Godview/actions/runs/52983658805) passed WinForms and WPF again after label encoding. [Scope and evidence](https://github.com/Drewlized/Godview/blob/fe8464d182ee2bec8430c9cef1de84a526c9ed82/docs/verification/interruptions-and-pointed-questions.md#provider-changes).

### Next measurement

Replay held-out speakers and overlapping speech on the chosen microphone and virtual cable separately. Include the two cases no original reader resolved even with padding, 293 and 319. Record cue-to-last-input and cue-to-silence, missed interruptions, false cancellations and recovery after a changed target. Repeat pointer questions on mixed-DPI monitors during a cold model load. No integrated score awarded.

## Canceling pending provider requests

[006f15b481173bbcb11662692e038661c879bfd9](https://github.com/Drewlized/Godview/commit/006f15b481173bbcb11662692e038661c879bfd9) extends the earlier provider selection checks. Brain.Generate links the caller and selection lifetimes before model admission. Brain.Use swaps choices, and ProviderChoice.Retire closes admission and awaits [CancelAsync](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtokensource.cancelasync?view=net-10.0) before disposal. This avoids waiting for a cold model simply to reject a superseded question. The existing selection checks also protect result delivery. Popup.ShowTimeout distinguishes a changed provider from a timeout.

[Targeting 97](https://github.com/Drewlized/Godview/actions/runs/52984988804/job/164053177024) and [Windows 291](https://github.com/Drewlized/Godview/actions/runs/52984988841/job/164053177265) each passed 569 offline checks. [Inference 63](https://github.com/Drewlized/Godview/actions/runs/52984988752/job/164053176390) reported 43 P0-16 checks, 46 message and timing checks, three percentile checks and 34 passing load tests.

For the provider switch and the switch back to the original choice, client cancellation took 0.86 and 0.19 ms in Targeting, then 1.42 and 0.30 ms in Windows validation. The simulated HTTP request stalled before headers canceled in 5.69 and 15.79 ms respectively. Each value is one elapsed time from the first switch to observation of cancellation on the test dispatcher.

See [fixture design and reproduction](https://github.com/Drewlized/Godview/blob/7c06b0f0ce6eb2dec6f80eb4df3a84451a61b126/docs/verification/interruptions-and-pointed-questions.md#cancel-pending-provider-work). The HTTP handler is synthetic. A client cancellation does not establish when remote computation ended. No integrated score changes. Next interrupt an actual stream after one spoken sentence, measure stale audio and caption delivery and verify a fresh request works on the newly selected model. Keep physical speech trials and mixed-DPI checks open.

### Windows speech playback during cancellation

[b56c62c6dedc6f45f6c87922863ba75c592effcc](https://github.com/Drewlized/Godview/commit/b56c62c6dedc6f45f6c87922863ba75c592effcc) changes Voice.Metered.Read to recheck playback after the meter callback, clear retired samples and return zero before logging those samples as played. Popup.Verify routes Windows system synthesis to a silent player and cancels with an open continuation. [Test scope and procedure](https://github.com/Drewlized/Godview/blob/7c06b0f0ce6eb2dec6f80eb4df3a84451a61b126/docs/verification/interruptions-and-pointed-questions.md#speech-output-interrupted-during-a-read).

[Targeting 98](https://github.com/Drewlized/Godview/actions/runs/52985625108/job/164055299170) and [Windows 292](https://github.com/Drewlized/Godview/actions/runs/52985625110/job/164055299952) each passed 572 offline checks including all three playback assertions. The Chrome jobs recorded eight correct selections, 19 abstentions and zero wrong or unverified selections.

The two cancellation-to-completion samples were 2.54 ms and 2.09 ms respectively. Both interrupted reads returned zero bytes with no remaining nonzero samples. Both subsequent replies played to completion in the silent sink.

These are client cancellation samples under synthetic playback. Test the selected microphone and virtual cable separately during audible output. Record time from the spoken stop to the end of audio and to the last input. Include held-out variants of 293 and 319. Do not count callback measurements toward the integrated score.

### Paired idle intervals

[7c06b0f0ce6eb2dec6f80eb4df3a84451a61b126](https://github.com/Drewlized/Godview/commit/7c06b0f0ce6eb2dec6f80eb4df3a84451a61b126) adds a second three-second process sample to tests/lead/StartupPreview.ps1. It also checks Markdown section references in tools/roadmap.cjs. All 141 evidence file and section links resolved locally. The validator rejected mutations of all 35 section links present before these additions. [Roadmap 94](https://github.com/Drewlized/Godview/actions/runs/52986193336) passed.

Each row comes from three tray launches with clean exits on a disposable four-logical-processor Windows host. CPU is shown in launch order. Tray readiness and working set are medians. All twelve sample durations, CPU percentages, private bytes and working sets were checked against the job logs.

| Windows 293 | Tray ms | CPU % first | CPU % second | Working set MiB |
|---|---:|---|---|---:|
| [Candidate](https://github.com/Drewlized/Godview/actions/runs/52986193397/job/164057226534) | 710.72 | 1.82, 1.168, 1.302 | 0, 0.13, 0.26 | 139.08 → 139.09 |
| [Baseline](https://github.com/Drewlized/Godview/actions/runs/52986193397/job/164057226837) | 1054.51 | 3.772, 0, 0 | 0, 0, 0 | 124.03 → 123.98 |

On the candidate the normalized median CPU reading fell from 1.302% to 0.130% between samples, with a lower second reading on all three launches. This suggests early activity subsided in this run. The fixed reference was `a20618e17af29a633843891186ec13dbfaa568f2`. Within one launch, both samples use the same process. Across jobs the hosts differ. Shutdown now starts after both intervals. [Earlier single intervals](https://github.com/Drewlized/Godview/blob/7c06b0f0ce6eb2dec6f80eb4df3a84451a61b126/docs/verification/interruptions-and-pointed-questions.md#startup-and-shutdown-observations) used a shorter delay. No listening, GPU inference or decode rate was measured. Next alternate builds on one host and trace process CPU while idle and during the first real request.
