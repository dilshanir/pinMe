using System.Text;

namespace PinMe;

/// <summary>Everything PinManager needs from Windows. Faked in unit tests.</summary>
public interface IWindowApi
{
    IntPtr Foreground();
    bool Exists(IntPtr h);
    bool IsVisible(IntPtr h);
    bool IsTopmost(IntPtr h);
    /// <summary>Returns 0 on success, else the Win32 error code.</summary>
    int SetTopmost(IntPtr h, bool topmost);
    string Title(IntPtr h);
    string ClassName(IntPtr h);
    uint ProcessId(IntPtr h);
    uint OwnProcessId { get; }
}

internal sealed class Win32WindowApi : IWindowApi
{
    public IntPtr Foreground() => NativeMethods.GetForegroundWindow();
    public bool Exists(IntPtr h) => NativeMethods.IsWindow(h);
    public bool IsVisible(IntPtr h) => NativeMethods.IsWindowVisible(h);
    public bool IsTopmost(IntPtr h) =>
        (NativeMethods.GetWindowLongPtr(h, NativeMethods.GWL_EXSTYLE).ToInt64() & NativeMethods.WS_EX_TOPMOST) != 0;

    public int SetTopmost(IntPtr h, bool topmost) =>
        NativeMethods.SetWindowPos(h, topmost ? NativeMethods.HWND_TOPMOST : NativeMethods.HWND_NOTOPMOST, 0, 0, 0, 0,
            NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE)
            ? 0 : System.Runtime.InteropServices.Marshal.GetLastWin32Error();

    public string Title(IntPtr h) { var sb = new StringBuilder(256); NativeMethods.GetWindowText(h, sb, sb.Capacity); return sb.ToString(); }
    public string ClassName(IntPtr h) { var sb = new StringBuilder(256); NativeMethods.GetClassName(h, sb, sb.Capacity); return sb.ToString(); }
    public uint ProcessId(IntPtr h) { NativeMethods.GetWindowThreadProcessId(h, out var pid); return pid; }
    /// <summary>Visible, titled, non-cloaked top-level windows (what Alt+Tab roughly shows).</summary>
    public static List<IntPtr> OpenWindows()
    {
        var list = new List<IntPtr>();
        NativeMethods.EnumWindows((h, _) =>
        {
            if (!NativeMethods.IsWindowVisible(h)) return true;
            var sb = new StringBuilder(8); if (NativeMethods.GetWindowText(h, sb, 8) == 0) return true;
            long ex = NativeMethods.GetWindowLongPtr(h, NativeMethods.GWL_EXSTYLE).ToInt64();
            if ((ex & NativeMethods.WS_EX_TOOLWINDOW) != 0) return true;
            NativeMethods.DwmGetWindowAttribute(h, 14, out int cloaked, 4); // hidden UWP ghosts
            if (cloaked != 0) return true;
            list.Add(h); return true;
        }, IntPtr.Zero);
        return list;
    }

    public uint OwnProcessId => (uint)Environment.ProcessId;
}
