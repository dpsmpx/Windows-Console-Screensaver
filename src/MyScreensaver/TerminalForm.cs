using System.Runtime.InteropServices;

namespace NativeScreensaver;

internal sealed class TerminalForm : Form
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 500 };
    private readonly Point _initialMouse = MousePosition;
    private readonly nint _previewParent;
    private TerminalText? _text;
    private bool _cursorVisible = true;

    public TerminalForm(nint previewParent = 0)
    {
        _previewParent = previewParent;
        Text = "Windows Console Screensaver";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        BackColor = Color.Black;
        DoubleBuffered = true;
        ResizeRedraw = true;
        _timer.Tick += Blink;

        if (previewParent != 0)
        {
            TopLevel = false;
            return;
        }

        PreviewKeyDown += (_, _) => Exit();
        MouseDown += (_, _) => Exit();
        MouseWheel += (_, _) => Exit();
        MouseMove += (_, _) =>
        {
            Point current = MousePosition;
            if (Math.Abs(current.X - _initialMouse.X) > 3 || Math.Abs(current.Y - _initialMouse.Y) > 3)
                Exit();
        };
    }

    protected override bool ShowWithoutActivation => Owner != null || _previewParent != 0;

    private void Exit() => (Owner ?? this).Close();

    public bool AttachPreview()
    {
        if (!ResizePreview())
            return false;

        SetParent(Handle, _previewParent);
        return GetParent(Handle) == _previewParent;
    }

    private bool ResizePreview()
    {
        if (!GetClientRect(_previewParent, out var rect))
            return false;

        // A client rectangle always starts at (0, 0).
        if (ClientSize != rect.Size)
            ClientSize = rect.Size;
        return true;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _timer.Start();
    }

    private void Blink(object? sender, EventArgs e)
    {
        if (_previewParent != 0 && !ResizePreview())
        {
            Close();
            return;
        }

        _cursorVisible = !_cursorVisible;
        if (_text != null)
            Invalidate(_text.Cursor);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_text == null || _text.Size != ClientSize || _text.Dpi != DeviceDpi)
        {
            _text?.Dispose();
            _text = new TerminalText(e.Graphics, ClientSize, DeviceDpi);
        }

        _text.Draw(e, _cursorVisible);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Dispose();
            _text?.Dispose();
        }
        base.Dispose(disposing);
    }

    [DllImport("user32.dll")]
    private static extern nint SetParent(nint child, nint parent);

    [DllImport("user32.dll")]
    private static extern nint GetParent(nint child);

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(nint window, out Rectangle rect);
}
