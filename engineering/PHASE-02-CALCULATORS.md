# Phase 02 calculator measurement bridge

Reconstructed equations from printed examples, not recovered interactive source. All time outputs in ms, pixel rate in decimal GB/s or MB/s as indicated, context in tokens, VRAM in printed GB units. Page 15 resolution inferred from displayed rate; page 121 inputs continue on 122, 139 on 140, 148 on 149, 224 on 225. Comparisons use printed rounding; page 121 allows 0.5 MB/s for integer rounding. No runtime benchmark was executed.

| Archive example | Knowledge | Equation | Computed | Printed | Check | Required runtime measurement |
|---|---|---|---|---|---|---|
| [15](../archive/expanded-2026-12-29/pages/015.md) Screen processing | VISION | `width*height*4*fps/1e9; multiply by ROI` | 0.884736; 0.176947 | 0.88; 0.18 | PASS | Capture bytes, GPU copies, ROI area, missed targets |
| [19](../archive/expanded-2026-12-29/pages/019.md) Amdahl | PERF | `T*((1-f)+f/s)` | 47.5 | 47.5 | PASS | Stage timings, eligible fraction, measured acceleration |
| [63](../archive/expanded-2026-12-29/pages/063.md) Adaptive attention | VISION | `f+(1-f)*scale^2` | 0.4 | 0.4 | PASS | Actual processed pixels and recognition accuracy |
| [67](../archive/expanded-2026-12-29/pages/067.md) Combined architecture | TURN | `N*(R+A); ceil(N/k)*R+N*A/s` | 3500; 1150 | 3500; 1150 | PASS | Reasoning calls, validation, retries, end-to-end task success |
| [85](../archive/expanded-2026-12-29/pages/085.md) Native migration | PERF | `T*((1-f)+f/s)+interop` | 70 | 70 | PASS | CPU profile and interop overhead |
| [119](../archive/expanded-2026-12-29/pages/119.md) Hybrid tracking | VISION | `fps*D; fps/N*D+(fps-fps/N)*L` | 1200; 300 | 1200; 300 | PASS | Detection and tracking counts, lost targets, reacquisition |
| [121](../archive/expanded-2026-12-29/pages/121.md) Selective desktop | VISION | `W*H*f; W*H*f*4*fps/1e6` | 3.400704; 816.16896 | 3.4; 816 | PASS | Dirty-region union, full refreshes, actual bytes |
| [139](../archive/expanded-2026-12-29/pages/139.md) Local behavior | TURN | `N*(R+A); (1+replans)*R+N*A` | 2720; 920 | 2720; 920 | PASS | Plan reuse, per-effect validation and replan counts |
| [148](../archive/expanded-2026-12-29/pages/148.md) Action chunking | TURN | `N*(R+A); ceil(N/k)*R+N*A` | 5520; 1920 | 5520; 1920 | PASS | Chunk invalidation, effect verification and task latency |
| [159](../archive/expanded-2026-12-29/pages/159.md) Context | INFER | `active+retrieved; 1-selected/full` | 7000; 0.890625 | 7000; 0.891 | PASS | Tokenizer counts, retrieval recall, cache hits and TTFT |
| [175](../archive/expanded-2026-12-29/pages/175.md) Heterogeneous | INFER | `sum(stages); max(stages)+overhead` | 90; 50 | 90; 50 | PASS | Device placement, transfer, synchronization and critical path |
| [224](../archive/expanded-2026-12-29/pages/224.md) VRAM | INFER | `usage+additional; budget-projected` | 5.5; 0.5 | 5.5; 0.5 | PASS | DXGI budget, usage, peak transient allocation, headroom |
| [259](../archive/expanded-2026-12-29/pages/259.md) Pipeline overlap | TURN | `N*(R+A); R+A+(N-1)*max(R,A)` | 4000; 3100 | 4000; 3100 | PASS | Stage overlap, invalidated plans, authorization and actual elapsed time |

## Integration rules
Collect measured inputs at pinned SHA, fixed workload and hardware. Record baseline and candidate distributions and failures in evidence/RUNS.md. Report modeled and observed outputs separately. Require unchanged or improved correctness and authorization; never use theoretical speedup to skip verification. Reject negative times, invalid fractions, nonpositive speedup or chunk sizes, and incompatible units. VRAM budget is dynamic, not physical capacity; reserve transient allocations and recheck before admission. Pipeline overlap is valid only for independent stages; speculative preparation cannot dispatch effects. Use actual transfer counters rather than pixel volume as proof of bandwidth savings.
