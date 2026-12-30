# Model speed and responsiveness

## What tok/s means

Tokens per second measures a rate of token processing. A token may be a word fragment, punctuation or another unit defined by a tokenizer. Decode speed is generated tokens divided by decode seconds. For example, 100 generated tokens in 2 seconds is 50 tok/s. A 500 tok/s decode rate would generate 100 tokens in about 0.2 seconds under the measured conditions. It is an aspiration, not a universal guarantee.

Prompt processing and generation have different rates. Time to first content includes other work such as prompt processing, model startup or transport. A fast decode rate does not guarantee a fast first action or correct task completion.

## Measure GODVIEW

The application reads the local llama.cpp server's reported predicted token count and duration when provided. Settings usage details show the last decode rate, first content and total latency. Missing server timings remain unavailable. Stream chunks and characters are not tokens. Cloud rates are not inferred from local measurements.

1. Use the same task set, model, quantization, runtime, context length and hardware for each run.
2. Separate cold startup from warm requests. Record input size, decode rate, first content, total time, task success and memory.
3. Compare p50 and p95 latency across repeated representative runs. Record sample count and failures.
4. Test smaller routing models, supported GPU placement, prompt caching, shorter context and bounded work. Change one variable at a time.
5. Compare quantization choices on quality and memory as well as speed. Hardware and runtime support determine results.

Use [the analysis tool](tools/summarize-runs.cjs) on local JSONL measurements. Each row needs `model`, `hardware`, `workload`, `mode` (cold or warm), `tokens`, `decode_ms`, `first_ms`, `total_ms` and `success`. Report the exact runtime and settings alongside the results. Synthetic examples are not benchmarks.

The [llama.cpp benchmark](https://github.com/ggml-org/llama.cpp/blob/master/tools/llama-bench/README.md) distinguishes prompt processing and generation. Its measurements omit some application overhead. See also [Hugging Face inference optimization](https://huggingface.co/docs/transformers/main/llm_optims).
