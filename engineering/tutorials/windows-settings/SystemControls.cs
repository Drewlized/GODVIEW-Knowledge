using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management; // NuGet: System.Management
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Windows.Devices.Radios;
using Windows.Media.Control;
using Windows.UI.ViewManagement;

namespace GodviewGuides;

/// <summary>Direct controls with readback. Each method reports what Windows says afterwards.</summary>
public static class SystemControls
{
    public static void OpenSettings(SettingsCatalog.Page page)
    {
        // Only catalog entries reach the shell. Never pass a model's or web page's text here.
        if (!page.Uri.StartsWith("ms-settings:", StringComparison.Ordinal)) throw new ArgumentException("Not a Settings page.");
        using var _ = Process.Start(new ProcessStartInfo(page.Uri) { UseShellExecute = true });
    }

    /// <summary>Ask the user before calling. Off can disconnect their keyboard, headset or internet. Turns Wi-Fi or Bluetooth on or off, then waits for the radio to report the new state.</summary>
    public static async Task<string> SetRadio(RadioKind kind, bool on, CancellationToken ct = default)
    {
        if (await Radio.RequestAccessAsync().AsTask(ct) != RadioAccessStatus.Allowed)
            return "Windows did not allow radio control. Open Settings > Privacy & security > Radios.";
        var radios = (await Radio.GetRadiosAsync().AsTask(ct)).Where(r => r.Kind == kind).ToArray();
        if (radios.Length == 0) return $"This PC reports no {kind} radio.";
        if (radios.Length > 1) return $"This PC has {radios.Length} {kind} radios. Ask which one.";
        var radio = radios[0];
        if (radio.State == RadioState.Disabled) return $"{kind} is disabled by hardware, driver or policy.";
        var target = on ? RadioState.On : RadioState.Off;
        if (radio.State == target) return $"{kind} was already {target}.";
        var access = await radio.SetStateAsync(target).AsTask(ct);
        if (access != RadioAccessStatus.Allowed) return $"Windows refused the change: {access}.";
        for (int i = 0; i < 30 && radio.State != target; i++) await Task.Delay(100, ct);
        return radio.State == target ? $"{kind} is {target}." : $"{kind} still reports {radio.State}.";
    }

    /// <summary>Built-in laptop panels. External monitors normally have no instance here.</summary>
    public static string SetLaptopBrightness(int percent)
    {
        percent = Math.Clamp(percent, 0, 100);
        try
        {
            using var methods = new ManagementObjectSearcher(@"root\wmi", "SELECT * FROM WmiMonitorBrightnessMethods WHERE Active=TRUE");
            int changed = 0;
            foreach (ManagementObject panel in methods.Get())
                using (panel) { panel.InvokeMethod("WmiSetBrightness", [(uint)1, (byte)percent]); changed++; }
            if (changed == 0) return "No built-in panel accepts brightness changes.";
            using var state = new ManagementObjectSearcher(@"root\wmi", "SELECT CurrentBrightness FROM WmiMonitorBrightness WHERE Active=TRUE");
            var now = state.Get().Cast<ManagementObject>().Select(x => Convert.ToInt32(x["CurrentBrightness"])).ToArray();
            return "Brightness now reads " + string.Join(", ", now.Select(v => v + "%")) + ".";
        }
        catch (Exception e) when (e is ManagementException or COMException or UnauthorizedAccessException) { return "Built-in brightness control is unavailable: " + e.Message; }
    }

    /// <summary>External monitors over DDC/CI. The monitor must report the brightness capability.</summary>
    public static string SetExternalBrightness(nint hMonitor, int percent)
    {
        if (!GetNumberOfPhysicalMonitorsFromHMONITOR(hMonitor, out uint count) || count == 0) return "No physical monitor found.";
        var monitors = new PhysicalMonitor[count];
        if (!GetPhysicalMonitorsFromHMONITOR(hMonitor, count, monitors)) return "Could not open the monitor.";
        try
        {
            var results = new List<string>();
            foreach (var m in monitors)
            {
                if (!GetMonitorCapabilities(m.Handle, out uint caps, out _) || (caps & 2) == 0) // MC_CAPS_BRIGHTNESS
                { results.Add("not supported by this monitor"); continue; }
                if (!GetMonitorBrightness(m.Handle, out uint min, out _, out uint max) || max <= min)
                { results.Add("no readable range"); continue; }
                uint wanted = min + (uint)Math.Round((max - min) * Math.Clamp(percent, 0, 100) / 100.0);
                bool sent = SetMonitorBrightness(m.Handle, wanted);
                bool read = GetMonitorBrightness(m.Handle, out _, out uint now, out _);
                results.Add(sent && read ? $"requested {wanted}, reads {now} (range {min}-{max})" : "the monitor rejected the change");
            }
            return string.Join("; ", results);
        }
        finally { DestroyPhysicalMonitors(count, monitors); }
    }

    /// <summary>Reads what is playing in any app that publishes a Windows media session.</summary>
    public static async Task<string> NowPlaying(CancellationToken ct = default)
    {
        var manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync().AsTask(ct);
        var session = manager.GetCurrentSession();
        if (session == null) return "No app is publishing a media session.";
        var media = await session.TryGetMediaPropertiesAsync().AsTask(ct);
        return $"{media.Title} by {media.Artist}, {session.GetPlaybackInfo().PlaybackStatus} in {session.SourceAppUserModelId}";
    }

    /// <summary>Play or pause without a click or focus change. True means the state was confirmed.</summary>
    public static async Task<bool> SetPlaying(bool play, CancellationToken ct = default)
    {
        var manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync().AsTask(ct);
        var session = manager.GetCurrentSession();
        if (session == null) return false;
        bool sent = play ? await session.TryPlayAsync().AsTask(ct) : await session.TryPauseAsync().AsTask(ct);
        var wanted = play ? GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing
                          : GlobalSystemMediaTransportControlsSessionPlaybackStatus.Paused;
        for (int i = 0; sent && i < 20; i++)
        {
            if (session.GetPlaybackInfo().PlaybackStatus == wanted) return true;
            await Task.Delay(50, ct);
        }
        return false;
    }

    /// <summary>Microsoft's documented test: a light foreground color means dark mode is on.</summary>
    public static bool AppsUseDarkMode()
    {
        var c = new UISettings().GetColorValue(UIColorType.Foreground);
        return 5 * c.G + 2 * c.R + c.B > 8 * 128;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct PhysicalMonitor { public nint Handle; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description; }
    [DllImport("dxva2.dll", SetLastError = true)] static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(nint monitor, out uint count);
    [DllImport("dxva2.dll", SetLastError = true)] static extern bool GetPhysicalMonitorsFromHMONITOR(nint monitor, uint count, [Out] PhysicalMonitor[] monitors);
    [DllImport("dxva2.dll", SetLastError = true)] static extern bool DestroyPhysicalMonitors(uint count, PhysicalMonitor[] monitors);
    [DllImport("dxva2.dll", SetLastError = true)] static extern bool GetMonitorCapabilities(nint monitor, out uint caps, out uint colorTemperatures);
    [DllImport("dxva2.dll", SetLastError = true)] static extern bool GetMonitorBrightness(nint monitor, out uint min, out uint current, out uint max);
    [DllImport("dxva2.dll", SetLastError = true)] static extern bool SetMonitorBrightness(nint monitor, uint value);
}
