# PLAYBACK · Silent playback and natural interruption

**Diagnose voice availability, generation and device output separately. An available speaker cannot establish that the saved voice exists.**

Voice synthesis · PROPOSED
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#13](https://github.com/Drewlized/Godview/pull/13) · P0-02

## Diagnosis

Check the selected identity against IsVoiceAvailable. Inspect kokoro-multi-lang-v1_0 for model.onnx, voices.bin, tokens.txt and espeak-ng-data/en_dict. For Piper check piper.exe, selected model and speaker ID. Preserve a missing saved identity for recovery. Never silently change audio endpoints.

## Implementation and alternatives

Use a synthetic sentence and timestamp request, first PCM, first output and final drain. Interrupt during generation and again while buffered. Cancel the old playback producer, discard its queued PCM and block late callbacks by turn ID. Preserve the new microphone turn. Compare warm reuse with a cold synthesizer before adding another cache.

## Acceptance, limits and prior failures

Require audible playback on the selected output with an operator, no stale audio after cancellation and successful next-turn synthesis. Record stop latency, underruns and peak memory. A populated picker and generated waveform do not prove audible output. Watch playback reference alignment without changing external filters.

## Evidence

[Voice.LoadKokoro](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L57) · [Voice.PiperSettings](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L886) · [Voice.SpeakAsync](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L629) · [Voice.StreamPcm16](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L911) · [Preferences.ResolveSavedVoice](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Preferences.cs#L59) · [Live.SpeechTurn](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Live.cs#L85)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Figure 19](../archive/expanded-2026-12-29/figures/01-19.md)

Related · [AUDIO](AUDIO.md) · [TURN](TURN.md) · [INSTALL](INSTALL.md)

## Echo-delay search measurement

[65f7bdf0ebec85952f9a67d03d7113310169e7be](https://github.com/Drewlized/Godview/commit/65f7bdf0ebec85952f9a67d03d7113310169e7be) searches wide echo-delay ranges with SIMD lanes. Close or threshold-adjacent candidates and unsupported hardware retain the exact scan. The isolated 512-sample benchmark measured 0.33 ms versus 0.51 ms on one Windows machine. Eighteen synthetic cases and 227 Windows offline checks passed. Measure actual echo suppression, double talk, recognition and CPU before closing P0-03. [.NET SIMD guidance](https://learn.microsoft.com/en-us/dotnet/standard/simd) explains the portable vector API.
