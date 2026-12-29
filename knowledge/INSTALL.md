# INSTALL · Model downloads and runtime integrity

**Resolve managed and legacy paths before replacing files. Separate speech weights, voice packs and the local generation runtime.**

Luna · Installation · PROPOSED  
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#13](https://github.com/Drewlized/Godview/pull/13) · [#21](https://github.com/Drewlized/Godview/pull/21) · P0-16

## Diagnosis

Managed assets reside under the app data root in Drew Orbit/Models. VoiceAsset can fall back beside the executable. Engine runtime uses engine/runtime-b13805. A successful application publish alone supplies no model weights. Inspect catalog identity, free space, expected length and pinned digest before download.

## Implementation and alternatives

Trace the partial offset, Range response and final verification in Download. Exercise ignored ranges, 416, disconnect, cancellation, duplicate installers, corrupt bytes and a locked destination with a deterministic HTTP handler. Keep cancellation active during body reads. For archives verify selected members and refuse out-of-root writes before promotion. Retain the last usable installation until replacement passes.

## Acceptance, limits and prior failures

Compare fresh and resumed byte counts and time to readiness. Require byte-identical output and a cold verified load after restart. Reuse a verified partial when valid. Blind append, trusting size alone or mixing the updater’s full-package policy with resumable model downloads is unsafe. Check license and pinned provenance for each new runtime.

## Evidence

[ModelInstaller.Download](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/ModelInstaller.cs#L127) · [ModelInstaller.InstallArchive](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/ModelInstaller.cs#L101) · [ModelInstaller.InstallEngineRuntimeAsync](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/ModelInstaller.cs#L139) · [ModelStore.ManagedRuntimeRoot](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/ModelStore.cs#L11) · [ModelSafety.VerifyAndPin](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/ModelSafety.cs#L81)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Response completion · .NET 10](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcompletionoption?view=net-10.0) · [Figure 24](../archive/expanded-2026-12-29/figures/01-24.md)

Related · [WHISPER](WHISPER.md) · [INFER](INFER.md) · [UPDATE](UPDATE.md)
