# Research to production

## Objective

Turn the preserved GODVIEW research into useful, measurable Windows assistant improvements. Work through one actionable finding at a time, using the current application revision and the relevant source links. Keep research proposals, implementation and verified outcomes distinct.

## Start with the evidence

The supplied 285-page print matches the archived edition by SHA-256 `256ee3859272329317733cc1d5091c3435b510598b9c04122e73bd69b2f3dc7c`. The [reading archive](../archive/expanded-2026-12-29/README.md) contains page transcriptions, figures and links to PDF sections. The [coverage notes](../archive/expanded-2026-12-29/COVERAGE.md) describe omissions and limitations. Preserve the original material and avoid publishing private screenshots.

Use the [goal map](goal-map/README.md) for a topic and its adjacent sources. Use the [individual execution ledger](RESEARCH-EXECUTION-LEDGER.md) for the disposition of each technique. The map is a navigation layer, not a claim that every finding has been implemented.

## Phase 01 — Recover and organize

1. Compare the supplied edition with the [preservation review](../archive/COMPLETENESS_GATE.md).
2. Follow [figure references](../archive/expanded-2026-12-29/FIGURES.md) and [source links](../archive/expanded-2026-12-29/SOURCES.md) when a page is unclear.
3. Record missing originals or inaccessible sources explicitly. Label reconstructed explanations and preserve earlier editions.

## Phase 02 — Select an actionable finding

1. Find the topic in the [goal map](goal-map/README.md) or search the [engineering index](../INDEX.md).
2. Read the relevant original page and its upstream source. Check versions, hardware and compatibility.
3. Inspect the current application source and the [existing ledger entry](RESEARCH-EXECUTION-LEDGER.md). Reuse verified work where applicable.
4. Choose a concrete user outcome and the smallest compatible implementation. Use the [calculator bridge](PHASE-02-CALCULATORS.md) for estimates and record its assumptions.

## Phase 03 — Implement one vertical slice

1. Change the application code on a candidate branch. Preserve working fallbacks and existing user settings.
2. Run a focused positive case and a relevant negative case. Measure the outcome on an isolated fixture.
3. Record the application commit, files, test scope, results, limitations and next action in the individual ledger.
4. Continue to the next finding. Use broader regression checks at integration checkpoints or when a change affects shared behavior.

## Phase 04 — Optimize the integrated experience

1. Compare baseline and candidate on the same hardware and workload.
2. Measure task success, latency distribution and resource use. Separate predicted savings from observed results.
3. Investigate regressions and retain a working fallback. Record remaining physical-device or model checks.
4. Update the [run evidence](../evidence/RUNS.md) and the relevant ledger entries with exact revisions.

## Skydive reference

The [OpenAI overview](https://openai.com/index/meet-skydive/) and [help article](https://help.openai.com/en/articles/20001745-using-skydive-on-mac-and-windows) describe voice or text requests, screen interaction and user redirection. Use these observable behaviors as design references. The public descriptions do not establish a particular internal capture rate, model architecture or tracking algorithm. Treat such designs as hypotheses and test them independently.
