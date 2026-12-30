using System.Diagnostics;
using System.Runtime.InteropServices;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        string file = Path.GetFullPath(args.Single());

        foreach (string invalid in new[] { "/p", "/p:0", "/p garbage", "/p 99999999999999999999", "/something" })
        {
            using var process = Start(file, invalid);
            WaitForExit(process);
        }

        using var host = new Form { ClientSize = new Size(320, 180), Text = "Preview host" };
        host.Show();
        using var preview = Start(file, $"/p {host.Handle}");
        try
        {
            CheckPreview(host, preview);
            host.ClientSize = new Size(480, 270);
            CheckPreview(host, preview);
            host.Close();
            WaitForExit(preview);
        }
        finally
        {
            if (!preview.HasExited)
                preview.Kill();
        }
        Console.WriteLine("Smoke tests passed.");
    }

    private static Process Start(string file, string arguments)
    {
        Console.WriteLine($"Testing {arguments}");
        return Process.Start(new ProcessStartInfo(file, arguments) { UseShellExecute = false })!;
    }

    private static void CheckPreview(Form host, Process process)
    {
        var timeout = Stopwatch.StartNew();
        while (timeout.Elapsed < TimeSpan.FromSeconds(15) && !process.HasExited)
        {
            Application.DoEvents();
            nint child = GetWindow(host.Handle, 5); // GW_CHILD
            if (child != 0 && IsWindowVisible(child) && GetClientRect(child, out var rect)
                && rect.Size == host.ClientSize)
            {
                Console.WriteLine($"Preview fits {host.ClientSize}");
                return;
            }
            Thread.Sleep(30);
        }
        throw new InvalidOperationException("Preview window missing or incorrectly sized.");
    }

    private static void WaitForExit(Process process)
    {
        if (!process.WaitForExit(15000))
        {
            process.Kill();
            throw new TimeoutException("Screensaver did not exit.");
        }
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"Unexpected exit code {process.ExitCode}.");
    }

    [DllImport("user32.dll")]
    private static extern nint GetWindow(nint window, uint command);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(nint window);

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(nint window, out Rectangle rect);
}
