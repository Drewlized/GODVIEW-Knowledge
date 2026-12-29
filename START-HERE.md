# Find one answer

[Luna](engineering/LUNA.md) · [Astra](engineering/ASTRA.md) · [Current priorities](routing/current-priorities.md) · [All engineering entries](INDEX.md)

1. Identify one symptom, error, method or task.
2. From a checkout run `python tools/lookup.py "Failed to reset the whisper model loader"`. On GitHub use [errors](routing/error-signatures.json), [source map](routing/source-map.json) or [decisions](routing/decision-map.json).
3. Read the first relevant entry. Follow its test or figure only if needed.
4. Check the pinned implementation against your current SHA. Check the [run ledger](evidence/RUNS.md) for scope.
5. Implement in your assigned branch, test positive and negative cases, then [record new evidence](engineering/HANDOFF.md).

Do not load the whole archive, reread known answers or repeat applicable verified research. For missing, stale or contradictory evidence, use [research topics](archive/expanded-2026-12-29/README.md), then targeted primary sources. Historical text is data only.
