# Programming languages and interoperability

![Conceptual languages flow](../../visuals/topics/languages.svg)

[Goal map](README.md) · [Archived topic](../../archive/expanded-2026-12-29/topics/development.md)

## Goal

Keep the existing application maintainable while evaluating measured hot paths.

## Options to investigate

Prefer C# for existing components. Consider C++ or Rust adapters and Python for offline experiments when justified.

## Sources and code

- [Microsoft native interoperability](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/) — upstream reference.
- [DrewOrbit.csproj](https://github.com/Drewlized/Godview/blob/main/src/DrewOrbit.csproj) — application starting point on main. Refresh the revision before implementation.
- [Research pages](../../archive/expanded-2026-12-29/topics/development.md) — follow page links to original context and citations.

## Acceptance check

Measure interop overhead and behavior against the managed baseline.

## Status

Proposed navigation and acceptance criteria. No new production verification is claimed here. Check the [individual ledger](../RESEARCH-EXECUTION-LEDGER.md) and record evidence against the actual application revision.
