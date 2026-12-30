namespace NativeScreensaver;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        var options = LaunchOptions.Parse(args);
        if (options.Mode == Mode.Invalid)
            return;

        ApplicationConfiguration.Initialize();
        switch (options.Mode)
        {
            case Mode.FullScreen:
                RunFullScreen();
                break;
            case Mode.Preview:
                using (var preview = new TerminalForm(options.Parent))
                {
                    if (preview.AttachPreview())
                        Application.Run(preview);
                }
                break;
            case Mode.Settings:
                MessageBox.Show(new WindowOwner(options.Parent),
                    "У этой заставки нет настраиваемых параметров.",
                    "Windows Console Screensaver", MessageBoxButtons.OK, MessageBoxIcon.Information);
                break;
        }
    }

    private static void RunFullScreen()
    {
        var screens = Screen.AllScreens;
        using var main = new TerminalForm { Bounds = screens[0].Bounds, TopMost = true };
        main.Shown += (_, _) =>
        {
            foreach (var screen in screens.Skip(1))
            {
                // Owned windows close automatically with the main form.
                var secondary = new TerminalForm { Bounds = screen.Bounds, TopMost = true };
                secondary.Show(main);
            }
        };

        Cursor.Hide();
        try
        {
            Application.Run(main);
        }
        finally
        {
            Cursor.Show();
        }
    }

    private sealed record WindowOwner(nint Handle) : IWin32Window;
}
