# Reproduction recipes

Use an isolated Windows x64 desktop and the .NET 10 Windows SDK. Start at the application repo root on the [pinned integration revision](https://github.com/Drewlized/Godview/commit/891f4d30df01198ff995c2a65cba5cbddb1741d6) unless a candidate is named. Inspect the checkout and dependency pins before running tests. Never point isolated fixtures at personal accounts.

## Settings and packaged startup

Use for [PREFS](../knowledge/PREFS.md) and [STARTUP](../knowledge/STARTUP.md). This framework-dependent build cannot establish self-contained packaging.

~~~powershell
dotnet publish src/DrewOrbit.csproj -c Release -r win-x64 --self-contained false -o artifacts/program
pwsh -NoProfile -File tests/Offline.ps1
dotnet run --project tests/system-quality/p018-production-path/preferences-ui-acceptance/PreferencesUiAcceptance.csproj -c Release -- artifacts/program
~~~

Stop on each nonzero exit. Capture the original failing stage before changing the fixture. Verify persisted state after reopen and distinct process IDs across restarts.

## Device and model acceptance

Only with operator consent on physical Windows hardware and installed verified assets. In the self-contained publish directory, run the [hardware harness](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AudioHardwareAcceptance.cs).

~~~powershell
.\DrewOrbit.exe --audio-hardware-acceptance
~~~

Select named devices and installed voice first. Follow the prompts for “pause stop cancel mute”, audible output and reconnect. Cancel on unintended routing. Report aggregate results only. For [WHISPER](../knowledge/WHISPER.md), separate checks before a synthetic decode in an isolated in-assembly test.

~~~csharp
// Proposed diagnostic fragment inside DrewOrbit, off the UI thread.
ct.ThrowIfCancellationRequested();
if (!ModelInstaller.WhisperKnown(id)) throw new ArgumentException("catalog");
if (!ModelInstaller.WhisperPresent(id)) throw new System.IO.FileNotFoundException("size");
if (!ModelInstaller.VerifyWhisper(id)) throw new System.IO.InvalidDataException("digest");
ct.ThrowIfCancellationRequested();
~~~

This does not load native code or replace factory lifetime guards. Avoid hashing every utterance. See [INSTALL](../knowledge/INSTALL.md).

## Staging

~~~powershell
dotnet run --project tests/app-updater/UpdateDiscovery.csproj -c Release
~~~

For [UPDATE](../knowledge/UPDATE.md), require rejection of corrupt and partial responses and retention of the previous file. Synthetic HTTP only. Never infer activation readiness.

## Candidate-only Windows comparisons

Use separate disposable checkouts with full history. Confirm the exact [run and SHA](../evidence/RUNS.md) first. For #20 publish Release as above and reproduce the native job. Preparation changes test sources in that checkout.

~~~powershell
python tests/native-scroll/prepare.py
pwsh -NoProfile -File tests/scroll/p0-11/NativeScroll.ps1 -DisposableSession -ComparisonOrder baseline-first
~~~

For #21 run the following on its own revision.

~~~powershell
pwsh -NoProfile -File tests/inference-load/Run.ps1
~~~

For #19 use the pinned matrix workflow on a disposable runner including its preparation steps. Single-display coverage leaves mixed-DPI unresolved. Compare direction, stale targets and cancellations before timings. Keep failed arms in the report.

## Effect admission

Generic pseudocode for [TURN](../knowledge/TURN.md), not a production lock or transaction.

~~~text
lease = snapshot(operation, revision, grant, target)
observation = verify(lease, cancellation)
if cancelled or stale(observation) or not consume_if_current(lease): stop
dispatch_once()
record_verified_effect_or_unknown()
~~~

Revoke during verification and after dispatch. A timeout leaves the outcome unknown. Reconcile before any new authorized action.
