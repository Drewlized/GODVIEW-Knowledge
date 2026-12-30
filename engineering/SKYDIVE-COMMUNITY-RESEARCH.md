# Skydive community research

## Reading the evidence

The [OpenAI overview](https://openai.com/index/meet-skydive/) and [desktop help](https://help.openai.com/en/articles/20001745-using-skydive-on-mac-and-windows) describe observable interaction, including voice and text, early work, redirection and overlays. The discussion below contains individual reports and hypotheses. It cannot establish proprietary internals, performance on GODVIEW or a general user consensus.

| Source | Report or opinion | GODVIEW follow-up |
|---|---|---|
| [Freefall launch discussion](https://www.reddit.com/r/accelerate/comments/1ylk5bh/the_same_day_openai_released_skydive_someone/) | The post promotes an open-source voice and screen agent. Comments question its relative speed and speculate about model choice. | Compare matched end-to-end tasks and first action latency. Inspect the project documentation before adopting a design. |
| [Freefall project](https://github.com/walidboulanouar/freefall) | The project describes model choice, voice and screen streaming, and Windows preview support. These are maintainer claims. | Evaluate relevant ideas against the current Windows application and check licenses before reuse. |
| [Voice and cross-app experience](https://www.reddit.com/r/ChatGPTPro/comments/1ytcuqh/when_i_testdrove_skydive_i_accidentally_had_it/) | A user describes a conversational cross-app experience and difficulty reproducing it. | Test cross-app continuity and interruption. Distinguish voice output from screen feedback. |
| [Shared mouse concern](https://www.reddit.com/r/ChatGPT/comments/1yx5i4d/is_there_a_way_to_use_your_computer_while_skydive/) | A user reports competing for the pointer while the agent acts. | Measure user takeover and recovery with two displays. Document where input is shared. |
| [Slow connection report](https://www.reddit.com/r/ChatGPT/comments/1yozr7i/anyone_else_getting_the_slow_connection_warning/) | A user reports slow or stopped responses during connection warnings. | Measure delay and recovery under varied transport conditions. Separate network wait from inference and execution. |
| [Speed and resource discussion](https://www.reddit.com/r/OpenAI/comments/1yvlp0u/why_chatgpt_doesnt_co_ordinate_with_sky_dive/) | Participants disagree about speed and resource tradeoffs. | Measure task completion, CPU, memory and latency on the same workload. |
| [Fast native actions report](https://www.reddit.com/r/OpenAI/comments/1ywuj3u/i_made_skydive_23x_faster_on_macos_by_giving_it_a/) | A developer reports faster simple tasks with direct native actions. The claimed multiplier is anecdotal. | Compare supported native operations with visual interaction on matched tasks, including verification time. |

## Apply the findings

1. Start with the [observable scorecard](SKYDIVE-SCORECARD.md) and [application measurement protocol](https://github.com/Drewlized/Godview/blob/main/docs/skydive-scorecard/README.md).
2. Prioritize task completion and correct targeting. Measure response and interruption delay alongside failures.
3. Test one hypothesis at a time against the current app on the same workload. Record hardware, runtime, revision and limitations.
4. Keep a community claim labeled as unverified until a reproducible comparison supports it. Avoid assuming a public clone uses the same implementation as Skydive.

See [live interaction design](LIVE-INTERACTION-DESIGN.md) and the [execution ledger](RESEARCH-EXECUTION-LEDGER.md) for the implementation path.
