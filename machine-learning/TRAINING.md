# Improving a model

## Choose the intervention

| Need | Start with | Limitation |
|---|---|---|
| New facts or changing documents | Retrieval with source references | Retrieval quality and context size matter |
| Better format or repeatable decisions | Prompt examples and a held-out evaluation | Prompt changes can fail on unfamiliar inputs |
| Consistent task-specific behavior | Supervised fine-tuning or LoRA | Requires suitable weights, data, compute and evaluation |
| Lower memory use | Supported quantization | Quality and latency can change |
| Smaller model learning a task | Distillation with authorized examples | Teacher rights and task coverage matter |

LoRA trains small adapter parameters while keeping base weights frozen. QLoRA combines quantized base weights with adapter training where the hardware and runtime support it. Neither guarantees general intelligence or faster generation. Free weights still require hardware, electricity and compliance with the model license.

## Practical experiment

1. Choose an open-weight model with a license that permits the intended use. Check its model card and files. [Qwen3-0.6B](https://huggingface.co/Qwen/Qwen3-0.6B) is a small text-only example.
2. Collect consented, reviewed examples of a bounded task. Keep related examples in the same split and reserve unseen scenarios for evaluation. Remove secrets and personal information.
3. Measure the base model with a fixed prompt and held-out examples. Track correctness, latency and failure cases.
4. Train an adapter on the training split only. The [local example](examples/README.md) demonstrates the workflow using synthetic text.
5. Compare the base and adapter on the same held-out cases, including unrelated tasks. Reject regressions and keep the base available.
6. For GODVIEW integration, verify runtime compatibility and conversion separately. A Transformers adapter is not automatically a usable llama.cpp GGUF model.

## Stronger models

ChatGPT, Claude and Grok can help review examples or evaluate ideas when their applicable terms and data handling permit it. Using outputs as training material requires checking the current agreement, intended use and any exceptions. OpenAI's [usage policies](https://openai.com/policies/usage-policies/) restrict training material for competing alternatives. Anthropic's [commercial terms example](https://www-cdn.anthropic.com/471bd07290603ee509a5ea0d5ccf131ea5897232/anthropic-vertex-commercial-terms-march-2024.pdf) also restricts competing-model training. Check [xAI's terms](https://x.ai/legal) for the applicable service before use. Access to a chatbot does not grant its weights or training rights.

Prefer original, licensed or explicitly authorized examples. Review any permitted teacher-generated examples for correctness and diversity. Consult current terms for each provider and deployment before collecting or sending data.
