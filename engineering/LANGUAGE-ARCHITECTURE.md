# Language choices and measurement

## What is known

OpenAI's [Skydive overview](https://openai.com/index/meet-skydive/) identifies supported desktop platforms and describes behavior. It does not publish a language breakdown. The implementation language of the service or model cannot be inferred from a user interface.

## Candidate layers

| Layer | Plausible choices | Basis and limits |
|---|---|---|
| macOS desktop integration | Swift or Objective-C, with native frameworks | [ScreenCaptureKit](https://developer.apple.com/documentation/ScreenCaptureKit?language=objc) exposes screen and audio streaming. This does not identify Skydive's language. |
| Windows integration | C# or C++ with Windows APIs | [Windows Graphics Capture](https://learn.microsoft.com/en-us/windows/apps/develop/media-authoring-processing/screen-capture) exposes capture APIs. [C++/WinRT](https://learn.microsoft.com/en-us/windows/apps/develop/cpp-winrt/) is one native access path. |
| Media and inference | Native libraries, GPU runtimes and model serving | Language choice varies by runtime and device. The model's computation spans libraries and hardware. |
| Orchestration | Several languages are possible | Public product behavior does not identify the service implementation. Choose interfaces by reliability and measured latency. |

These are design options. A percentage for Skydive would require its source or a clearly defined measurement that is currently unavailable.

## Measure GODVIEW source

Run `node tools/language-size.cjs` in the [application repository](https://github.com/Drewlized/Godview). It counts committed files under `src` by extension using Git blob byte lengths and line counts. It excludes other directories and unrecognized extensions. At revision `8cfa3bcc699a913916d3b1719000679370f9090a`, the source snapshot contained 1,433,097 C# bytes across 114 files and 41,229 XAML bytes in one file. That is 97.20% C# and 2.80% XAML by counted bytes. XAML is UI markup.

[GitHub Linguist](https://github.com/github-linguist/linguist/blob/main/docs/how-linguist-works.md) calculates repository language percentages from code bytes with its own classification and exclusions. Its percentages can differ from this scoped count. Neither measure shows runtime time, importance or CPU and GPU usage. Measure those with stage timings and profiling on representative tasks.
