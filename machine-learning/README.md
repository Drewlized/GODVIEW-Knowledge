# Machine learning for GODVIEW

![Local adapter training workflow](../visuals/topics/training.svg)

![GODVIEW architecture](../visuals/architecture/system-map.svg)

This guide covers choosing, measuring and adapting models for the Windows assistant. The [system architecture](../engineering/SYSTEM-ARCHITECTURE.md) and [live interaction design](../engineering/LIVE-INTERACTION-DESIGN.md) describe how perception, speech and planning connect. Public descriptions of Skydive establish observable behavior. Its exact internals remain unknown.

## Choose a goal

| Goal | Guide | Check |
|---|---|---|
| Understand 500 tok/s | [Performance](PERFORMANCE.md) | Measure decode speed, first output and task success separately |
| Improve a local model | [Training](TRAINING.md) | Compare a held-out task set before and after adaptation |
| Try a small experiment | [Local LoRA example](examples/README.md) | Validate data and evaluate on a separate split |
| Compare providers and community advice | [Sources](SOURCES.md) | Check current licenses, provider terms and actual results |

## Work order

1. Define a task and collect permissioned examples with expected results.
2. Measure the current model on held-out cases with fixed hardware and settings.
3. Try prompting or retrieval for missing knowledge. Consider fine-tuning for a repeatable behavior gap.
4. Compare quality, latency, memory and failures. Keep the baseline if the candidate regresses.
5. Record the experiment and update the [execution ledger](../engineering/RESEARCH-EXECUTION-LEDGER.md) when a production finding is verified.

The examples are teaching fixtures. They do not establish production quality or an achieved speed.
