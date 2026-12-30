# Voice and Windows controls | 7a6ce41

[Integration](https://github.com/Drewlized/Godview/commit/ddd374f8aad775d34109c8df42b1abb30c243d73) merged the selected-text and OCR fixes with the saved voice edits and onset probe. English, translated and recovered speech now carry the intended window through delayed processing. The probe was preserved without rerunning model comparisons.

## Recovered evidence

[Page 54](../archive/expanded-2026-12-29/pages/054.md) and its [diagram](../archive/expanded-2026-12-29/figures/01-25.md) illustrate 60 arrivals/s minus 20 completions/s over ten seconds, or 400 backlogged frames without a bound. [Page 226](../archive/expanded-2026-12-29/pages/226.md) recommends checking moving windows at dispatch. Implementation references include [Channels overflow modes](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels) and [Windows input constraints](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-sendinput).

## Application changes and observed results

[11bc714](https://github.com/Drewlized/Godview/commit/11bc7142c7ea3f32d8965ad4f408fc1d0ff70bd1) and [7a6ce41](https://github.com/Drewlized/Godview/commit/7a6ce41458bacd8c165b5a184fd9e9917ebd1466) adapt the research to the existing Windows application.

* T-154. The existing capacity-one DropOldest channel predicts one pending observation during a provider stall. In the fixture the previous waiter returned empty and the newest returned fresh. Only two provider calls ran including the blocked one. Old observations now expire even without a replacement. Explicit commands are never dropped by this channel.
* T-156. Numbering and pointing guides use one dedicated admission slot independent of preview reads. An isolated inspection skips WindowList and DescribeView and no longer resets the global action view. A second real fixture scan preserved the first choice. This isolates state and admission, without assigning OS thread priorities.
* T-157. The remaining label budget is 900 ms minus age, or about 80 ms for the injected 820 ms age. Completion was observed within the 500 ms assertion while the first provider remained blocked. This proves expiration before release, not exact timer precision. Numbering passes a five-second deadline into traversal. An in-flight native call can still retain its slot.
* T-160. Numbered choices validate a private snapshot, publish only if the observed generation still owns the view, and recheck after description and before input. Execute resolves the ID against its captured view. Forget rejected the old choice. Delayed scroll rejected a replacement window. Immediate and queued display descriptions now share the same binding rule.

One Windows private desktop run with GODVIEW_VERIFY_CAPTURE=1 and tests/Offline.ps1 passed 260 assertions. UIA retirement took 0.332 ms in one sample. Capture-to-label latency across 32 frames was 6.251 ms p50, 9.262 ms p95 and 9.586 ms p99. These are fixture measurements without a paired performance baseline. No 60 Hz workload, physical microphone acceptance, real user click or global dispatch coverage is claimed. All four rows remain open for broader integration.
