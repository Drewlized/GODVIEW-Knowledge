# Sources and reading

| Source | Use |
|---|---|
| [Hugging Face PEFT](https://huggingface.co/docs/peft/index) | Adapter methods and model compatibility |
| [TRL 0.27 PEFT integration](https://huggingface.co/docs/trl/v0.27.0/en/peft_integration) | Supervised adapter training workflow |
| [TRL SFT trainer](https://huggingface.co/docs/trl/v0.27.0/en/sft_trainer) | Dataset formats and training configuration |
| [Qwen3-0.6B model card](https://huggingface.co/Qwen/Qwen3-0.6B) | Example text model and license |
| [llama.cpp server](https://github.com/ggml-org/llama.cpp/blob/master/tools/server/README.md) | Local response timing fields |
| [OpenAI distillation overview](https://openai.com/index/api-model-distillation/) | Historical description of provider-specific distillation |
| [OpenAI usage policies](https://openai.com/policies/usage-policies/) | Current restrictions and exceptions |
| [Anthropic commercial terms example](https://www-cdn.anthropic.com/471bd07290603ee509a5ea0d5ccf131ea5897232/anthropic-vertex-commercial-terms-march-2024.pdf) | Example agreement, verify the current applicable terms |
| [xAI legal](https://x.ai/legal) | Check terms for the selected service |

## Community observations

In a [LocalLLaMA discussion](https://www.reddit.com/r/LocalLLaMA/comments/1sq816a), participants describe overfitting and recommend evaluation before increasing data. In [another discussion](https://www.reddit.com/r/LocalLLaMA/comments/1ohcd1m), a contributor reports domain-specific improvements with limited out-of-domain change. These are self-reported anecdotes. Reproduce a relevant comparison on GODVIEW data before drawing conclusions.
