using System.Globalization;

namespace NativeScreensaver;

internal enum Mode { Invalid, FullScreen, Preview, Settings }

internal readonly record struct LaunchOptions(Mode Mode, nint Parent = 0)
{
    // Windows passes the preview/owner HWND either after a space or after a colon.
    public static LaunchOptions Parse(string[] args)
    {
        if (args.Length == 0)
            return new(Mode.FullScreen);

        if (args.Length > 2 || args[0].Length < 2 || args[0][0] is not ('/' or '-'))
            return default;

        string[] parts = args[0].Split(':', 2);
        if (parts[0].Length != 2 || (parts.Length == 2 && args.Length == 2))
            return default;

        string? value = parts.Length == 2 ? parts[1] : args.ElementAtOrDefault(1);
        nint parent = 0;
        if (value != null &&
            !nint.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out parent))
            return default;

        return char.ToUpperInvariant(parts[0][1]) switch
        {
            'S' when value == null => new(Mode.FullScreen),
            'P' when parent != 0 => new(Mode.Preview, parent),
            'C' => new(Mode.Settings, parent),
            _ => default
        };
    }
}
