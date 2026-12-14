namespace PinMe;

/// <summary>Edits a draft; OK hands it to <c>apply</c>, which returns an error text or null.</summary>
public sealed class SettingsForm : Form
{
    readonly Func<Settings, string?> _apply;
    readonly TextBox _hotkey = new() { ReadOnly = true, Width = 190, ShortcutsEnabled = false };
    readonly Label _hint = new() { AutoSize = true, ForeColor = SystemColors.GrayText, Text = "Click the box, then press your shortcut." };
    readonly CheckBox _border = new() { Text = "Show a border around pinned windows", AutoSize = true };
    readonly Panel _swatch = new() { Width = 40, Height = 22, BorderStyle = BorderStyle.FixedSingle };
    readonly NumericUpDown _thick = new() { Minimum = 1, Maximum = 12, Width = 60 };
    readonly CheckBox _auto = new() { Text = "Start PinMe with Windows", AutoSize = true };
    uint _mods, _key;
    Color _color;
    string _colorText = "";

    public SettingsForm(Settings cur, Icon icon, Func<Settings, string?> apply)
    {
        _apply = apply; Icon = icon; Text = "PinMe settings";
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = false; StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi; AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Padding = new Padding(12);

        _mods = cur.HotkeyModifiers; _key = cur.HotkeyKey; _color = cur.BorderColorValue; _colorText = cur.BorderColor;
        ShowHotkey(); _swatch.BackColor = _color; _border.Checked = cur.BorderEnabled;
        _thick.Value = Math.Clamp(cur.BorderThickness, 1, 12); _auto.Checked = Autostart.IsOn();

        _hotkey.KeyDown += OnHotkeyKey;
        var reset = new Button { Text = "Reset", AutoSize = true };
        reset.Click += (_, _) => { var d = new Settings(); _mods = d.HotkeyModifiers; _key = d.HotkeyKey; ShowHotkey(); };
        var pick = new Button { Text = "Change…", AutoSize = true };
        pick.Click += (_, _) =>
        {
            using var dlg = new ColorDialog { Color = _color, FullOpen = true };
            if (dlg.ShowDialog(this) == DialogResult.OK) { _color = dlg.Color; _colorText = ColorTranslator.ToHtml(_color); _swatch.BackColor = _color; }
        };
        var ok = new Button { Text = "Save", DialogResult = DialogResult.None, AutoSize = true };
        ok.Click += (_, _) => Save();
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        AcceptButton = ok; CancelButton = cancel;

        var grid = new TableLayoutPanel { AutoSize = true, ColumnCount = 3, Dock = DockStyle.Fill };
        grid.Controls.Add(new Label { Text = "Hotkey", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        grid.Controls.Add(_hotkey, 1, 0); grid.Controls.Add(reset, 2, 0);
        grid.Controls.Add(_hint, 1, 1); grid.SetColumnSpan(_hint, 2);
        grid.Controls.Add(_border, 0, 2); grid.SetColumnSpan(_border, 3);
        grid.Controls.Add(new Label { Text = "Border colour", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
        grid.Controls.Add(_swatch, 1, 3); grid.Controls.Add(pick, 2, 3);
        grid.Controls.Add(new Label { Text = "Thickness (px)", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 4);
        grid.Controls.Add(_thick, 1, 4);
        grid.Controls.Add(_auto, 0, 5); grid.SetColumnSpan(_auto, 3);
        var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        buttons.Controls.Add(cancel); buttons.Controls.Add(ok);
        grid.Controls.Add(buttons, 0, 6); grid.SetColumnSpan(buttons, 3);
        Controls.Add(grid);
    }

    void ShowHotkey() => _hotkey.Text = new Settings { HotkeyModifiers = _mods, HotkeyKey = _key }.HotkeyText();

    void OnHotkeyKey(object? s, KeyEventArgs e)
    {
        e.SuppressKeyPress = e.Handled = true;
        if (e.KeyCode is Keys.ControlKey or Keys.Menu or Keys.ShiftKey or Keys.LWin or Keys.RWin) return; // wait for the real key
        uint m = (e.Control ? NativeMethods.MOD_CONTROL : 0) | (e.Alt ? NativeMethods.MOD_ALT : 0) | (e.Shift ? NativeMethods.MOD_SHIFT : 0);
        if (m == 0) { _hint.Text = "Include Ctrl, Alt or Shift so it doesn't clash with typing."; return; }
        _hint.Text = "Click the box, then press your shortcut.";
        _mods = m; _key = (uint)e.KeyCode; ShowHotkey();
    }

    void Save()
    {
        var draft = new Settings
        {
            HotkeyModifiers = _mods, HotkeyKey = _key, BorderEnabled = _border.Checked,
            BorderColor = _colorText, BorderThickness = (int)_thick.Value,
        };
        var err = _apply(draft);
        if (err == null && _auto.Checked != Autostart.IsOn()) err = Autostart.Set(_auto.Checked);
        if (err != null) { MessageBox.Show(this, err, "PinMe", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        DialogResult = DialogResult.OK; Close();
    }
}
