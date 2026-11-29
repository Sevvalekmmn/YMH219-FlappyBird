using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace YMH219.FlappyBird;

/// <summary>
/// README.md icin gercek uygulama ekran goruntuleri uretir.
/// Kullanim: YMH219.FlappyBird.exe --screenshots &lt;klasor&gt;
/// </summary>
internal static class ScreenshotGenerator
{
    public static void Capture(string folder)
    {
        Directory.CreateDirectory(folder);

        using var form = new GameForm();

        // Formu ekran disinda gostererek kontrollerin yerlestirilmesini sagla.
        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(-4000, -4000);
        form.ShowInTaskbar = false;
        form.Show();
        Application.DoEvents();

        form.PrepareDemoScene(0, false, ready: true);
        Save(form, Path.Combine(folder, "01-oyun-baslangic.png"));

        form.PrepareDemoScene(12, false);
        Save(form, Path.Combine(folder, "02-oyun-ici.png"));

        form.PrepareDemoScene(12, true);
        Save(form, Path.Combine(folder, "03-oyun-bitti.png"));

        form.Hide();
    }

    private static void Save(Form form, string path)
    {
        form.Refresh();
        Application.DoEvents();

        using var bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
        bitmap.Save(path, ImageFormat.Png);
        Console.WriteLine($"Kaydedildi: {path}");
    }
}
