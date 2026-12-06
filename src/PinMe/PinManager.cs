namespace PinMe;

public enum ToggleOutcome { Pinned, Unpinned, Ignored, AccessDenied, Failed }

public sealed record ToggleResult(ToggleOutcome Outcome, IntPtr Window, string Title, int Error = 0);

public sealed class PinManager
{
    // Desktop, taskbars, and the Win+Tab/Start shells: never pin these.
    static readonly HashSet<string> IgnoredClasses = new(StringComparer.OrdinalIgnoreCase)
        { "Progman", "WorkerW", "Shell_TrayWnd", "Shell_SecondaryTrayWnd" };

    readonly IWindowApi _api;
    readonly HashSet<IntPtr> _pinned = new();

    public PinManager(IWindowApi api) => _api = api;

    /// <summary>Windows PinMe pinned (and that still exist).</summary>
    public IReadOnlyCollection<IntPtr> Pinned => _pinned;
    public event Action? Changed;

    public bool IsIgnored(IntPtr h) =>
        h == IntPtr.Zero || !_api.Exists(h) || !_api.IsVisible(h)
        || IgnoredClasses.Contains(_api.ClassName(h)) || _api.ProcessId(h) == _api.OwnProcessId;

    public ToggleResult ToggleForeground() => Toggle(_api.Foreground());

    public ToggleResult Toggle(IntPtr h)
    {
        if (IsIgnored(h)) return new(ToggleOutcome.Ignored, h, "");
        var title = _api.Title(h);
        bool pin = !_api.IsTopmost(h);
        int err = _api.SetTopmost(h, pin);
        if (err != 0)
            // Access denied = target runs elevated and we don't (UIPI).
            return new(err == NativeMethods.ERROR_ACCESS_DENIED ? ToggleOutcome.AccessDenied : ToggleOutcome.Failed, h, title, err);
        if (pin) _pinned.Add(h); else _pinned.Remove(h);
        Changed?.Invoke();
        return new(pin ? ToggleOutcome.Pinned : ToggleOutcome.Unpinned, h, title);
    }

    public void Unpin(IntPtr h)
    {
        if (_pinned.Remove(h) && _api.Exists(h)) _api.SetTopmost(h, false);
        Changed?.Invoke();
    }

    public void UnpinAll()
    {
        foreach (var h in _pinned.ToArray()) Unpin(h);
    }

    /// <summary>Drop windows that were closed. Returns true if anything was removed.</summary>
    public bool Prune()
    {
        bool any = _pinned.RemoveWhere(h => !_api.Exists(h)) > 0;
        if (any) Changed?.Invoke();
        return any;
    }
}
