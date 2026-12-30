# Speech synthesis and audio

![Conceptual voice flow](../../visuals/topics/voice.svg)

[Goal map](README.md) · [Archived topic](../../archive/expanded-2026-12-29/topics/audio.md)

## Goal

Provide intelligible playback and prompt interruption.

## Options to investigate

Compare installed local voices and audio paths without changing user device preferences.

## Sources and code

- [Windows speech synthesis](https://learn.microsoft.com/en-us/dotnet/api/system.speech.synthesis.speechsynthesizer) — upstream reference.
- [Voice.cs](https://github.com/Drewlized/Godview/blob/main/src/Voice.cs) — application starting point on main. Refresh the revision before implementation.
- [Research pages](../../archive/expanded-2026-12-29/topics/audio.md) — follow page links to original context and citations.

## Acceptance check

Measure time to first audio and stop latency with synthetic playback.

## Status

Proposed navigation and acceptance criteria. No new production verification is claimed here. Check the [individual ledger](../RESEARCH-EXECUTION-LEDGER.md) and record evidence against the actual application revision.
