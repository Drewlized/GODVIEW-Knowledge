using System;
using System.Collections.Generic;

namespace GodviewGuides;

/// <summary>Reads the real selection from File Explorer instead of reading file names off the screen.</summary>
public static class ExplorerSelection
{
    public sealed record View(nint Window, string Folder, IReadOnlyList<string> Selected);

    /// <summary>Call on an STA thread. A window with several tabs can return several views.</summary>
    public static List<View> Read(nint onlyWindow = 0)
    {
        var views = new List<View>();
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application", true)!)!;
        foreach (dynamic? window in shell.Windows())
        {
            try
            {
                if (window == null) continue;
                nint handle = (nint)Convert.ToInt64(window.HWND);
                if (onlyWindow != 0 && handle != onlyWindow) continue;
                var paths = new List<string>();
                foreach (dynamic item in window.Document.SelectedItems()) paths.Add((string)item.Path);
                views.Add(new(handle, (string)window.Document.Folder.Self.Path, paths));
            }
            catch (Exception e) when (e is System.Runtime.InteropServices.COMException or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            { /* not a folder window, or it closed while reading */ }
        }
        return views;
    }
}
