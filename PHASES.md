# GODVIEW phase dashboard

![Four phases from research recovery to integrated optimization](visuals/branding/phase-map.svg)

## Open a checklist

| Phase | Work | Checklist |
|---|---|---|
| 01 | Recover and index original research | [285 page entries](phases/PHASE-01.md) · [Preservation gaps](archive/reconciliation/PHASE-01-GAPS.md) |
| 02 | Evaluate techniques and compatible alternatives | [Technique dispositions](phases/PHASE-02.md) · [Compatibility guide](engineering/COMPATIBILITY-AND-ALTERNATIVES.md) |
| 03 | Implement useful findings in the application | [Verified implementation view](phases/PHASE-03.md) · [Tutorials](engineering/tutorials/README.md) |
| 04 | Measure integrated performance | [Calculator checks](phases/PHASE-04.md) · [Run evidence](evidence/RUNS.md) |

## How to work through the list

1. Choose an unchecked item and open its linked [execution ledger](engineering/RESEARCH-EXECUTION-LEDGER.md) entry.
2. Read the linked source and [research hub](RESEARCH-HUB.md). Inspect the current application and compare alternatives.
3. Implement a useful change or record an evidence-backed disposition. Verify the relevant outcome.
4. Update the ledger with the revision, results, limits and next action. Check the item when its phase criteria are met.
5. Regenerate the views with `pwsh -NoProfile -File tools/Update-PhaseDashboard.ps1` and continue to the next item.

## How checks work

The ledger is the source of truth. Phase 01 checks page review. Phase 02 checks a completed technical disposition. Phase 03 checks production verification or verified existing behavior. Phase 04 checks measured calculator outcomes. A completed review does not establish a production improvement.

The preservation review has additional [original-source checks](archive/COMPLETENESS_GATE.md). Integrated testing also includes task success, latency, resource use and physical-device checks described in [Research to production](engineering/RESEARCH-TO-PRODUCTION.md).

Run `pwsh -NoProfile -File tools/Update-PhaseDashboard.ps1 -Check` to check that the views match the ledger.
