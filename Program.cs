using System;
using System.IO;
using System.Windows.Forms;

namespace YMH219.FlappyBird;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        // README icin ekran goruntusu uretme modu (odev degerlendirmesini etkilemez).
        if (args.Length >= 2 && args[0] == "--screenshots")
        {
            ScreenshotGenerator.Capture(args[1]);
            return;
        }

        Application.Run(new GameForm());
    }
}
