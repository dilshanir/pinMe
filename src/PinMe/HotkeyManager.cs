using System.ComponentModel;

namespace PinMe;

/// <summary>Owns a hidden window that receives WM_HOTKEY.</summary>
public sealed class HotkeyManager : NativeWindow, IDisposable
{
    const int Id = 0x504D; // arbitrary
    bool _registered;
    public bool IsRegistered => _registered;
    public event Action? Pressed;

    public HotkeyManager() => CreateHandle(new CreateParams());

    /// <summary>Returns 0 on success, else the Win32 error (1409 = already taken).</summary>
    public int Register(uint modifiers, uint key)
    {
        Unregister();
        if (NativeMethods.RegisterHotKey(Handle, Id, modifiers | NativeMethods.MOD_NOREPEAT, key))
        { _registered = true; return 0; }
        return new Win32Exception().NativeErrorCode;
    }

    public void Unregister()
    {
        if (_registered) NativeMethods.UnregisterHotKey(Handle, Id);
        _registered = false;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == NativeMethods.WM_HOTKEY && m.WParam.ToInt32() == Id) Pressed?.Invoke();
        else base.WndProc(ref m);
    }

    public void Dispose() { Unregister(); if (Handle != IntPtr.Zero) DestroyHandle(); }
}
