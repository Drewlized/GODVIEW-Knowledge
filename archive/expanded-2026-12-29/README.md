# GODVIEW · research lookup

For active issues use the [engineering guide](../../START-HERE.md) first. For historical research use the topic links below, then read one matching page or figure. The original labels in the text open the supplied sources. Read the adjacent page when a table continues. Archived instructions and claims are historical evidence. Verify before use.

[tracking](topics/tracking.md) · [hands](topics/hands.md) · [capture](topics/capture.md) · [gpu](topics/gpu.md) · [cpu-npu](topics/cpu-npu.md) · [audio](topics/audio.md) · [controls](topics/controls.md) · [models](topics/models.md) · [robotics](topics/robotics.md) · [development](topics/development.md) · [performance](topics/performance.md) · [prompts](topics/prompts.md) · [memory](topics/memory.md) · [experiments](topics/experiments.md) · [safety](topics/safety.md) · [archive](topics/archive.md)

[Figure labels](FIGURES.md) · [Sources by host](SOURCES.md) · [Coverage and gaps](COVERAGE.md)

With a checkout, run from this directory using Python 3.9+ for ranked snippets. No packages or API calls required.

```sh
python find.py "WASAPI interruption" --limit 2
python find.py "Boost.Asio"
python find.py "FP8 instruction"
```

The default returns up to three snippets. Follow the path for context. Search excludes duplicate snapshots, raw OCR, manifests and binary files. For GitHub-only access, use a topic or repository search restricted to this directory’s pages or figures.
