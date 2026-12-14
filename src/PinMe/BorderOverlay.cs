namespace PinMe;

/// <summary>Click-through coloured frame that sits on top of one pinned window.</summary>
public sealed class BorderOverlay : Form
{
    readonly IntPtr _target;
    readonly Settings _settings;

    public BorderOverlay(IntPtr target, Settings settings)
    {
        _target = target; _settings = settings;
        FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true; DoubleBuffered = true;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.Magenta; TransparencyKey = Color.Magenta; // everything but the frame is see-through
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams; // TransparencyKey adds WS_EX_LAYERED
            cp.ExStyle |= NativeMethods.WS_EX_TRANSPARENT | (int)NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_NOACTIVATE;
            return cp;
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x02E0) return; // WM_DPICHANGED: we size from the target's DPI, don't let WinForms resize us
        base.WndProc(ref m);
    }

    /// <summary>Follow the target window and sit just above it.</summary>
    public void Reposition()
    {
        if (!NativeMethods.IsWindow(_target) || NativeMethods.IsIconic(_target) || !NativeMethods.IsWindowVisible(_target))
        { if (Visible) Hide(); return; }
        // Extended frame bounds = the visible edge, without Win10/11's invisible resize margin.
        if (NativeMethods.DwmGetWindowAttribute(_target, 9, out NativeMethods.RECT r, 16) != 0) return;
        if (!Visible) Show();
        NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST, r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top,
            NativeMethods.SWP_NOACTIVATE);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        int dpi = (int)Math.Max(96, NativeMethods.GetDpiForWindow(_target));
        int t = Math.Max(1, _settings.BorderThickness * dpi / 96);
        using var b = new SolidBrush(_settings.BorderColorValue);
        var w = ClientSize.Width; var h = ClientSize.Height;
        e.Graphics.FillRectangle(b, 0, 0, w, t);
        e.Graphics.FillRectangle(b, 0, h - t, w, t);
        e.Graphics.FillRectangle(b, 0, 0, t, h);
        e.Graphics.FillRectangle(b, w - t, 0, t, h);
    }
}

/// <summary>Keeps one overlay per pinned window and moves them on window events.</summary>
public sealed class BorderOverlayManager : IDisposable
{
    const uint EVENT_SYSTEM_FOREGROUND = 0x0003, EVENT_OBJECT_LOCATIONCHANGE = 0x800B;
    readonly Dictionary<IntPtr, BorderOverlay> _map = new();
    readonly Settings _settings;
    readonly NativeMethods.WinEventProc _proc; // field: keeps the delegate alive for the native hook
    readonly IntPtr _hookMove, _hookFocus;

    public BorderOverlayManager(Settings settings)
    {
        _settings = settings; _proc = OnEvent;
        // 0 flags = WINEVENT_OUTOFCONTEXT: callbacks arrive on this (UI) thread.
        _hookMove = NativeMethods.SetWinEventHook(EVENT_OBJECT_LOCATIONCHANGE, EVENT_OBJECT_LOCATIONCHANGE, IntPtr.Zero, _proc, 0, 0, 0);
        _hookFocus = NativeMethods.SetWinEventHook(EVENT_SYSTEM_FOREGROUND, EVENT_SYSTEM_FOREGROUND, IntPtr.Zero, _proc, 0, 0, 0);
    }

    public void Sync(IEnumerable<IntPtr> pinned)
    {
        var want = _settings.BorderEnabled ? pinned.ToHashSet() : new HashSet<IntPtr>();
        foreach (var h in _map.Keys.Where(k => !want.Contains(k)).ToArray()) { _map[h].Close(); _map.Remove(h); }
        foreach (var h in want)
        {
            if (!_map.TryGetValue(h, out var o)) _map[h] = o = new BorderOverlay(h, _settings);
            o.Reposition();
        }
    }

    void OnEvent(IntPtr hook, uint ev, IntPtr hwnd, int idObject, int idChild, uint thread, uint time)
    {
        if (ev == EVENT_OBJECT_LOCATIONCHANGE)
        {
            if (idObject == 0 /* OBJID_WINDOW */ && _map.TryGetValue(hwnd, out var o)) o.Reposition();
        }
        else foreach (var o in _map.Values) o.Reposition(); // focus changed: re-raise frames above their windows
    }

    public void Dispose()
    {
        NativeMethods.UnhookWinEvent(_hookMove); NativeMethods.UnhookWinEvent(_hookFocus);
        foreach (var o in _map.Values) o.Close();
        _map.Clear();
    }
}
