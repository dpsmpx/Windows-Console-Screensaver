namespace NativeScreensaver;

// Cache the layout, not a full-screen bitmap. Only the cursor changes between ticks.
internal sealed class TerminalText : IDisposable
{
    private static readonly string[] Lines =
    [
        "Microsoft Windows [Version 10.0.22621.3296]",
        "(c) Microsoft Corporation. All rights reserved.",
        "",
        @"C:\Users\User>"
    ];

    private const TextFormatFlags TextFlags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
    private readonly Font _font;
    private readonly int _margin;

    public Size Size { get; }
    public int Dpi { get; }
    public Rectangle Cursor { get; }

    public TerminalText(Graphics graphics, Size size, int dpi)
    {
        Size = size;
        Dpi = dpi;

        // Shrink the same four lines to fit the Control Panel preview.
        float scale = Math.Min(dpi / 96f, Math.Min(size.Width / 560f, size.Height / 160f));
        float pixels = Math.Max(1f, 14f * 96 / 72 * scale);
        _font = new Font("Consolas", pixels, FontStyle.Regular, GraphicsUnit.Pixel);
        if (_font.Name != "Consolas")
        {
            _font.Dispose();
            _font = new Font(FontFamily.GenericMonospace, pixels, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        _margin = (int)(30 * scale);
        int promptWidth = TextRenderer.MeasureText(graphics, Lines[^1], _font, Size.Empty, TextFlags).Width;
        int lastLineY = _margin + (Lines.Length - 1) * _font.Height;
        Cursor = new Rectangle(_margin + promptWidth, lastLineY, Math.Max(1, (int)(8 * scale)), _font.Height);
    }

    public void Draw(PaintEventArgs e, bool cursorVisible)
    {
        if (e.ClipRectangle != Cursor)
        {
            for (int i = 0; i < Lines.Length; i++)
            {
                var point = new Point(_margin, _margin + i * _font.Height);
                TextRenderer.DrawText(e.Graphics, Lines[i], _font, point, Color.White, TextFlags);
            }
        }

        if (cursorVisible)
            e.Graphics.FillRectangle(Brushes.White, Cursor);
    }

    public void Dispose() => _font.Dispose();
}
