# R-217–221 — perception reliability and latency recipes
Source review 2026-12-29. Extends R-209–216; no application changes or measured results.

## Phase 01: verified documentation
- R-217 [Native UIA threading](https://learn.microsoft.com/windows/win32/winauto/uiauto-threading): separate UIA calls from UI thread; event handlers use MTA; remote element lifetime can depend on originating apartment.
- R-218 [Legacy OCR API](https://learn.microsoft.com/en-us/uwp/api/windows.media.ocr.ocrengine): installed languages, maximum image dimensions and word geometry are queryable. Check desktop packaging/runtime eligibility before adopting.
- R-219 [Windows App SDK OCR tutorial](https://learn.microsoft.com/en-us/windows/ai/apis/text-recognition): documented NPU-only API with polygon geometry and confidence. AI Dev Gallery exports C# examples. Do not assume GPU or CPU fallback from this API.
- R-220 [.NET channels tutorial](https://learn.microsoft.com/en-gb/dotnet/core/extensions/channels): bounded channels support overflow policies and dropped-item callback.
- R-221 [dotnet-trace](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-trace): EventPipe diagnostics; trace buffering can drop events, and blocking mode has version restrictions.

## Phase 02/03: production recipes
A. UIA worker: dedicated long-lived MTA thread, no WPF dispatcher waits. Subscribe/unsubscribe on owning worker. Convert remote objects to immutable local snapshots; include generation, bounds, process identity and timestamp. Reacquire before effects. If provider hangs, isolate in supervised helper process only if necessary; cancellation alone cannot interrupt arbitrary COM calls. Verify shutdown, provider exit, cross-bitness, mixed DPI, self-UI and stale elements.
B. OCR provider adapter: return text, polygons, coordinate transform, source, timestamp and optional confidence. Probe supported languages, dimensions and hardware. Tile oversized regions with overlap, deduplicate boundary words and transform coordinates back to desktop pixels. NPU route only on supported devices; legacy or separately licensed CPU OCR otherwise. Never invent confidence when unavailable. Test small fonts, scaling, multilingual text, scrolling and unknown regions.
C. Latest-frame ownership: capacity-one bounded queue with DropOldest and explicit dropped-frame disposal, synchronous continuations disabled. Producer transfers ownership only after successful write; consumer disposes in finally; drain on shutdown. GPU fence completion precedes resource reuse. Apply all incremental desktop deltas to a coherent snapshot BEFORE dropping replaceable semantic work; missing delta invalidates snapshot. Audio and action events are not replaceable frames: preserve continuity or invalidate stream, never silently drop. Test 60 Hz producer / 10 Hz consumer, resize, cancellation and device loss.
D. Instrumentation: emit monotonic timestamp and correlation/generation IDs at capture, enqueue, dequeue, OCR, model, target validation and effect confirmation. No screen text/audio in trace by default. Collect with dotnet-trace collect --process-id PID --providers Godview-Pipeline (proposed provider name, must implement first). Check tool version and lost events. Compare uninstrumented baseline to quantify tracing overhead.

## Phase 04: acceptance matrix
- UIA: no dispatcher stall attributable to synchronous UIA; stale element never actionable.
- OCR: report word error rate, target bounding-box IoU, unknown coverage and p95 latency per provider; do not pool different hardware.
- Queue: bounded resident frames, zero double-disposal, no missing delta accepted as coherent; p95 observation age under overload compared with FIFO baseline.
- Integrated: simultaneous voice and inference with scrolling, monitor resize and provider failure; report p50/p95/p99, resource peaks, dropped events and verified effects. No invented pass thresholds; use existing master specification provisional targets and paired baseline.
- Theoretical illustration: 60 Hz capture and 10 Hz semantic consumer accumulate 50 frames/s with unbounded FIFO. Capacity one prevents that backlog but does not bound inference duration or guarantee freshness.

## Compatibility and licensing
Windows APIs are platform capabilities, not permission to redistribute OS binaries or sample assets. Verify exact Windows SDK/App SDK, OS build, packaging and NPU requirements. .NET channels/diagnostics must match installed .NET 10 tooling; do not adopt prerelease APIs by accident. Review source/sample license at pinned revision before copying. No external dependency approved by this note. Original archive gaps, independent retrieval, runtime benchmarks and full licensing remain open.
