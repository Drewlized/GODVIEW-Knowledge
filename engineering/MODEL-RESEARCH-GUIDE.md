# Model research guide

## Compare options

| Source | What to inspect | GODVIEW application |
|---|---|---|
| [OpenAI model catalog](https://developers.openai.com/api/docs/models) | Available API models and capabilities | Compare task fit and published limits for an explicitly selected cloud option. |
| [Claude model overview](https://platform.claude.com/docs/en/models/overview) | Model capabilities and supported features | Compare a cloud candidate on the same task set. |
| [Gemini model catalog](https://aistudio.google.com/docs/models) | Supported inputs and model options | Check multimodal support and version constraints. |
| [Hugging Face Transformers](https://huggingface.co/docs/transformers/index) | Model loading and architectures | Investigate local candidates and their model-specific requirements. |
| [llama.cpp multimodal guide](https://github.com/ggml-org/llama.cpp/blob/master/docs/multimodal.md) | Supported local models and projectors | Compare with the pinned GODVIEW runtime. |
| [Windows ML guide](https://learn.microsoft.com/en-us/windows/ai/new-windows-ml/get-started) | ONNX setup and provider choices | Evaluate supported hardware placement on Windows. |

## Check where a model comes from

Apply these rules before downloading, loading or recommending any model:

1. **Blocked accounts:** never download or load anything from the Hugging Face accounts `Mir2k` and `timdedid`, including copies of their models published elsewhere.
2. Use the original publisher, or a well-established converter such as the runtime's own project. A familiar model name on an unknown account is not enough.
3. Pin the exact repository revision (commit hash). Do not use `main`, because its files can change.
4. Record the expected SHA-256 from the publisher and check the downloaded file against it before loading. A matching hash proves the file is the one selected. It does not prove the publisher is safe.

Source for rule 1: a video report supplied by the person who owns this project on 30 December 2026. It names five models from those accounts as malware. The report was not independently verified here, and the files were not downloaded or inspected. Keep the block unless that person lifts it.

## Record a comparison

1. Pin model identity, runtime version, hardware and input format.
2. Use the same representative speech, vision or text tasks for each candidate.
3. Record task accuracy, time to first output, total latency, memory and failures.
4. For cloud candidates, record pricing and data handling terms from the provider before proposing integration. Obtain user consent before sending user content.
5. Keep the working local path and document fallback behavior.

Model availability and prices change. Recheck the provider documentation before making a decision. A model name alone does not establish compatibility or performance.

## Further reading

The [OpenAI latency guide](https://developers.openai.com/api/docs/guides/latency-optimization) describes ways to investigate response time. Compare suggestions with the actual workload. See [Compatibility and alternatives](COMPATIBILITY-AND-ALTERNATIVES.md) for GODVIEW integration boundaries.
