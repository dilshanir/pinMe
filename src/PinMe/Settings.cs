using System.Text.Json;

namespace PinMe;

public sealed class Settings
{
    public uint HotkeyModifiers { get; set; } = NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT;
    public uint HotkeyKey { get; set; } = (uint)Keys.T;

    public bool BorderEnabled { get; set; } = true;
    public string BorderColor { get; set; } = "#FFB020";
    public int BorderThickness { get; set; } = 3; // device-independent px

    [System.Text.Json.Serialization.JsonIgnore]
    public Color BorderColorValue
    {
        get { try { return ColorTranslator.FromHtml(BorderColor); } catch { return Color.Orange; } }
    }

    static string Dir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PinMe");
    static string FilePath => Path.Combine(Dir, "settings.json");

    public static Settings Load()
    {
        try { return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new(); }
        catch { return new(); } // missing or corrupt file -> defaults
    }

    public void Save()
    {
        try { Directory.CreateDirectory(Dir); File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true })); }
        catch { /* read-only profile: keep running with in-memory settings */ }
    }

    public string HotkeyText()
    {
        var parts = new List<string>();
        if ((HotkeyModifiers & NativeMethods.MOD_CONTROL) != 0) parts.Add("Ctrl");
        if ((HotkeyModifiers & NativeMethods.MOD_ALT) != 0) parts.Add("Alt");
        if ((HotkeyModifiers & NativeMethods.MOD_SHIFT) != 0) parts.Add("Shift");
        if ((HotkeyModifiers & NativeMethods.MOD_WIN) != 0) parts.Add("Win");
        parts.Add(((Keys)HotkeyKey).ToString());
        return string.Join("+", parts);
    }
}
