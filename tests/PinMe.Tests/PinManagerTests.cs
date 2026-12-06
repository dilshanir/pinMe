using PinMe;
using Xunit;

public class PinManagerTests
{
    sealed class Fake : IWindowApi
    {
        public HashSet<IntPtr> Alive = new() { (IntPtr)1, (IntPtr)2 };
        public HashSet<IntPtr> Top = new();
        public Dictionary<IntPtr, string> Classes = new();
        public Dictionary<IntPtr, uint> Pids = new();
        public int Error;
        public IntPtr Fg = (IntPtr)1;
        public IntPtr Foreground() => Fg;
        public bool Exists(IntPtr h) => Alive.Contains(h);
        public bool IsVisible(IntPtr h) => true;
        public bool IsTopmost(IntPtr h) => Top.Contains(h);
        public int SetTopmost(IntPtr h, bool t) { if (Error != 0) return Error; if (t) Top.Add(h); else Top.Remove(h); return 0; }
        public string Title(IntPtr h) => "win" + h;
        public string ClassName(IntPtr h) => Classes.GetValueOrDefault(h, "Normal");
        public uint ProcessId(IntPtr h) => Pids.GetValueOrDefault(h, 100u);
        public uint OwnProcessId => 999;
    }

    [Fact] public void Toggle_pins_then_unpins()
    {
        var api = new Fake(); var pm = new PinManager(api);
        Assert.Equal(ToggleOutcome.Pinned, pm.ToggleForeground().Outcome);
        Assert.Contains((IntPtr)1, pm.Pinned);
        Assert.Equal(ToggleOutcome.Unpinned, pm.ToggleForeground().Outcome);
        Assert.Empty(pm.Pinned);
    }

    [Theory] [InlineData("Shell_TrayWnd")] [InlineData("Progman")] [InlineData("WorkerW")]
    public void Shell_windows_are_ignored(string cls)
    {
        var api = new Fake(); api.Classes[(IntPtr)1] = cls;
        Assert.Equal(ToggleOutcome.Ignored, new PinManager(api).ToggleForeground().Outcome);
    }

    [Fact] public void Own_and_null_windows_are_ignored()
    {
        var api = new Fake(); api.Pids[(IntPtr)1] = 999;
        var pm = new PinManager(api);
        Assert.Equal(ToggleOutcome.Ignored, pm.ToggleForeground().Outcome);
        Assert.Equal(ToggleOutcome.Ignored, pm.Toggle(IntPtr.Zero).Outcome);
    }

    [Fact] public void Access_denied_is_reported_and_not_tracked()
    {
        var api = new Fake { Error = 5 }; var pm = new PinManager(api);
        Assert.Equal(ToggleOutcome.AccessDenied, pm.ToggleForeground().Outcome);
        Assert.Empty(pm.Pinned);
    }

    [Fact] public void UnpinAll_clears_topmost()
    {
        var api = new Fake(); var pm = new PinManager(api);
        pm.Toggle((IntPtr)1); pm.Toggle((IntPtr)2);
        pm.UnpinAll();
        Assert.Empty(api.Top); Assert.Empty(pm.Pinned);
    }

    [Fact] public void Prune_removes_closed_windows()
    {
        var api = new Fake(); var pm = new PinManager(api);
        pm.Toggle((IntPtr)1); pm.Toggle((IntPtr)2);
        api.Alive.Remove((IntPtr)1);
        Assert.True(pm.Prune());
        Assert.Equal(new[] { (IntPtr)2 }, pm.Pinned);
    }
}
