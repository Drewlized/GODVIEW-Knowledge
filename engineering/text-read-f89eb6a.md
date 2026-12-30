# T-152 and T-153 | Interrupted Windows text reads

[Selected text and target checks](https://github.com/Drewlized/Godview/commit/12f4369a38a9d7673831158b31096ae22352ebf8) and [OCR propagation](https://github.com/Drewlized/Godview/commit/f89eb6a7a42626d1089297e86db07ded182f97a5) build on c1af0af. Both checkpoints remain in progress.

## Recovered basis

[Perception layers](../archive/expanded-2026-12-29/ocr/01-23.txt) distinguish structural UIA reads from OCR. [Page 54](../archive/expanded-2026-12-29/pages/054.md) links queue bounds to latency and fresh observations. [Page 57](../archive/expanded-2026-12-29/pages/057.md) combines backpressure and freshness. These sources do not prescribe the following Windows implementation.

## Engineering adaptation

Previously a running selection call could outlast interruption while its caller waited. Visible OCR timed out only at the caller. A copy could wait at TaskCheckpoint after checking the target. ScreenText now checks Desktop.Target after reading and again after that hold before CopyText.Commit. This checks the window handle only and cannot detect changed text within the same window.

BoundedTextReader uses separate admission for each path so one stalled provider cannot block the other. With capacity one and zero waiting slots, N additional arrivals during a stall predict N rejections and zero additional workers per path. Explicit copy requests must never replace each other silently. The existing five-second OCR budget now also applies to selections. The linked token reaches DetailReader lane acquisition and tile checks. Native calls may remain blocked indefinitely and retain their slot until return. See [Microsoft UIA threading](https://learn.microsoft.com/en-us/dotnet/framework/ui-automation/ui-automation-threading-issues) and [WaitAsync examples](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync).

## Focused evidence

Windows Release build with GodviewLocal=true passed with zero errors or warnings. Run dotnet run --project tests/selection -c Release. Production helper with blocked stub, two runs of 32 overlapping arrivals each, 64 predicted and 64 rejected. Both resumed fresh reads. Single elapsed samples were 1.64 ms for caller cancellation and 157.61 ms for a shortened 150 ms timer. Async stub observed cancellation. No before/after speedup inferred. Real UIA stalls, clipboard focus changes during a pause, native OCR latency and dispatch queue acceptance remain open.
