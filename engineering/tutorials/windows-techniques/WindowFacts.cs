using System;
using System.Runtime.InteropServices;

namespace GodviewGuides;

/// <summary>Facts to check before treating a window as a target.</summary>
public static class WindowFacts
{
    public enum Block { None, Gone, Hidden, Cloaked, Disabled, HigherPrivilege, CannotInspect, NotResponding }

    /// <summary>Explains why clicking or typing into a window would fail, before trying.</summary>
    public static Block WhyBlocked(nint hwnd)
    {
        if (!IsWindow(hwnd)) return Block.Gone;
        if (!IsWindowVisible(hwnd)) return Block.Hidden;
        if (DwmGetWindowAttribute(hwnd, 14 /* DWMWA_CLOAKED */, out int cloaked, 4) == 0 && cloaked != 0) return Block.Cloaked;
        GetWindowThreadProcessId(hwnd, out uint pid);
        if (Integrity(pid) is not int theirs || Integrity((uint)Environment.ProcessId) is not int mine) return Block.CannotInspect;
        if (theirs > mine) return Block.HigherPrivilege;
        if (!IsWindowEnabled(hwnd)) return Block.Disabled; // usually its own dialog is waiting for an answer
        if (IsHungAppWindow(hwnd)) return Block.NotResponding;
        return Block.None;
    }

    /// <summary>Visible frame in physical pixels. GetWindowRect includes the invisible resize border.</summary>
    public static (int Left, int Top, int Right, int Bottom)? VisibleFrame(nint hwnd) =>
        DwmGetWindowAttribute(hwnd, 9 /* DWMWA_EXTENDED_FRAME_BOUNDS */, out Rect r, 16) == 0 ? (r.Left, r.Top, r.Right, r.Bottom) : null;

    /// <summary>Integrity level: 0x2000 medium, 0x3000 high, 0x4000 system. Null when Windows will not say.</summary>
    public static int? Integrity(uint pid)
    {
        nint process = OpenProcess(0x1000 /* PROCESS_QUERY_LIMITED_INFORMATION */, false, pid), token = 0, buffer = 0;
        if (process == 0) return null;
        try
        {
            if (!OpenProcessToken(process, 8 /* TOKEN_QUERY */, out token)) return null;
            GetTokenInformation(token, 25 /* TokenIntegrityLevel */, 0, 0, out int size);
            if (size == 0) return null;
            buffer = Marshal.AllocHGlobal(size);
            if (!GetTokenInformation(token, 25, buffer, size, out _)) return null;
            nint sid = Marshal.ReadIntPtr(buffer);
            int last = Marshal.ReadByte(GetSidSubAuthorityCount(sid)) - 1;
            return Marshal.ReadInt32(GetSidSubAuthority(sid, last));
        }
        finally { if (buffer != 0) Marshal.FreeHGlobal(buffer); if (token != 0) CloseHandle(token); CloseHandle(process); }
    }

    /// <summary>True during full-screen apps, games and presentations. Microsoft does not say it covers Do Not Disturb.</summary>
    public static bool ShouldStayQuiet() => SHQueryUserNotificationState(out int state) == 0 && state is 2 or 3 or 4;

    [StructLayout(LayoutKind.Sequential)] struct Rect { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] static extern bool IsWindow(nint h);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(nint h);
    [DllImport("user32.dll")] static extern bool IsWindowEnabled(nint h);
    [DllImport("user32.dll")] static extern bool IsHungAppWindow(nint h);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(nint h, out uint pid);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(nint h, int attribute, out int value, int size);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(nint h, int attribute, out Rect value, int size);
    [DllImport("shell32.dll")] static extern int SHQueryUserNotificationState(out int state);
    [DllImport("kernel32.dll")] static extern nint OpenProcess(uint access, bool inherit, uint pid);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(nint h);
    [DllImport("advapi32.dll")] static extern bool OpenProcessToken(nint process, uint access, out nint token);
    [DllImport("advapi32.dll")] static extern bool GetTokenInformation(nint token, int kind, nint data, int size, out int needed);
    [DllImport("advapi32.dll")] static extern nint GetSidSubAuthorityCount(nint sid);
    [DllImport("advapi32.dll")] static extern nint GetSidSubAuthority(nint sid, int index);
}
