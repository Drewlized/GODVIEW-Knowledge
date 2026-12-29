# STARTUP · Windows startup, preview isolation, idle and restart

**Distinguish a framework-dependent build, a self-contained candidate and an installed model environment. Compare baseline and candidate under the same fixture.**

Luna · Packaging and testing · EXPERIMENTALLY TESTED  
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#13](https://github.com/Drewlized/Godview/pull/13) · P0-18

## Diagnosis

The integration workflow tests launch, quit and restart. Offline.ps1 uses disposable settings and stops before model-dependent checks. A hosted Paint catalog discrepancy can change results independently of code.

## Implementation and alternatives

Record exact publish flags, package hash, OS image, runtime, fixture catalog and model inventory. Run three cold launch/idle/quit/restart cycles per variant. Timestamp visible HWND and first usable input separately. Sample idle CPU, working set, handles and child processes. Cancel startup mid-model-load and verify worker exit before relaunch.

## Acceptance, limits and prior failures

Require no orphan processes, repeatable idle state and no writes outside the test root. Preserve the original failing offline evidence alongside the matched synthetic run. Report raw samples for three cycles instead of tail percentiles. Shell startup alone cannot prove audio, inference, updates or clean installation.

## Evidence

[Popup.Main](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Popup.cs#L24) · [AppPaths.UseIsolatedLocalDataRoot](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AppPaths.cs#L14) · [Brain.Prepare](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Brain.cs#L189)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Dispatcher · WPF fundamentals](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model?view=netdesktop-7.0)

Related · [PREFS](PREFS.md) · [AUDIO](AUDIO.md) · [UPDATE](UPDATE.md)

## Local preview isolation on 2026-12-29

At local application revision eb92ce62df0f65f993f3792244964cd07e8c56ac, check the running process path first. The installed executable and a separately extracted preview contained the same Local\DrewOrbit.Main.2026 identifier. The active preview lacked an adjacent engine and there was no managed runtime. Weights beside a different executable are outside its search path. A second launch can signal the existing process instead of starting the selected binary. This explains a missing-engine path, without establishing a crash in the installed copy.

Publish with .NET 10 and -p:GodviewLocal=true for a separate development mutex, events and LocalProfile under the writable publish directory. Keep that directory private. Never distribute a used profile. The standard build retains its original identity. In the local build, --prepare-local uses the pinned installer for Vulkan, Zipformer, Kokoro and Parakeet. Provision verified VAD, Whisper and model/projector files separately. A private Windows desktop run observed two tray-ready signals and clean exits while the original preview remained running. Next check physical endpoints with owner consent.
