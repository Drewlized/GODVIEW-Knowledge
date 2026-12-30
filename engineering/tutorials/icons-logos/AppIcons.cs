using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace GodviewGuides;

/// <summary>Builds reference icons from the apps installed on this PC, including Store apps.</summary>
public static class AppIcons
{
    /// <summary>Call from a background STA thread. Returns the display name Windows shows with each icon.</summary>
    public static List<IconMatch.Reference> FromStartMenu(params int[] sizes)
    {
        if (sizes.Length == 0) sizes = [24, 32, 48];
        var found = new List<IconMatch.Reference>();
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application", true)!)!;
        dynamic folder = shell.NameSpace("shell:AppsFolder");
        foreach (dynamic item in folder.Items())
        {
            string name = item.Name, id = item.Path; // Path is the app's AppUserModelID or a known-folder path
            foreach (int size in sizes)
                try { found.Add(new(name, Pixels(@"shell:AppsFolder\" + id, size), size, size)); }
                catch (Exception e) when (e is COMException or ArgumentException or System.IO.FileNotFoundException) { break; } // no icon
        }
        return found;
    }

    static byte[] Pixels(string parsingName, int size)
    {
        var iid = typeof(IShellItemImageFactory).GUID;
        SHCreateItemFromParsingName(parsingName, 0, iid, out var factory);
        nint handle = 0;
        try
        {
            int hr = factory.GetImage(new Size { X = size, Y = size }, 0x4 /* SIIGBF_ICONONLY */, out handle);
            if (hr != 0) Marshal.ThrowExceptionForHR(hr);
            // Image.FromHbitmap drops alpha, so read the 32-bit pixels directly.
            var info = new BitmapInfo { Size = 40, Width = size, Height = -size, Planes = 1, BitCount = 32 };
            var pixels = new byte[size * size * 4];
            nint dc = CreateCompatibleDC(0);
            try { if (GetDIBits(dc, handle, 0, (uint)size, pixels, ref info, 0) == 0) throw new COMException("Icon pixels unavailable."); }
            finally { DeleteDC(dc); }
            for (int i = 0; i < pixels.Length; i += 4) // the shell returns premultiplied alpha
                if (pixels[i + 3] is > 0 and < 255)
                    for (int c = 0; c < 3; c++) pixels[i + c] = (byte)Math.Min(255, pixels[i + c] * 255 / pixels[i + 3]);
            return pixels;
        }
        finally { if (handle != 0) DeleteObject(handle); Marshal.ReleaseComObject(factory); }
    }

    /// <summary>Names the icon in a crop you already captured. Crop tightly around the icon.</summary>
    public static IconMatch.Match Identify(Bitmap crop, IEnumerable<IconMatch.Reference> references)
    {
        var data = crop.LockBits(new Rectangle(Point.Empty, crop.Size), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try
        {
            var pixels = new byte[crop.Width * crop.Height * 4];
            for (int y = 0; y < crop.Height; y++) Marshal.Copy(data.Scan0 + y * data.Stride, pixels, y * crop.Width * 4, crop.Width * 4);
            return IconMatch.Best(pixels, crop.Width, crop.Height, references);
        }
        finally { crop.UnlockBits(data); }
    }

    [ComImport, Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IShellItemImageFactory { [PreserveSig] int GetImage(Size size, int flags, out nint bitmap); }
    [StructLayout(LayoutKind.Sequential)] struct Size { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)]
    struct BitmapInfo { public int Size, Width, Height; public short Planes, BitCount; public int Compression, ImageSize, XPpm, YPpm, Used, Important; public int Colors; }
    [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
    static extern void SHCreateItemFromParsingName(string path, nint context, in Guid iid, [MarshalAs(UnmanagedType.Interface)] out IShellItemImageFactory item);
    [DllImport("gdi32.dll")] static extern nint CreateCompatibleDC(nint dc);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(nint dc);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(nint handle);
    [DllImport("gdi32.dll")] static extern int GetDIBits(nint dc, nint bitmap, uint start, uint lines, [Out] byte[] bits, ref BitmapInfo info, uint usage);
}
