# Research lookup

## Find a topic

From the repository root, run `python tools/lookup.py "query" --limit 3` with a symptom, capability or source symbol. Open the returned path and check its evidence and status.

## Index files

| File | Purpose |
|---|---|
| [topics.json](topics.json) | Topic IDs, titles, symbols and paths |
| [error-signatures.json](error-signatures.json) | Known error phrases and topic routes |
| [source-map.json](source-map.json) | Source symbols and research routes |
| [decision-map.json](decision-map.json) | Decision routing |
| [Current priorities](current-priorities.md) | Current work priorities |

## Maintain routes

Keep stable IDs when updating entries. Check the corresponding topic guide and [engineering index](../INDEX.md), then run `python tools/check.py` from the repository root. Preserve original evidence and record the scope of verification.
