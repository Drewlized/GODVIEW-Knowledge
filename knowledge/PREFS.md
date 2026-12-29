# PREFS · WPF settings close and persistence regression

**Use the known WPF HWND and a bounded dispatcher barrier before reading close state. Verified scope is the isolated preferences fixture.**

Luna · Interface · VERIFIED IN GODVIEW  
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#13](https://github.com/Drewlized/Godview/pull/13) · P0-18 · GV-P0-18-UIA-01

## Diagnosis

The earlier harness enumerated desktop children and raced queued UIA actions. A failed window lookup could resemble a production close bug. The corrected fixture isolates the data root and checks a known live window. Keep application and test failures separate.

## Implementation and alternatives

Publish Release. Run the preferences acceptance command in the recipes. Hold the preferences file exclusively, invoke Done and Quit separately, await the dispatcher barrier, then verify the same window remains visible. Release the lock, retry and confirm persistence after reopen. Dispose handles on timeout and isolate model fixtures from user settings.

## Acceptance, limits and prior failures

Require a positive close after release, a blocked close while locked and no writes beyond the fixture. One Windows run reported audio write 19.408 ms and UI save 82.985 ms. These are individual measurements, not percentiles. Arbitrary sleeps do not synchronize queued input. Preserve the regression in integrated testing.

## Evidence

[Preferences.ResolveSavedVoice](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Preferences.cs#L59) · [AppPaths.UseIsolatedLocalDataRoot](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AppPaths.cs#L14) · [Popup.Main](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Popup.cs#L24)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Dispatcher · WPF fundamentals](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model?view=netdesktop-7.0)

Related · [STARTUP](STARTUP.md) · [PLAYBACK](PLAYBACK.md) · [UPDATE](UPDATE.md)
