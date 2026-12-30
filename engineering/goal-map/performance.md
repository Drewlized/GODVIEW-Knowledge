# Performance and scheduling

![Conceptual performance flow](../../visuals/topics/performance.svg)

[Goal map](README.md) · [Archived topic](../../archive/expanded-2026-12-29/topics/performance.md)

## Goal

Keep the interface responsive during inference and background work.

## Options to investigate

Profile stages before changing scheduling. Compare bounded queues and cancellation behavior.

## Sources and code

- [Microsoft WPF threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model) — upstream reference.
- [LivePlanner.cs](https://github.com/Drewlized/Godview/blob/main/src/LivePlanner.cs) — application starting point on main. Refresh the revision before implementation.
- [Research pages](../../archive/expanded-2026-12-29/topics/performance.md) — follow page links to original context and citations.

## Acceptance check

Measure interface stalls and p50 and p95 latency on identical workloads.

## Status

Proposed navigation and acceptance criteria. No new production verification is claimed here. Check the [individual ledger](../RESEARCH-EXECUTION-LEDGER.md) and record evidence against the actual application revision.
