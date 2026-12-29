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
