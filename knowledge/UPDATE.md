# UPDATE · Verified staging and rollback blocker

**Keep staging separate from activation. Discovery and verified download exist. Activation and rollback remain blocked on owner inputs.**

Luna · Updater and release trust · PROPOSED  
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#13](https://github.com/Drewlized/Godview/pull/13) · P0-19 · GV-P0-19-UPDATE-01

## Diagnosis

Obtain the R8/R9 source archive and checksum if available, trusted release identity, canonical install root and data ownership policy. A digest supplied with a release cannot independently identify the trusted publisher. Do not activate from a download callback.

## Implementation and alternatives

Exercise UpdateDiscovery with synthetic HTTP. Check wrong size, wrong hash, short body, foreign redirect, 206, cancellation and collisions. After trust is defined, prototype side-by-side versions with a durable journal and one update owner. Bind readiness to the launched process and target version. Preserve the previous installation, user settings and external model roots.

## Acceptance, limits and prior failures

Require recovery after termination at each journal transition. A stale ready file must fail. Test rollback with models already installed. Record staged bytes and startup delay. The reported 40 discovery checks do not exercise activation. Earlier metadata-only checks could not demonstrate even download recovery.

## Evidence

[AppUpdates.Interpret](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AppUpdates.cs#L77) · [AppUpdates.DownloadVerifiedAsync](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AppUpdates.cs#L126) · [AppUpdates.RejectUnsafeStagePath](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AppUpdates.cs#L135) · [AppUpdateUi.CheckGodviewUpdates](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AppUpdateUi.cs#L13)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Response completion · .NET 10](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcompletionoption?view=net-10.0)

Related · [INSTALL](INSTALL.md) · [STARTUP](STARTUP.md) · [PREFS](PREFS.md)
