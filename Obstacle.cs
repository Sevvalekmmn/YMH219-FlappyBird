using System.Drawing;

namespace YMH219.FlappyBird;

/// <summary>
/// Ekranda sagdan sola hareket eden boru engeli.
/// Ust ve alt boru tek nesnede tutulur, aradaki bosluk skor icin kullanilir.
/// </summary>
public sealed class Obstacle
{
    public const float Width = 72f;
    public const float GapHeight = 165f;

    public float X { get; set; }
    public float GapY { get; set; }
    public bool Passed { get; set; }

    public RectangleF TopPipe => new(X, 0f, Width, GapY);

    public RectangleF BottomPipe(float groundY) =>
        new(X, GapY + GapHeight, Width, Math.Max(0f, groundY - (GapY + GapHeight)));

    public bool IsOffScreen => X + Width < -20f;

    public void Move(float deltaX) => X += deltaX;

    public bool CollidesWith(RectangleF target, float groundY)
    {
        // Carpismayi biraz toleransli yapmak icin hedef alani kucultulur.
        var hitbox = RectangleF.Inflate(target, -4f, -4f);
        return hitbox.IntersectsWith(TopPipe) || hitbox.IntersectsWith(BottomPipe(groundY));
    }

    public void Draw(Graphics g, float groundY)
    {
        DrawPipe(g, TopPipe, capAtBottom: true);
        DrawPipe(g, BottomPipe(groundY), capAtBottom: false);
    }

    private static void DrawPipe(Graphics g, RectangleF rect, bool capAtBottom)
    {
        if (rect.Height <= 0f)
        {
            return;
        }

        const float capHeight = 26f;
        const float capOverhang = 6f;

        using var body = new SolidBrush(Color.FromArgb(76, 175, 80));
        using var light = new SolidBrush(Color.FromArgb(129, 199, 132));
        using var dark = new SolidBrush(Color.FromArgb(56, 142, 60));
        using var border = new Pen(Color.FromArgb(27, 94, 32), 2f);

        g.FillRectangle(body, rect);
        g.FillRectangle(light, rect.X + 6f, rect.Y, 8f, rect.Height);
        g.FillRectangle(dark, rect.Right - 12f, rect.Y, 8f, rect.Height);

        var cap = capAtBottom
            ? new RectangleF(rect.X - capOverhang, rect.Bottom - capHeight, rect.Width + capOverhang * 2, capHeight)
            : new RectangleF(rect.X - capOverhang, rect.Y, rect.Width + capOverhang * 2, capHeight);

        g.FillRectangle(body, cap);
        g.DrawRectangle(border, cap.X, cap.Y, cap.Width, cap.Height);
    }
}
