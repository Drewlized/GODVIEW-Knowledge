# ASR · Parakeet failures and rejected controls

**Separate acoustic errors from rejected commands. The historical Parakeet job failed even though the speech job passed. Its per-input cause is unverified.**

Speech recognition · EXPERIMENTALLY TESTED
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#4](https://github.com/Drewlized/Godview/pull/4) · [#13](https://github.com/Drewlized/Godview/pull/13) · P0-02

## Diagnosis

Check the managed parakeet directory for encoder.int8.onnx, encoder.int8.weights, decoder.int8.onnx, joiner.int8.onnx and tokens.txt. Check ggml-silero-v6.2.0.bin separately. The pinned sherpa.onnx package is 1.13.8. Log stage timings for VAD boundary, final decoder output, control comparison and authorization using synthetic case IDs.

## Implementation and alternatives

Replay fixed clean and noisy examples with silence, playback echo, clipping, packet gaps, late partials, corrections and negation. Compare raw and guarded decisions on identical inputs. Fence previous stream generations on cancellation. Use alternate recognizers in shadow evaluation until their false-action rate and rejection costs are known.

## Acceptance, limits and prior failures

Report WER and correct, rejected and wrong actions by command with denominators. Require zero wrong actions on the frozen controls and positive coverage of both mute and unmute. Never trade authorization for recall. Compare final p50/p95 and working set. Recheck missing raw artifact before attributing the old failure to a model.

## Evidence

[Voice.Decode](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L217) · [Voice.ReadWhisper](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L480) · [Voice.SameAudioControl](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L450) · [Streaming.Feed](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Streaming.cs#L43) · [ModelInstaller.InstallSpeechCoreAsync](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/ModelInstaller.cs#L94)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Figure 19](../archive/expanded-2026-12-29/figures/01-19.md)

Related · [WHISPER](WHISPER.md) · [AUDIO](AUDIO.md) · [TURN](TURN.md)

## Multilingual app requests

[GODVIEW at 0a32f08](https://github.com/Drewlized/Godview/commit/0a32f08e7b182879603349319c0fd2b882918d04) resolves complete localized app requests through the existing app routes. Examples include “¿puedes abrir la calculadora?” and “Could you abrir la calculadora?”. Unknown destinations, negations and compound requests remain unchanged.

Sixteen production-assembly text checks passed. Verify actual multilingual Whisper models, accents and code switching with recorded or live speech before closing P1-01.
