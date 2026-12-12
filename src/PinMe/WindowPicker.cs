namespace PinMe;

/// <summary>Full-screen near-invisible overlay: click a window to pick it, Esc to cancel.</summary>
public sealed class WindowPicker : Form
{
    public IntPtr Picked { get; private set; }

    public WindowPicker()
    {
        FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true;
        StartPosition = FormStartPosition.Manual; Bounds = SystemInformation.VirtualScreen;
        BackColor = Color.Black; Opacity = 0.01; Cursor = Cursors.Cross; KeyPreview = true;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            var p = Cursor.Position; Hide(); // so WindowFromPoint sees what's underneath
            var h = NativeMethods.WindowFromPoint(new NativeMethods.POINT { X = p.X, Y = p.Y });
            Picked = h == IntPtr.Zero ? h : NativeMethods.GetAncestor(h, 2 /* GA_ROOT */);
        }
        Close();
    }

    protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Escape) Close(); }
}
