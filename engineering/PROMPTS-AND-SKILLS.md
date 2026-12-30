# Prompts and reusable skills

## What improves results

Give the agent a specific outcome, relevant context, constraints and a way to check the result. Include a small example when format or judgment is difficult to describe. No single word reliably makes a model more capable. Compare prompts on representative tasks.

## Prompt patterns

| Need | Useful instruction | Check |
|---|---|---|
| Find research | Identify the relevant source pages and distinguish proposals from verified results. | Each claim links to evidence. |
| Implement a change | Inspect the current revision, compare compatible options and implement one bounded improvement. | The change addresses the stated outcome. |
| Improve speed | Measure the same workload before and after. Include failures and resource use. | Results use comparable conditions. |
| Handle a mismatch | Identify the exact incompatibility and compare an adapter, conversion and supported fallback. | The chosen path has measured benefits. |
| Explain uncertainty | State assumptions, missing evidence and what would resolve them. | Hypotheses remain labeled. |

## Example task prompt

```text
Goal: Improve one measurable GODVIEW speech-recognition outcome.
Context: Read the speech goal guide, its linked sources and the current Streaming.cs.
Work: Compare the existing path with a compatible alternative. Implement the smallest useful change.
Verification: Replay the same synthetic utterances and report command accuracy and finalization delay.
Deliver: Source revision, changed files, measured results, limitations and the next ledger entry.
```

## Reusable skills

Skills package a repeated workflow in a directory with a `SKILL.md` file. The description helps an agent decide when to load the instructions. Optional references and scripts can be included when useful.

- [Codex skill guide](https://learn.chatgpt.com/docs/build-skills) describes repository discovery under `.agents/skills`.
- [Claude Code skills](https://code.claude.com/docs/en/skills) describes Claude-specific discovery and options.
- [Agent Skills format](https://agentskills.io/home) explains the shared format.
- [GODVIEW research skill](../.agents/skills/godview-research/SKILL.md) provides a reusable research-to-implementation workflow.

Check the installed agent version and discovery rules. A ChatGPT custom GPT uses its own [instructions and knowledge configuration](https://help.openai.com/en/articles/8554397-creating-and-editing-gpts); repository files are not automatically available in every chat.

## Further reading

- [OpenAI prompt engineering](https://developers.openai.com/api/docs/guides/prompt-engineering)
- [Claude prompt engineering](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/overview)
- [OpenAI skills catalog](https://github.com/openai/skills)
- [Community prompting discussion](https://www.reddit.com/r/ChatGPTPromptGenius/comments/1qz2zqq) contains personal experiences. Treat them as hypotheses to test.

## Evaluate a prompt

Choose a small set of real task types and fixed inputs. Compare the original and revised prompt with the same model and settings. Record correctness, time, context size and failures. Keep a change only when the results support it.
