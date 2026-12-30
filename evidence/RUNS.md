# Windows evidence · 2026-12-29

[Integration source](https://github.com/Drewlized/Godview/commit/891f4d30df01198ff995c2a65cba5cbddb1741d6) · [Escalation evidence](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/docs/engineering/EXPERT-ESCALATION.md). Job conclusions checked via GitHub. Counts and timings below come from linked handoffs and escalation notes. No reruns or physical measurements by the knowledge maintainer. Hosted Windows hardware, driver versions and missing sample details are unknown.

## Integration · Luna

- [PR 13](https://github.com/Drewlized/Godview/pull/13) open. [Run 52597410192](https://github.com/Drewlized/Godview/actions/runs/52597410192) passed Windows and both restart jobs on [8b823f6a](https://github.com/Drewlized/Godview/commit/8b823f6aa5012067c2b652d4c321a223bf1ff3ef). Reported three cycles, 40/40 updater discovery, unnamed-route refusal, isolated WPF and matched Paint. Snapshot 891f4d30 changed escalation documentation. No workflow returned for that exact head. No physical acceptance, installation or rollback proof.
- [Earlier integrated failure](https://github.com/Drewlized/Godview/actions/runs/52566251992) despite both launch jobs passing. [Later success](https://github.com/Drewlized/Godview/actions/runs/52569481664) after HWND and dispatcher-order fixture repairs. See [PREFS](../knowledge/PREFS.md).
- [PR 4](https://github.com/Drewlized/Godview/pull/4) history · [run 52542656943](https://github.com/Drewlized/Godview/actions/runs/52542656943) failed parakeet-benchmark. Microphone, freeze-holdout, packet-regressions, scorer-regressions and speech-benchmark passed. Do not infer current accuracy or the run SHA from a later PR head.

## Windows fixtures · Astra

| Candidate and workload | Baseline p50 / p95 / p99 ms | Candidate p50 / p95 / p99 ms |
|---|---|---|
| [20](https://github.com/Drewlized/Godview/pull/20) · 100 native commands per variant | 939.2 / 974.0 / 986.2 | 943.5 / 990.4 / 998.4 |
| [19](https://github.com/Drewlized/Godview/pull/19) · separate combined scroll run, 100 sustained commands reported | 907.8 / 938.3 / 946.9 | 920.7 / 946.2 / 954.8 |
| [21](https://github.com/Drewlized/Godview/pull/21) · synthetic 1 MiB image HTTP, ABBA, 100 per arm | 10.101 / 12.900 / 14.018 | 9.694 / 12.504 / 14.442 |

- [20 source](https://github.com/Drewlized/Godview/blob/7fbd965ff0cffec64e616bda3a54fcd5b87ab704/src/Scroll.cs) · [two successful jobs](https://github.com/Drewlized/Godview/actions/runs/52585505229). Historical W05 comparison 962daa39. Four delayed providers outlived the helper. Read-only 10,000 samples at 1.162 / 1.293 / 1.407 ms measure different work. No end-to-end gain.
- [19 exact overlay instructions](https://github.com/Drewlized/Godview/blob/290a933e4e8b388779bc4eb9267d5becbf48dd44/.github/workflows/browser-matrix.yml) · [five successful jobs](https://github.com/Drewlized/Godview/actions/runs/52590108993). Reported 60 browser and 625 duration controls. Retain the hosted Paint discrepancy despite matched 121/121. PRs 19 and 20 open at inspection.
- [21 source](https://github.com/Drewlized/Godview/blob/dacbc5d71390248a2a3f3ac2ba1ebcad8b33faa5/src/Brain.cs) · [Windows passed](https://github.com/Drewlized/Godview/actions/runs/52589202103), merged. Managed allocation fell 64.9% per request, Gen2 collections 5 → 3, CPU 1187.5 ms both. Tail latency increased. No conclusion about token throughput.
- [22 source](https://github.com/Drewlized/Godview/blob/54e9a5df6eaec48d158de61d0ef04ec5b002e56e/src/TaskOrchestration.cs) · [PR](https://github.com/Drewlized/Godview/pull/22) open. No run returned for this head at inspection. [Regression source](https://github.com/Drewlized/Godview/blob/54e9a5df6eaec48d158de61d0ef04ec5b002e56e/tests/orchestration/p1-05/Orchestration.cs). Keep historical #10 recovery separate from integrated acceptance.

## LOCAL-02

[Astra · 2026-12-29 · application 45828ca](https://github.com/Drewlized/Godview/commit/45828ca70bfab3cfc868f5f38095f344549aaac7) · Windows x64 Release, .NET 10, GodviewLocal=true. Run --local-large and --verify-local separately with verified local assets. No public model distribution.

| Model | Startup through reply, ms | First content after request, ms |
|---|---:|---:|
| 8B | 10189 | 159 |
| 27B | 21597 | 1469 |
| 35B MoE | 35491 | 12634 |

One arithmetic trial per model, all correct. Both memory probes reported 15235 MiB at startup. The first 27B attempt timed out. Increasing fitting reserve, moving the projector to CPU, reducing microbatch size and extending the deadline allowed a 177873 ms run before the final run above. Cache and contention varied. No causal speedup or tail latency established. The 2B arithmetic and 4B synthetic JPEG checks also passed.

Two English Kokoro fixtures decoded once each with four recognition routes. Turbo used full context with Whisper.net Vulkan 1.9.6. Load-inclusive times were 2049 and 2019 ms versus approximately 7700 ms previously on CPU. Six resident decodes ranged from 268 to 305 ms. These are decode timings, not end-to-end microphone latency. Recheck multilingual accuracy and CPU fallback.

The hardware candidate recognized the operator phrase exactly and delivered 106 output levels. The first microphone packet took 346 ms. The owner confirmed audible playback separately. Simultaneous acoustic loopback failed the phrase comparison. Camera worker returned 12 valid frames and exited. Chrome switched to tab two and refused tab nine on a two-tab loopback HTTP fixture. File URLs were unsuitable for production web document guards. Two private desktop startup cycles and 121 offline checks passed. No deployment, named-device reconnect or unrestricted desktop acceptance.

## LOCAL-03

Windows x64, .NET 10.0.405, RTX 5080 Laptop GPU. Phase 02 research revision 1311fa39b2a74d89cce6bdd6362c6974922d3744 remains distinct. The hardware policy calls for measured DXGI headroom and separate model, projector and runtime costs. No extrapolation from model labels.

- [W02 fix](https://github.com/Drewlized/Godview/commit/8ee149413f1a334699ada1358fe95f25b43ee0c4) corrected the Decode boundary and verifier fixture. All prior assertions retained. [Windows run](https://github.com/Drewlized/Godview/actions/runs/52627996804) passed.
- [Runtime repair](https://github.com/Drewlized/Godview/commit/d58685d067bfd8a9a283f191dd28340aaebbf36c) reproduced the false positive after deleting llama.dll. Set GODVIEW_TEST_RUNTIME_ZIP to the pinned b13805 archive and run tests/inference-load/Run.ps1. Disposable tests passed with missing and truncated binaries, cancellation, repair and two retained backups. 35 model checks including seven archive checks, 37 streaming checks, three timing checks and 121 offline checks passed. The new digest covers all 53 archive files. The 240 ms Models timer now updates status only.
- [WPF follow-up](https://github.com/Drewlized/Godview/commit/171a0fe8115fa384b14de468fdd5c3c476b8ff6c) fixed the startup thread exception caught in published settings automation. Local UI Automation passed after explicitly dispatching scan results to the owning thread.
- Two physical checks on d58685d opened input but detected no positive meter level. Both exited 1 before phrase verification. No recording retained. Keep named endpoint diagnosis, real barge-in, mute/unmute recall, focus takeover and concurrent inference open.
- Final 171a0fe LOCAL-03 on Windows. W02 emitted 195 PASS lines. Offline 121, model safety 35, streaming 37 and timing 3 passed. Preparation and verification exited 0. Kokoro to Turbo took 2051 and 2089 ms including load, then 281–300 ms across six resident trials. 2B returned 12, 4B identified blue. One correct response each for 8B (10945 ms), 27B (21333 ms) and 35B (34278 ms), with 15235 MiB reported headroom. Local regressions ran during part of this workload. No percentile or speedup claim.
- Chrome d58685d changed to tab 2 and refused tab 9 on disposable loopback pages. Three subsequent 171a0fe attempts stopped at Desktop.Focus before dispatch. The later target selection remains unverified. Do not override foreground protection.

## LOCAL-04

Windows x64, .NET 10.0.405, RTX 5080 Laptop GPU, isolated profile. [LOCAL-03 merged](https://github.com/Drewlized/Godview/commit/15d8cf6ace30a8b366f4a2ff25aaaa797bce31e6). [Windows](https://github.com/Drewlized/Godview/actions/runs/52629494823) and [inference](https://github.com/Drewlized/Godview/actions/runs/52629494894) passed on main.

- Techniques 60, 173 and 174, BROWSER. [OrdinalTabs](https://github.com/Drewlized/Godview/commit/d01502d630f6c138e21ca99fb4d66fe5d086cdeb) previously ranked fallback browsers by primary display. A stale prior window now stops the request. Without an eligible prior browser or one under the pointer, accept a single eligible browser and decline ambiguity. Added five offline controls. The local Chrome fixture could not acquire foreground on 203be22 and stopped before dispatch. A separate private-desktop attempt on 171a0fe never observed the fixture window.
- Techniques 84 and 178, AUDIO. [Hardware checks](https://github.com/Drewlized/Godview/commit/203be22092a4617da2909896dcb32a669949437b) distinguish reset-only, invalid and below-threshold levels. On the isolated live route, 251 packets arrived with the first at 439 ms, all below the meter threshold. Exit 1. No phrase acceptance, output confirmation or mic hardware diagnosis. No recordings, threshold or endpoint changes. Four offline controls plus 16 simulated hardware/WPF checks passed.
- R-203, INFER. [GPU fitting](https://github.com/Drewlized/Godview/commit/470ea8e1a224a12535c1944f04b896c4540c7821) replaces unconditional smaller-model offload with adaptive fitting when neither budget probe is available. Three new controls cover missing/zero data, disagreement and the exact 3072 MiB reserve boundary. No claim of live pressure handling or budget notifications. Local runs passed 133 offline, 35 model safety, 37 streaming and three timing checks. 2B returned 12 and 4B identified blue. Turbo used 1847 and 2197 ms including load, 283–294 ms resident across six trials.
- [Hosted Chrome verification](https://github.com/Drewlized/Godview/actions/runs/52630397902/job/162866975474) passed at 5776cbee3e2c8dbd79077ebd03f23e9127ca360a. It checked stale selection, cancellation, actual tab changes, missing and corrected follow-ups, document changes and focus takeover. The minimized fixture stayed minimized on Delta with no extra transition. Local foreground refusal remains a separate observation.
- At 470ea8e the [integrated Windows](https://github.com/Drewlized/Godview/actions/runs/52630506920) and [inference](https://github.com/Drewlized/Godview/actions/runs/52630507027) jobs passed before fast-forwarding main. LOCAL-04 verification and large checks exited 0. One correct arithmetic trial per model, 8B 10379 ms, 27B 21139 ms and 35B 34973 ms. Both startup probes returned 15235 MiB. These runs validate normal placement only. No sustained contention or missing-probe hardware result.
- Main 470ea8e passed [Windows](https://github.com/Drewlized/Godview/actions/runs/52630909060), [inference](https://github.com/Drewlized/Godview/actions/runs/52630909050) and [hosted tab identity](https://github.com/Drewlized/Godview/actions/runs/52630914462). The additional local speech replay below is outside these jobs.

### Synthetic mute and unmute verification

ASR, techniques 84, 173 and 178. Rebuilt the 289 synthetic inputs using tests/p0-02/english.py generate with the four Flite voices, original controls, silence and both negative lists from .github/workflows/asr-pairs.yml. The production Voice.Decode was invoked in a disposable app build using the control assertions from tests/asr-pairs/replay.py. No action dispatch or live microphone. Different generation environment from the earlier PR 27 run, so compare only these paired trials.

| Configuration | Mute | Unmute | Wrong bare commands | Gate |
|---|---:|---:|---:|---|
| Release CPU tiny.en | 5/8 | 0/8 | 0 | Failed |
| GodviewLocal Vulkan package tiny.en | 5/8 | 0/8 | 0 | Failed |
| Experimental CPU small.en verifier | 7/8 | 1/8 | 0 | Passed on this set only |

Experiment isolated under artifacts/local04-small. In Voice.ProcessWhisper, supply small.en to ChosenWhisper only when volume is true, modelId is tiny.en, lang is en and data.Length is at most 2*Rate. Keep every decision guard, prompt, alternate speed, contrast read, unprompted veto and negative. No retry after disagreement. The added successes were awb03, noiseawb03 and noiserms05. CPU tiny.en heard “and mute” during the alternate-rate veto for rms05. Never strip the conjunction. Four unmute clips lacked an exact primary candidate. The trial requires the additional pinned small.en pack and may evict a cached recognizer. Keep out of the default path until latency, cancellation, independent holdouts and actual speakers establish a benefit. No per-device conclusions.
Corpus SHA256 4F613011634501EABFEFF8D8EA29A0E89833FB33F925357DCA8F7AD3F51CE18C over LF-joined sorted filename, space and uppercase file SHA256 records without trailing newline. ffmpeg version 9.0.2-full_build-www.gyan.dev Copyright (c) 2000-2026 the FFmpeg developers

## Shared workspace

Owner requested one continuously maintained local build across Astra sessions. The workspace launcher targets the existing LOCAL-04 application, keeping its profile and model locations. On application main 470ea8e1a224a12535c1944f04b896c4540c7821, a fresh isolated .NET 10 Windows x64 self-contained local publish matched all 527 application files by SHA256. Additional profiles, models and runtime assets were outside that comparison. The local check reads the DLL revision and reports checkout differences and running instances. Staging requires a clean revision and an exclusive stage lock. It does not promote packages, install or deploy. The local resume file tracks open speech, focus and perception work.

## Live interruption and view freshness

2026-12-29 · Windows x64, .NET SDK 10.0.405. Local candidate work/astra/live-barge-in-20261229 from 470ea8e1a224a12535c1944f04b896c4540c7821. No promotion.

- GV-09 and GV-08, techniques 81–90 and 125. Live.cs and Verify.cs at 83ac040e5388a860c5830f3b57b97366bc0f5949. The prior baseline log failed “Endpoint keeps microphone live: stop”. An additional ordered “hang on” test failed because generic interruption cleared the speaker owner too early. Handle an accepted hush before releasing that owner, consume the matching final within four seconds and reject delayed interruptions for a replacement session. Explicit stop listening still exits. Retain task and review stops. No recognizer or command grant changes.
- GV-05. Live.cs and HandsFree.cs at 08e7231ce2f8fdd04ca64f1477d84ae3862a0eb5. [Task.WaitAsync on .NET 10](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync?view=net-10.0) can complete a wait while the underlying capture continues. Keep one worker outstanding until actual completion and invalidate the frame history on observed target changes and standby. A blocked fixture passed 100 busy ticks with one worker. Late failure, recovery, A to B to A and sleep to wake passed. A permanently blocked native call will stall background refresh until it exits. Transitions between ticks can be missed.
- Live.cs, Popup.cs and Presence.cs at 922a1a962a6d8031ce3a189523a6a8a0f25439c7. The general visual route could mark a new screenshot with an old pointer. Both routes now require the retained frame within 350 ms, valid geometry, current window identity, unexpired pointing and unchanged sharing permission. Private fixture rejected a 351 ms mismatch and clearing during marking. No speculative inference on a missing reference.
- Release initially failed CS0136 on two verifier locals hidden by source truncation. 4a06e925a0910c3751d803454fdead5d66d48f4c fixed those names. e685c420b72b7e492669eb90b4e7bf8cb53c3019 compiles the complete verifier and runs the subset via --verify-offline. cee3764e770cea0aa5091cbe215cfc5e39fe068a changes only a test script line ending. Production source identical.

Run pwsh -NoProfile -File tests/Offline.ps1 for the standard build (161 passed). For a clean self-contained GodviewLocal publish set GODVIEW_VERIFY_INTERRUPT and GODVIEW_VERIFY_CAPTURE to 1 and pass -StagedApp pointing to the application-only folder. This copies it to a private fixture. The e685c42 package passed 230 checks including the standard set. SHA256 matched 527 files. The separate Python tests/p0-02/check.py run returned 195 PASS lines. Logs in local Diagnostics are verified-app.log, verified-stage.log and interrupt-w02.log.

| Packaged fixture, 32 samples each, ms | p50 | p95 | p99 |
| --- | ---: | ---: | ---: |
| Transcript callback to silent player stopped | 0.722 | 0.831 | 1.307 |
| Windows fixture capture to display label | 6.519 | 9.424 | 11.819 |

Nearest-rank p99 is the maximum here. Synthesized Windows PCM and injected transcripts exclude microphone, ASR and physical playback latency. The small WinForms window provided real pixels on a private desktop with a fixed target and forced refresh. Times exclude the 240 ms timer, model and compositor presentation. No speedup claim. Test physical barge-in, actual mixed-DPI focus changes, full-size windows and GPU contention separately. Mute and unmute recall remains open.

## Three-display pointer validation

2026-12-29 · Local Windows x64 application cc877db023390f7d7d16e912698338a5d997092c, GV-05. Presence.cs binds speech-time pointing and image history to process and window DPI in addition to handle and geometry. Read DPI before and after capture and recheck the window before click dispatch. [GetDpiForWindow](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getdpiforwindow) reports according to the window awareness mode. GODVIEW uses PerMonitorV2 and already imports this Windows API. No dependency changes.

Verify.cs moved a disposable WinForms window with the production Desktop.Place command on the private desktop. Confirmed display label, process, new capture, obsolete frame rejection and actual JPEG marker position on each display. Top left coordinates were (-1488,681), (1072,601) and (3072,1601). All three reported 96 DPI, including the left and portrait displays. Same-geometry wrong DPI and process are synthetic rejection tests. A genuine transition across unequal scales, physical clicking and foreground takeover remain unverified.

Packaged application passed 240 checks including the optional speech and capture fixtures above. 527 SHA256 hashes matched. In Diagnostics/dpi-app.log, 32 callback-to-silent-player measurements gave p50/p95/p99 0.707/0.923/1.371 ms. 32 captures of the 416 by 189 fixture gave 5.664/7.796/15.053 ms to label assignment. These are absolute instrumented timings with the same limitations as the previous run. No deployment.

## Speech routing and live integration

2026-12-29. Local application 74768512b55b771cf88d2e185084649187a6950e. Source for the original control priority is knowledge/ASR.md. The owner has redirected priority to general real-time speech, perception, understanding and interaction across applications. Keep the recorded failures as regression evidence.

- A dry run of 289 saved local04-paired transcripts found 44 cases where the old model authorization could support the wrong audio action. Seven also qualified for the direct route. The prior bare-word scorer missed those. The complete-request grammar reduced the 44 to zero on those strings. This does not establish zero false activations on live speech.
- With the actual streaming feed and 289 synthetic PCM inputs, 288 endpoints reached the decoder. Both bare controls scored 0/8 and wrong=0. The coverage gate failed and remains open. The streaming veto short-circuits unnecessary Whisper calls on a rejected candidate. Before/after final decode ms p50 74.1/77.3, p95 152.0/127.8, p99 790.1/499.3. Peak working set 1134/1108 MiB. Single runs with concurrent build work, no causal speed claim. Logs volume-native.log and volume-veto-native.log in Diagnostics. Native probe uses tests/asr-pairs/RunRouting.ps1 with -PcmFolder, -VoiceRoot and -WhisperFile. It is intentionally nonzero when positive coverage is absent.
- Explicit natural retry sentences for sound off and back on both reached the correct queue in the private desktop fixture. Source fixture passed 190 checks with -SpeechBuild and W02 emitted 197 PASS lines. No system audio change. Verify the result on the same endpoint using [SetMute](https://learn.microsoft.com/en-us/windows/win32/api/endpointvolume/nf-endpointvolume-iaudioendpointvolume-setmute) and [GetMute](https://learn.microsoft.com/en-us/windows/win32/api/endpointvolume/nf-endpointvolume-iaudioendpointvolume-getmute). Readback disagreement must never repeat the effect.

### Real-time awareness candidate

Application 1dd6ac6273637548f4c45a8e66a9488b209c6030. Phase 02 research application playbook, R-209 and R-217 through R-221, techniques 32, 36, 80, 83, 85 and 128. LiveControlReader.cs owns UI Automation preview on one background MTA thread with a capacity-one replaceable waiting read. LivePlanner.cs and Live.cs associate window snapshots and short-lived control labels by identity, pixel revision and age. These observations only inform routing. The existing effect path still reacquires its targets. The status tooltip exposes observation age. WindowChanges.cs uses two different recent frames of the same window for local comparison, never action dispatch. Presence.cs reuses identical encoded images. Brain.cs and Popup.cs keep the question and answer for reference follow-ups, exclude the raw source payload and stream the response. Clear dialogue bypasses an extra intent pass. No new model dependency.

The owner requested a stop to testing. All real-time integration changes above remain untested. Known limits include full-window pixel comparison, possible provider stalls, bounded short-term history and no guarantee of knowing every topic. No new GPU capture or OCR backend is claimed. Do not activate this candidate based on earlier results.

### Speech timing and focused window evidence

Local application commits ade7ee260fca and 24707f745355 apply Phase 02 techniques 32, 35, 36, 40, 122, 125 and 128. The selected microphone, panel sampling, active-window capture and streamed synthesis have separate paths. Microphone input does not constitute a system playback transcript.

Operator and Presence still capture and validate the target. They reuse the prior JPEG after exact source pixel digest agreement within two seconds for the same process, window, bounds, DPI and title. Hashing still consumes CPU and full capture remains necessary. Live and Brain use already completed accessibility labels for matching local visual questions. Raw labels are excluded from conversation history. Text from observations remains untrusted and cannot authorize an effect.

WindowChanges compares decoded images in 32 pixel tiles, with a six pixel threshold and channel delta of 28. A localized difference receives a padded crop on both sides and optional local OCR with a 300 ms cancellation budget. Widespread or uncertain differences use whole panels. Compression noise, animations, obscured content and recognition errors can affect the answer. A matching recent pointer sample supplies a speech timestamp when possible. Otherwise the comparison uses the latest recent view. This is approximate speech alignment. It never provides click coordinates.

SpeechTurn drains stable phrases and adds a word boundary fallback for long unpunctuated speech. Voice checks cancellation between batches, collecting until at least 180 characters or the queue runs dry. Individual chunks and synthesis calls can exceed this target.

Both isolated Release publishes succeeded. The latest is Diagnostics/candidate-24707f745355-109738/app. No launches, runtime checks or latency measurements under the owner’s stop-testing instruction. No performance gain is established. Active LOCAL-04 remains unchanged.

## Playback question freshness

2026-12-29. [Production and offline verifier](https://github.com/Drewlized/Godview/commit/ea6c6516efd39fb512d70b2539da45cb8a47706d) follows 2fa49f4 on work/astra/live-barge-in-20261229. Candidate only. Current owner request resumes focused and integration checks. Earlier test holds are historical.

Phase 02 technique 152. See [NAudio loopback tutorial](https://github.com/naudio/NAudio/blob/master/Docs/WasapiLoopbackCapture.md), [pinned capture implementation](https://github.com/naudio/NAudio/blob/v2.2.1/NAudio.Wasapi/WasapiCapture.cs) and [Windows loopback](https://learn.microsoft.com/en-us/windows/win32/coreaudio/loopback-recording). PlaybackListener previously polled every 300 ms and completed even on mic preemption. PlaybackPanel could then answer using an older caption. Coalesce concurrent requests, wake the bounded pump, await dispatcher publication and abstain on skipped, undecoded or incomplete signal until fresh recognition. Local answers only. No new audio route or dependencies.

Release SDK 10.0.405. Run Stage-Godview.ps1 then tests/Offline.ps1 -StagedApp <package>/app. Private desktop baseline 186 checks. Candidate 194 passed including eight new checks in src/Verify.cs. All 528 staged file hashes matched. The initial test edit collided with verifier locals and was corrected before commit.

Scheduling microbenchmark, milliseconds p50 / p95 / p99 nearest rank, 32 sequential requests per revision. Baseline 282.111 / 297.528 / 302.171. Candidate 0.084 / 0.187 / 1.328. Compile each revision of PlaybackListener in .NET 10 Release with fake NAudio events, no reply, immediate decoder returning sample and immediate publication. Start Listen once. Wait 15 ms before each 24,000-byte packet filled with byte 24. Time Flush through completion with Stopwatch. All 32 published in each run. This arrival pattern intentionally starts early in the polling interval. Small sample p99 is the maximum. Excludes real audio, ASR, WPF dispatch, inference and speech. No physical performance conclusion. Next measure actual loopback under simultaneous microphone load, including false abstention on background sound.

## Three-frame motion and audio gate

2026-12-29. [Candidate a41bb08](https://github.com/Drewlized/Godview/commit/a41bb0893ecf7fd4e49f2cdf5ff8cb059fa1a919) in [integration PR 29](https://github.com/Drewlized/Godview/pull/29). Source files Presence.cs, WindowChanges.cs, WindowMotion.cs and Verify.cs. Phase 02 technique 41, R-208. [Template matching tutorial](https://docs.opencv.org/4.x/d4/dc6/tutorial_py_template_matching.html) and [sparse flow tutorial](https://docs.opencv.org/4.x/d4/dee/tutorial_optical_flow.html). Existing GDI bitmap locks permit bounded CPU patch matching without another native runtime. No OpenCV speed comparison was performed.

Retain the speech-time endpoint when available. Abstain when a matching speech sample has lost its frame. Select a same-window intermediate frame nearest the midpoint. Check up to ten textured 16 px patches in a 48 px search radius. Compare observed displacement against a constant velocity estimate for the third frame. Require two agreeing patches. Expose direction only to the local comparison prompt. No prediction can authorize actions. A first implementation misread periodic interiors because their boundaries were distinct. Check for repeated texture around the matched detail. A four-sample prefilter reduces work but can reject noisy true matches.

On the identical synthetic 640 by 360 JPEG translation fixture, 50 repeated estimator calls in Release measured p50/p95/p99 ms of 9.469/10.106/10.681 before the optimization and 3.718/3.892/4.550 after. Packaged run 3.675/3.924/4.117. No JPEG decode, OCR or inference in that timing. This is a repeated sample, not an accuracy dataset. Occlusion, sudden turns, repeating panels, twins, missing observations, DPI changes and cancellation exercised. Scrolling can look like object motion. No persistent object identity, real scene accuracy or mixed-scale result claimed.

Packaged private desktop 205 checks, 528 matching hashes, inference 28 model, 37 stream, 3 timing. W02 initially failed compilation because CaptionOutput used a missing semaphore in the extracted Voice fixture. [e0c7c18](https://github.com/Drewlized/Godview/commit/e0c7c18) includes the production field and a new contention assertion. All 198 W02 checks passed on fake devices. No deployment.

## Microphone priority during captions

[Candidate b37f69c](https://github.com/Drewlized/Godview/commit/b37f69c8dd24d207945abd131138f566cf61db50), 2026-12-29. In src/Voice.cs register the microphone wait inside the caption admission lock before requesting cancellation. Await outside the lock. Check cancellation again at decoder return. This closes the gap between cancel and wait without blocking UI or switching endpoints. tests/p0-02/Fixture.cs simulates a native result racing preemption and verifies exclusion and recovery. W02 201 passed. Native cancellation delay under real contention remains unmeasured.

Release package stage-b37f69c8dd24-bb50176d. All 528 manifest hashes matched. Enable GODVIEW_VERIFY_CAPTURE and GODVIEW_VERIFY_INTERRUPT with value 1 and run tests/Offline.ps1 -StagedApp <stage>/app -SpeechBuild <active-local-folder>. Private desktop 287 checks passed. The two displayed retry phrases passed via synthetic voice and local recognizers without routing to a device. Existing baseline volume-veto-native reported zero correct bare mute and unmute each out of eight and zero wrong activations in 289 samples. No claim of improved bare recognition.

Measured milliseconds p50/p95/p99. Callback to silent sink stop n=32 0.548/0.836/1.624. Private window capture to label n=32 5.425/7.875/11.055. Motion estimator n=50 3.889/4.130/6.462. These exclude physical end-to-end latency. Preceding a41bb08 passed [hosted inference](https://github.com/Drewlized/Godview/actions/runs/52644601815). Keep hosted revision evidence separate.

## Queued foreground binding

[4c87a0c](https://github.com/Drewlized/Godview/commit/4c87a0c3eda66120ffb9ec77686a55a5904b5a02) on [PR 29](https://github.com/Drewlized/Godview/pull/29). Live.cs previously dequeued speech into Run using whatever window was active then. For queued window follow-ups retain a metadata-only foreground snapshot before speaker verification, require the same handle, process, title, bounds and DPI within 15 seconds, then recheck on dispatch in Popup.cs. Presence.cs uses no previous-window fallback. Clear dependent work and request a repeat on mismatch. Existing action checks remain mandatory. Matching title and geometry cannot establish unchanged page contents. This classification covers recognized scroll, pointer, toolbar, visual and common window commands. It does not prove all natural-language references are recognized.

SDK 10.0.405 private desktop, same switches as microphone priority run. 290 checks passed including loss of queued scroll target and synthetic identity changes. 528 matching staged hashes. Milliseconds p50/p95/p99 silent player n=32 0.632/0.890/2.259, motion n=50 3.889/4.662/5.688, capture n=32 5.462/8.761/12.783. No physical input or real focus takeover claimed.

[Preceding b37f69c hosted inference passed](https://github.com/Drewlized/Godview/actions/runs/52645027119). Tests/asr-pairs/RunRouting.ps1 synthetic native replay at b37f69c failed the positive threshold. 289 rows, 288 endpoints, mute 0/8, unmute 0/8, zero wrong routes. Decode p50/p95/p99 72.9/98.2/531.4 ms, peak working set 1110 MiB. Streaming transcripts were exactly MUTE on only three mute positives and never UNMUTE on the eight unmute positives. Preserve all vetoes. Diagnose endpoint clipping and substitutions separately. Explicit retries passed in packaged runs. No external audio device operations.

## Streaming endpoint audit

Phase 02 technique 81. Replayed the 16 positive synthetic clips from the 289-row corpus against b37f69c production recognizers. A disposable RouteProbe used 512-sample packets, 32,000 appended zeros and the first final event. No recordings or device activity. Compare sum of squared samples before and after endpointing. Each ratio rounded to 1.000. This gives no indication of material energy loss on these fixtures. It cannot exclude missing low-energy phonemes on real input.

Voice.FinalSpeech on the full endpoint produced the intended bare word on 8/8 mute and 5/8 unmute clips, ignoring case and punctuation. Streaming recognized only 3/8 and 0/8. These are intermediate observations. They are insufficient to authorize any change. The three matching MUTE endpoints were 33,280 samples each. The previous 32,000-sample cutoff selected a different verifier path. A disposable extension retained one verified mute. Cutting off the tail or adding more silence had inconsistent results across hypotheses. Never truncate qualifiers or substitute verifier text.

Synthetic audit below. Raw and end are independent Parakeet results on the source and endpoint, respectively. Pad adds 3,200 zeros to each end of the endpoint.

```text
AUDIT awb03 21520 33280 energy=1.000 stream=[MUTE] raw=[Mute.] end=[Mute.] pad=[Mute.]
AUDIT awb05 22800 28160 energy=1.000 stream=[THE NEWT] raw=[Unmute.] end=[Unmute.] pad=[Unmute.]
AUDIT kal1603 21231 28160 energy=1.000 stream=[NUDE] raw=[Mute.] end=[Mute.] pad=[Mute.]
AUDIT kal1605 22860 33280 energy=1.000 stream=[THE MUTE] raw=[The mute.] end=[Commute.] pad=[Can you?]
AUDIT noiseawb03 21520 33280 energy=1.000 stream=[MUTE] raw=[Mute.] end=[Mute] pad=[Mute]
AUDIT noiseawb05 22800 33280 energy=1.000 stream=[MINUTE] raw=[a new] end=[A nude.] pad=[A new.]
AUDIT noisekal1603 21231 33280 energy=1.000 stream=[NUTH] raw=[Newt.] end=[Mute.] pad=[Mute]
AUDIT noisekal1605 22860 33280 energy=1.000 stream=[THE NUDE] raw=[Salute.] end=[] pad=[The mute.]
AUDIT noiserms03 20960 28160 energy=1.000 stream=[NUDE] raw=[Mute.] end=[Mute] pad=[Mute.]
AUDIT noiserms05 22480 33280 energy=1.000 stream=[AND MUTE] raw=[Unmute] end=[Unmute.] pad=[Unmute.]
AUDIT noiseslt03 21120 28160 energy=1.000 stream=[NEW] raw=[Mute.] end=[Mute.] pad=[Mute.]
AUDIT noiseslt05 22320 28160 energy=1.000 stream=[AND YOU] raw=[And you] end=[Unmute.] pad=[Unmute.]
AUDIT rms03 20960 33280 energy=1.000 stream=[MUTE] raw=[Mute.] end=[Mute.] pad=[Mute]
AUDIT rms05 22480 33280 energy=1.000 stream=[AND MUTE] raw=[Unmute.] end=[Unmute.] pad=[Unmute.]
AUDIT slt03 21120 23040 energy=1.000 stream=[NEW] raw=[Mute.] end=[Mute.] pad=[Yep.]
AUDIT slt05 22320 28160 energy=1.000 stream=[AND YOU] raw=[Unmute.] end=[Unmute.] pad=[I'm mute.]
```

[5c18c5e](https://github.com/Drewlized/Godview/commit/5c18c5e0f6a51dfdb58a7a4a0d0a94d4c8915394) applies the full English tiny.en audio-control verification path through 40,000 samples without removing any signal. W02 204 checks passed with 32,001, 33,280 and 40,000 sample controls. Same staged configuration, 290 checks and 528 hashes passed. Native synthetic replay still failed its positive threshold. 289 rows, 288 endpoints, mute 1/8, unmute 0/8, wrong 0. The one recovered case was rms03. Unmute cannot pass the current streaming agreement requirement when there are no matching first-stage words. Prioritize better first-stage recognition and retain the veto.

Concurrent run during native replay, milliseconds p50/p95/p99. Native decode 75.9/130.3/859.2, peak working set 1132 MiB. Private desktop callback to silent sink 0.770/1.181/1.884, motion 4.361/5.065/5.575, capture 7.535/10.559/16.508. The concurrent workload differs from the earlier runs, so latency deltas cannot be attributed solely to code. [Hosted inference on 4c87a0c](https://github.com/Drewlized/Godview/actions/runs/52645557164) passed. Keep PR 29 in draft.

## Live gate allocations and transducer comparison

[ba798ec](https://github.com/Drewlized/Godview/commit/ba798ec45400fd3aa6a27394a22e345d5976d351) follows [5c18c5e hosted inference](https://github.com/Drewlized/Godview/actions/runs/52646035991). Phase 02 technique 81. Using the pinned Sherpa 1.13.8 [C# configuration](https://github.com/k2-fsa/sherpa-onnx/blob/v1.13.8/scripts/dotnet/OnlineRecognizerConfig.cs) and [transducer implementation](https://github.com/k2-fsa/sherpa-onnx/blob/v1.13.8/sherpa-onnx/csrc/online-recognizer-transducer-impl.h), compared greedy with modified beam search widths 4 and 8 on 16 synthetic positives. First-stage transcripts only. All three returned 3/8 mute and 0/8 unmute. Median processing per entire clip 117.8, 122.8 and 129.5 ms in that order. No recall gain, so retained greedy. No change to authorization. These small samples do not establish general decoder accuracy.

Voice.cs separates live Silero gating from the 480,000-float manual buffer. Streaming.cs releases the gate on stream construction failure. ModelInstaller.cs rents a scratch buffer only for public model bytes and retains SHA-256 verification on each load. No microphone samples go into the pool. Construct and dispose Streaming.Feed after a warmup with one Streaming engine, no-op callback, existing verified assets, Release .NET 10. Measure GC.GetAllocatedBytesForCurrentThread and Stopwatch around construction, 20 iterations. Median managed allocation 2,979,872 to 10,928 bytes. Creation p50/p95/p99 ms 1.873/2.268/2.827 to 1.536/1.913/3.039. No peak working set or tail latency improvement established. Synthetic rms03 produced MUTE with 33,280 samples and manual capture returned 20,000 samples both times. Disposable VAD copies with a changed last byte or truncation failed verification. Restored copy passed 12 concurrent reads.

Packaged private desktop 292 checks with 11,320 median managed bytes for five warmed starts. All 528 hashes matched. W02 204, model safety 28, streaming 37 and timing 3 checks passed. No live microphone.

## Speech-time visual history

[853955a](https://github.com/Drewlized/Godview/commit/853955a2e34f92a60b457d8cba323a7d0811b47e), [hosted inference passed](https://github.com/Drewlized/Godview/actions/runs/52646952659). Presence.cs and Live.cs. At 170 ms between captures a 12-frame FIFO could evict the intended view in 2.04 seconds while pointer questions remained valid for five seconds. Reserve up to three existing timeline slots by timestamp on a matching speech observation. Keep the preceding and intermediate observations for a change question and still evict older unreserved frames. Avoid resampling the cursor after non-English offline recognition. This does not add images, extend expiry, authorize sharing or turn a predicted position into an action.

Verify.cs exercised 22 updates with 12 retained slots, the original motion pair and midpoint, a current latest image, provider permissions, expiry and replacement. The private desktop used real captured window pixels from three displays and simulated a 4.8-second recognition delay with 24 updates. Original identity and marker alignment passed on each. Release package 299 checks, 528 file hashes. No unequal DPI or live acoustic measurement. A newer spoken reference can supersede the reservation. A missing first frame still requires a matching view within the existing time tolerance.

## Windows reply onset

[a443df5](https://github.com/Drewlized/Godview/commit/a443df5490dbda16b369140a35096c7b1bc0e388). Voice.cs previously rendered an entire reply into memory and copied it before the first Windows PCM packet. Reuse one synthesizer and MemoryStream per response, render the first sentence or clause and bound subsequent groups to 180 characters. Short replies up to 96 characters retain one synthesis call. Check cancellation between groups. Keep the selected metered player, voice, sample rate and route. [System.Speech output API](https://learn.microsoft.com/en-us/dotnet/api/system.speech.synthesis.speechsynthesizer.setoutputtoaudiostream) and [implementation](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Speech/src/Internal/Synthesis/AudioFileOut.cs).

Compared 853955a to this implementation using Voice.SpeakAsync and the Verify.cs SilentPlayer with the Windows voice. One warmup and ten repetitions per length, cancel on first nonzero block and await return. Test phrase from the new multi-phrase check including trailing space repeated once or 24 times. Process-wide managed allocations are measured through cancellation. Medians in ms and bytes.

| Characters | First nonzero before / after | Cancel to return before / after | Allocation before / after |
|---|---|---|---|
| 77 | 62.03 / 59.90 | 0.08 / 2.41 | 3,162,240 / 2,912,056 |
| 1848 | 203.37 / 58.13 | 0.09 / 2.26 | 66,384,544 / 6,028,480 |

Cleanup increased in both cases. Existing playback cancellation is independent of the return of an in-progress synchronous synthesis call. No acoustic latency, physical voice quality or full-answer memory claim. Check audible phrasing at boundaries with the owner. Private desktop 300 checks and 528 hashes, W02 206 checks including full text delivery to the simulated sink and cancellation before a second group.

## Display sample consistency

[f4cadfc](https://github.com/Drewlized/Godview/commit/f4cadfc9d67aace80578b5761e2d8cae407902ce). Techniques 36 and 122. FullDisplays.cs previously fetched panels individually, interleaving drawing, resizing and OCR setup with subsequent captures. A background publication or expiry could mix sources. Panorama.cs now requires every selected device and rectangle in one published sample aged under 375 ms. Clone the selected images while holding the publication lock, otherwise capture the requested set sequentially before scaling or OCR. Recheck layout and session before returning. This narrows skew, not an atomic hardware snapshot. Both paths still require the existing scope and provider permissions.

PanelReader.cs hashes the original stride-checked 32-bit pixels while locked. Return on an exact unexpired match before creating a SoftwareBitmap. On a miss copy once into a cleared-on-return padded buffer and release the image lock before recognition. OCR runs on two bounded lanes alongside panel layout. Task-owned bitmaps survive timeout until their workers finish. The tradeoff is that all requested full-size panels are temporarily held together.

Synthetic benchmark compared a443df5 to the changed composition path. Three panels at 2560x1600, 2560x1440 and 1440x3440 with OCEAN, APPLE, FOREST at 110 pt Arial, no real desktop capture. All text matched. One cold pass then 20 warm calls to Desktop.Compose. All 60 warm OCR reads hit the cache. Milliseconds p50/p95/p99 from first to last synthetic draw start 53.78/54.47/55.84 to 9.40/10.10/10.20. Total composition 96.64/98.48/100.66 to 80.46/82.89/83.50. No physical capture skew claim. The final package passed 306 checks including device replacement, expiry, buffer recycling, cancellation and changed OCR input. 528 manifest hashes matched. [Previous Windows speech revision hosted inference](https://github.com/Drewlized/Godview/actions/runs/52647371990) passed.

## Recognition across input reconnects

[e183bba](https://github.com/Drewlized/Godview/commit/e183bbad9da8a34b5c8e151e53289e4ece7b0171). Live.cs previously rejected undispatched callbacks by capture attempt, but work already inside asynchronous speaker or recognition checks still held the outer live token after an I/O fault. Give each attempt a linked token. Revoke it on the worker before retry, advance the speech epoch, clear draft and queued input and discard provisional predictions. An outstanding strong stop request cancels the held action instead of resuming input. CallbackFence.cs checks stream ownership. Keep the selected route, existing retry count and microphone processing unchanged.

Verify.cs simulated a delayed phrase across reconnection, fresh and old callback identity, pending partial and queued input, a stop hold and the actual dispatch checkpoint. 223 focused checks, 313 staged checks and all 528 hashes passed. Stage e183bbad9da8-a4b83a13, Release SDK 10.0.405, both optional capture and interruption flags and synthetic speech retry packs. Median/p95/p99 ms for the 32 silent stop observations 0.699/0.898/2.914, 50 motion fixture runs 3.711/4.234/5.024, 32 private window captures to label 5.294/6.723/12.014. No physical unplug, device rerouting, real account interaction or deployment. Next validate same-device retry and microphone interruption under real-world load separately.

## Native recovery and display expiry

[957f4c21](https://github.com/Drewlized/Godview/commit/957f4c21e70d5eed4910d80b7687a502594d8eb9) Windows x64 Release, 2026-12-30. T-081 and T-032 remain open. Offline.ps1 with LOCAL-04 SpeechBuild, GODVIEW_VERIFY_CAPTURE and GODVIEW_VERIFY_INTERRUPT passed 332 checks. Streaming now resolves an absent token path in the fixture before loading real Zipformer on retry. Shared retry survived caller cancellation. Six Windows synthetic phrases reached the correct queue with Parakeet verification including turn on/off the audio/sound. No output state changes. Live.RefreshFrame now clears stale display hints. Three private window placements passed. Capture to label n=32 median/p95/p99 6.960/9.442/12.395 ms. Silent stop 0.440/0.901/1.454 ms.

RunRouting.ps1 on local04-paired/pcm failed recall as before. 289 clips, 288 endpoints, mute 1/8, unmute 0/8, wrong 0. Decode median/p95/p99 75.8/150.4/763.6 ms while overlapping other tests. No speed claim. Preserve AND MUTE rejection. Next compare an independent first pass on the same PCM before changing routing. See Diagnostics/voice-view-combined.log and voice-view-route.log. No physical microphone acceptance.

## Owned forecasts and delayed controls

Windows x64 Release. T-064 [97a2fa3](https://github.com/Drewlized/Godview/commit/97a2fa37ff2b25c98a68468c8e834692154a9363) guards window-specific results in RouteSpoken after prediction transfer and fallback. Simulated focus away/back rejected delayed navigation before fallback. 233 offline checks. Unobserved changes between samples remain possible.

T-153 [118911e](https://github.com/Drewlized/Godview/commit/118911e408276ff858de7fcc73b4da39f523e8bc) LiveControlReader.Observe releases retired callers even during a stalled UIA read. Real private window and injected blocking label function. One cancellation took 0.392 ms, previously dependent on provider return or the 65 ms caller timeout. Late labels discarded and newest queued read recovered. 255 checks including capture. Native provider hangs may still occupy the worker.

T-081 [ec24d0d](https://github.com/Drewlized/Godview/commit/ec24d0dc70226e10d23144e838314fbe7485c86a) tests/asr-pairs/RunRouting.ps1 -DiagnosticPrimary uses only the 16 positive local04-paired streaming endpoints. Success means the diagnostic ran. Small English 0/8 each, median 271.2 ms. Turbo 2/8 mute, 3/8 unmute, median/p95 6595.9/7650.0 ms CPU package and 290.2/3236.1 ms with -LocalRuntime (confirmed Vulkan). Includes first load. No false activation estimate or justification to change authorization. Preserve the full 289-case acceptance gate. Next evaluate a different transducer with negative holdouts. Logs in Diagnostics/primary-*, owned-forecast-a750.log and uia-retirement-97a.log.

## Packet expiry and Zipformer

T-152 [c1af0af](https://github.com/Drewlized/Godview/commit/c1af0afd3233ce2774ae99b301f448168ec5b963) Windows x64 Release. Streaming.Listen formerly bounded count only. Check packet age against 64 x 32 ms before processing and callback delivery. Reject 3000 ms gaps even if the periodic watchdog has not run. W02 208 passes including 2100 ms backlog and 3050 ms gap, zero deliveries in both cases, normal packet delivered once. Offline.ps1 -SpeechBuild LOCAL-04 passed 251. Fake capture and real model fixtures separately. No physical device stress or latency speedup inferred.

T-081 ec24d0d tests/asr-pairs/RunRouting.ps1 using [upstream 20M](https://huggingface.co/csukuangfj/sherpa-onnx-streaming-zipformer-en-20M-2023-02-17/tree/d42f2d9f7ca24806fb667456a18a9f1b60f70d16) Apache-2.0 tag, verified three INT8 ONNX LFS hashes and token Git blob. Adapted filenames in artifacts/zip20-ec24/stream only. [Sherpa documentation](https://k2-fsa.github.io/sherpa/onnx/pretrained_models/online-transducer/zipformer-transducer-models.html). Same 289 synthetic clips and Parakeet/tiny verifier as voice-view-route.log. 287 vs 288 endpoints, mute 0 vs 1 of 8, unmute 0 vs 0 of 8, wrong 0 both. Final decode median/p95/p99 77.8/95.0/236.1 ms excludes streaming cost and often skips verification. Failed acceptance. Logs zip20-ec24.log and packet-age* in Diagnostics. UTE and UDE may reflect onset loss. Test padding separately before any adoption.
