# AUDIO · Named endpoint lost or silently changed

**Keep named input and output independent. Verified scope is the source path and unnamed-endpoint refusal. Live device recovery remains open.**

Audio devices · VERIFIED IN GODVIEW
Checked 2026-12-29 · [0.36.0-preview.1 · .NET 10 Windows x64 · 891f4d30](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/DrewOrbit.csproj) · [#13](https://github.com/Drewlized/Godview/pull/13) · P0-02 · GV-P0-02-HW-01

## Diagnosis

Identity requests the function instance ID. Resolve maps it back to the current index. RequireDevice rejects missing named devices. An enumeration index can move after hotplug. Identical display names cannot prove identity. Physical and virtual endpoints follow the same path. The archived WASAPI diagram is a proposal, not evidence of this capture backend.

## Implementation and alternatives

Use an isolated test account. Save two named routes and a voice. Run the hardware command in the published directory with a consenting operator. Observe meter, transcript, selected output and disconnect/reconnect. On loss invalidate the old stream and drain in-flight work before rebuilding. Keep UI responsive while awaiting recovery. No default-device substitution, external device changes, OBS modes or added denoising.

## Acceptance, limits and prior failures

Require the same endpoint after reorder, an explicit unavailable state on removal and zero stale commands. Log anonymized route equality, gaps, recognition errors and 90-second contention metrics. Unnamed-route CI cannot establish live latency or playback. See the evidence ledger for the verified run.

## Evidence

[AudioSetup.Identity](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AudioSetup.cs#L47) · [AudioSetup.RequireDevice](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AudioSetup.cs#L65) · [AudioSetup.ReadHardwareRoute](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AudioSetup.cs#L145) · [AudioHardwareAcceptance.VerifyDisconnectAndReconnectAsync](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/AudioHardwareAcceptance.cs#L105) · [Voice.CaptureFormat](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L291)

[Runs and boundaries](../evidence/RUNS.md) · [Reproduction](../engineering/RECIPES.md) · [Endpoint identity · Win32](https://learn.microsoft.com/windows/desktop/coreaudio/endpoint-id-strings) · [Figure 19](../archive/expanded-2026-12-29/figures/01-19.md)

Related · [ASR](ASR.md) · [PLAYBACK](PLAYBACK.md) · [STARTUP](STARTUP.md)

## Packet timing and interruptions

[ad34fb8525ac47cdbe58df0ddb086105f12c4851](https://github.com/Drewlized/Godview/commit/ad34fb8525ac47cdbe58df0ddb086105f12c4851) reports first-packet delay and maximum callback gap, and counts gaps of at least 100 ms. A gap of 500 ms or longer retires the live stream before the next block reaches speech processing. Callback scheduling can cause a false interruption, so test the threshold on actual endpoints under load. Nine synthetic cases and 225 Windows offline checks passed. Physical accuracy and reconnect remain unverified.
# Audio device changes during settings checks

[GODVIEW at 2658d9f](https://github.com/Drewlized/Godview/commit/2658d9f991770f0f7b70881adc22c9ddad4e7811) retains device-change notifications while a voice preview, microphone capture or speech check is active. Once idle, Audio settings coalesce the changes and re-enumerate endpoints using their saved identities. [Microsoft's WM_DEVICECHANGE documentation](https://learn.microsoft.com/en-us/windows/win32/devio/wm-devicechange) describes the notification.

The Release build and six isolated queue checks passed. Verify actual USB and Bluetooth hot-plug behavior during each kind of check before closing P1-06.

