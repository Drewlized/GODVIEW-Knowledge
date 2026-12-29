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
