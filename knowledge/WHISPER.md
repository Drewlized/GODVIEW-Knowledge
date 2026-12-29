# WHISPER · Whisper model loader or reset failure

**Separate model selection, file integrity, native load and disposal. The reset wording is a routing example. No stack trace establishes its cause.**

Luna · Speech recognition · UNVERIFIED  
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#13](https://github.com/Drewlized/Godview/pull/13) · P0-02

## Diagnosis

On win-x64 confirm Whisper.net and Whisper.net.Runtime both resolve to 1.9.6 in the published package. Record exception type, inner exception and failing stage. Do not record audio. Default uses tiny.en for en and large-v3-turbo otherwise. SupportsWhisperModel accepts more IDs than the verified installer, which lists tiny.en, small.en and large-v3-turbo. The .en variants require English.

## Implementation and alternatives

Resolve ggml-<id>.bin using VoiceAsset in the managed voice root and check whether a legacy file was selected. WhisperPresent checks size. VerifyWhisper checks the digest on a cache miss. Reinstall invalid weights through Audio settings. For verified weights, isolate one cold factory open and decode in a clean published process. Then test serialized switching under whisperGate and await WhisperClosed during shutdown. Record VAD factory errors separately.

## Acceptance, limits and prior failures

Compare cold, warm and interrupted switches A→B→A. Reject wrong language, truncated weights and same-size corruption before native use. Expect no disposed-object race or accumulating factories. Measure startup and peak RSS. A size-only check cannot establish integrity. Reinstalling weights cannot repair a missing native runtime. The loader error remains unresolved without a reproducer.

## Evidence

[Voice.ChosenWhisper](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L37) · [Voice.ProcessWhisper](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L469) · [ModelInstaller.WhisperKnown](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/ModelInstaller.cs#L80) · [ModelStore.VoiceAsset](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/ModelStore.cs#L17) · [AudioSetup.ModelStatus](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AudioSetup.cs#L129)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Whisper.net project · check against 1.9.6](https://github.com/sandrohanea/whisper.net) · [Figure 19](../archive/expanded-2026-12-29/figures/01-19.md)

Related · [INSTALL](INSTALL.md) · [ASR](ASR.md)
