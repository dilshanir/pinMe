namespace PinMe;

public sealed class TrayApp : ApplicationContext
{
    readonly Settings _settings = Settings.Load();
    readonly Win32WindowApi _api = new();
    readonly PinManager _pins;
    readonly HotkeyManager _hotkey = new();
    readonly BorderOverlayManager _overlays;
    readonly NotifyIcon _tray;
    readonly System.Windows.Forms.Timer _janitor = new() { Interval = 1000 };
    SettingsForm? _settingsForm;

    public TrayApp()
    {
        _pins = new PinManager(_api);
        _overlays = new BorderOverlayManager(_settings);
        _pins.Changed += () => _overlays.Sync(_pins.Pinned);
        var menu = new ContextMenuStrip();
        menu.Opening += (_, _) => BuildMenu(menu);
        using var iconStream = typeof(TrayApp).Assembly.GetManifestResourceStream("PinMe.Assets.pinme.ico")!;
        _tray = new NotifyIcon { Icon = new Icon(iconStream, SystemInformation.SmallIconSize), Text = "PinMe", ContextMenuStrip = menu, Visible = true };
        _tray.DoubleClick += (_, _) => OpenSettings();

        _janitor.Tick += (_, _) => _pins.Prune(); // forget pinned windows that were closed
        _janitor.Start();

        _hotkey.Pressed += () => Report(_pins.ToggleForeground());
        int err = _hotkey.Register(_settings.HotkeyModifiers, _settings.HotkeyKey);
        if (err != 0)
        {
            Balloon("Hotkey unavailable", err == NativeMethods.ERROR_HOTKEY_ALREADY_REGISTERED
                ? $"{_settings.HotkeyText()} is already used by another program. Pick another one."
                : $"Could not register {_settings.HotkeyText()} (error {err}).", ToolTipIcon.Error);
            EventHandler? once = null; // open Settings once the message loop is running
            once = (_, _) => { Application.Idle -= once; OpenSettings(); };
            Application.Idle += once;
        }
        else
            Balloon("PinMe is running", $"Press {_settings.HotkeyText()} to pin the active window.", ToolTipIcon.Info);
    }

    void OpenSettings()
    {
        if (_settingsForm is { IsDisposed: false }) { _settingsForm.Activate(); return; }
        _settingsForm = new SettingsForm(_settings, _tray.Icon!, ApplySettings);
        _settingsForm.Show();
        _settingsForm.Activate();
    }

    /// <summary>Applies a draft. Returns an error message, or null when saved.</summary>
    string? ApplySettings(Settings d)
    {
        if (d.HotkeyModifiers != _settings.HotkeyModifiers || d.HotkeyKey != _settings.HotkeyKey || !_hotkey.IsRegistered)
        {
            int err = _hotkey.Register(d.HotkeyModifiers, d.HotkeyKey);
            if (err != 0)
            {
                _hotkey.Register(_settings.HotkeyModifiers, _settings.HotkeyKey); // keep the old one working
                return err == NativeMethods.ERROR_HOTKEY_ALREADY_REGISTERED
                    ? $"{d.HotkeyText()} is already used by another program. Choose a different shortcut."
                    : $"Could not register {d.HotkeyText()} (error {err}).";
            }
        }
        _settings.HotkeyModifiers = d.HotkeyModifiers; _settings.HotkeyKey = d.HotkeyKey;
        _settings.BorderEnabled = d.BorderEnabled; _settings.BorderColor = d.BorderColor; _settings.BorderThickness = d.BorderThickness;
        _settings.Save();
        _overlays.Sync(_pins.Pinned); // repaints with new colour/thickness
        return null;
    }

    void BuildMenu(ContextMenuStrip m)
    {
        m.Items.Clear();
        // pinned windows: click to unpin
        foreach (var h in _pins.Pinned.ToArray())
            m.Items.Add(new ToolStripMenuItem("📌 " + Shorten(_api.Title(h)), null, (_, _) => { _pins.Unpin(h); Balloon("PinMe", "Unpinned", ToolTipIcon.Info); }));
        if (_pins.Pinned.Count > 0)
        {
            m.Items.Add("Unpin all", null, (_, _) => _pins.UnpinAll());
            m.Items.Add(new ToolStripSeparator());
        }
        // all open windows: click to toggle
        var list = new ToolStripMenuItem("Pin a window");
        foreach (var h in Win32WindowApi.OpenWindows().Where(h => !_pins.IsIgnored(h)))
            list.DropDownItems.Add(new ToolStripMenuItem(Shorten(_api.Title(h)), null, (_, _) => Report(_pins.Toggle(h))) { Checked = _api.IsTopmost(h) });
        if (list.DropDownItems.Count == 0) list.Enabled = false;
        m.Items.Add(list);
        m.Items.Add("Select window on screen…", null, (_, _) => PickFromScreen());
        m.Items.Add(new ToolStripSeparator());
        m.Items.Add("Settings…", null, (_, _) => OpenSettings());
        m.Items.Add(new ToolStripMenuItem("Start with Windows", null, (_, _) =>
        {
            var err = Autostart.Set(!Autostart.IsOn());
            if (err != null) Balloon("PinMe", "Could not change startup setting: " + err, ToolTipIcon.Warning);
        }) { Checked = Autostart.IsOn() });
        m.Items.Add("Exit", null, (_, _) => ExitThread());
    }

    void PickFromScreen()
    {
        using var f = new WindowPicker();
        f.ShowDialog();
        if (f.Picked != IntPtr.Zero) Report(_pins.Toggle(f.Picked));
    }

    void Report(ToggleResult r)
    {
        switch (r.Outcome)
        {
            case ToggleOutcome.Pinned: Balloon("PinMe", $"Pinned: {Shorten(r.Title)}", ToolTipIcon.Info); break;
            case ToggleOutcome.Unpinned: Balloon("PinMe", "Unpinned", ToolTipIcon.Info); break;
            case ToggleOutcome.AccessDenied:
                Balloon("Can't pin this window", "It runs as administrator. Start PinMe as administrator to pin it.", ToolTipIcon.Warning); break;
            case ToggleOutcome.Failed:
                Balloon("Can't pin this window", $"Windows refused (error {r.Error}).", ToolTipIcon.Warning); break;
            // Ignored: desktop/taskbar/PinMe itself - stay silent
        }
    }

    void Balloon(string title, string text, ToolTipIcon icon)
    {
        _tray.BalloonTipTitle = title; _tray.BalloonTipText = text; _tray.BalloonTipIcon = icon;
        _tray.ShowBalloonTip(2000);
    }

    static string Shorten(string s) => string.IsNullOrWhiteSpace(s) ? "(untitled window)" : s.Length > 60 ? s[..60] + "…" : s;

    protected override void ExitThreadCore()
    {
        _janitor.Stop();
        _settingsForm?.Close();
        _pins.UnpinAll(); // requirement 6
        _overlays.Dispose();
        _hotkey.Dispose();
        _tray.Visible = false; _tray.Dispose();
        base.ExitThreadCore();
    }
}
