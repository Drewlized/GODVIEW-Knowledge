# PERF · Profile latency without losing accuracy

**Compare matching workloads. Attribute queue age, service time and effect verification separately before optimizing any stage.**

Performance and testing · PROPOSED
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#13](https://github.com/Drewlized/Godview/pull/13) · P0-16 · P0-18

## Diagnosis

An end-to-end slowdown can come from a stale image queue, worker load, UI dispatcher delay or an outlier in a native provider. An improved median can hide a worse p99. PR #21 provides an example. PR #20 separates cheap helper reads from complete commands.

## Implementation and alternatives

Use a monotonic clock, stable operation IDs and one fixed fixture seed. Tag cold and warm paths. Record CPU time, private bytes, working set, VRAM, GC, UI queue delay, first audio, first token and final verified effect. Measure idle, active and sustained mixed workloads. Bound replaceable visual snapshots, preserve ordered audio continuity and never discard cancellation or authorization events.

## Acceptance, limits and prior failures

Alternate baseline and candidate. Use the same hardware, driver, power policy, model and prompt. Report raw sample counts and error counts as well as p50, p95 and p99 when supported. Reject wrong actions, higher false activations, leaked workers or a worsening tail beyond a declared budget. Use exact paired differences rather than extrapolating SDK throughput to application performance.

## Evidence

[Brain.Complete](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Brain.cs#L494) · [AudioHardwareAcceptance.ProfileContentionAsync](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AudioHardwareAcceptance.cs#L107) · [Live.Understand](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Live.cs#L85)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Dispatcher · WPF fundamentals](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model?view=netdesktop-7.0) · [Figure 25](../archive/expanded-2026-12-29/figures/01-25.md)

Related · [INFER](INFER.md) · [SCROLL](SCROLL.md) · [AUDIO](AUDIO.md)

## Windows motion preferences

[9588045d451a780f6d56f60f5a151d7002e10a73](https://github.com/Drewlized/Godview/commit/9588045d451a780f6d56f60f5a151d7002e10a73) adds a saved option to follow Windows animation settings. With client-area animations disabled, the orb holds its phase and redraws on state changes, while edge and label motion is reduced. [Microsoft's property](https://learn.microsoft.com/en-us/dotnet/api/system.windows.systemparameters.clientareaanimation?view=windowsdesktop-10.0) and [change event](https://learn.microsoft.com/en-us/dotnet/api/system.windows.systemparameters.staticpropertychanged?view=windowsdesktop-10.0) provide the platform signals. The Windows offline suite passed 243 checks and the published settings UI test passed save and restart. Test live OS changes and rendering on physical displays before closing P0-18.
