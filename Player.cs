using System.Drawing;

namespace YMH219.FlappyBird;

/// <summary>
/// Oyuncuyu (kusu) temsil eden sinif. Yer cekimi, ziplama ve cizim
/// davranislarini kendi uzerinde toplar.
/// </summary>
public sealed class Player
{
    public const float Gravity = 0.55f;
    public const float FlapVelocity = -8.6f;
    public const float MaxFallVelocity = 12f;

    public float X { get; set; } = 150f;
    public float Y { get; set; } = 250f;
    public float Velocity { get; set; }

    public SizeF Size { get; } = new(40f, 30f);

    public RectangleF Bounds => new(X, Y, Size.Width, Size.Height);

    public void Reset(float startY)
    {
        Y = startY;
        Velocity = 0f;
    }

    /// <summary>Klavye olayi ile tetiklenen yukari itis.</summary>
    public void Flap() => Velocity = FlapVelocity;

    public void Update(float groundY)
    {
        Velocity = Math.Min(Velocity + Gravity, MaxFallVelocity);
        Y += Velocity;

        if (Y < 0f)
        {
            Y = 0f;
            Velocity = 0f;
        }

        if (Y + Size.Height > groundY)
        {
            Y = groundY - Size.Height;
            Velocity = 0f;
        }
    }

    public void Draw(Graphics g)
    {
        // Hiza gore hafif egim: yukari cikarken burun yukari, dusarken asagi.
        float angle = Math.Clamp(Velocity * 3.2f, -28f, 65f);

        var state = g.Save();
        g.TranslateTransform(X + Size.Width / 2f, Y + Size.Height / 2f);
        g.RotateTransform(angle);

        var body = new RectangleF(-Size.Width / 2f, -Size.Height / 2f, Size.Width, Size.Height);

        using (var shadow = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
        {
            g.FillEllipse(shadow, body.X + 2f, body.Y + 3f, body.Width, body.Height);
        }

        using (var bodyBrush = new SolidBrush(Color.FromArgb(255, 214, 64)))
        {
            g.FillEllipse(bodyBrush, body);
        }

        using (var outline = new Pen(Color.FromArgb(160, 120, 20), 2f))
        {
            g.DrawEllipse(outline, body);
        }

        // Kanat
        using (var wingBrush = new SolidBrush(Color.FromArgb(245, 245, 245)))
        {
            g.FillEllipse(wingBrush, -12f, 0f, 18f, 11f);
        }

        // Goz
        using (var eyeWhite = new SolidBrush(Color.White))
        using (var pupil = new SolidBrush(Color.FromArgb(30, 30, 30)))
        {
            g.FillEllipse(eyeWhite, 3f, -9f, 11f, 11f);
            g.FillEllipse(pupil, 7f, -6f, 5f, 5f);
        }

        // Gaga
        using (var beak = new SolidBrush(Color.FromArgb(240, 120, 40)))
        {
            g.FillPolygon(beak, new[]
            {
                new PointF(14f, -2f),
                new PointF(26f, 2f),
                new PointF(14f, 6f),
            });
        }

        g.Restore(state);
    }
}
