using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YMH219.FlappyBird;

/// <summary>
/// Oyunun ana formu. Timer ile oyun dongusunu calistirir,
/// klavye olaylarini isler ve tum sahneyi cizer.
/// </summary>
public sealed class GameForm : Form
{
    private readonly GameState _state = new();
    private readonly Player _player = new();
    private readonly List<Obstacle> _obstacles = new();
    private readonly Random _random = new();
    private readonly System.Windows.Forms.Timer _gameTimer = new() { Interval = 16 };
    private readonly Button _newGameButton = new();

    private float _spawnCountdown;
    private int _frame;

    public GameForm()
    {
        Text = "YMH219 - Flappy Bird";
        ClientSize = new Size(900, 640);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        DoubleBuffered = true;
        KeyPreview = true;
        BackColor = Color.FromArgb(113, 197, 207);
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);

        _newGameButton.Text = "Yeni Oyun (R)";
        _newGameButton.Size = new Size(130, 32);
        _newGameButton.Location = new Point(ClientSize.Width - 145, 12);
        _newGameButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _newGameButton.FlatStyle = FlatStyle.Flat;
        _newGameButton.BackColor = Color.FromArgb(255, 241, 118);
        _newGameButton.FlatAppearance.BorderColor = Color.FromArgb(120, 100, 20);
        _newGameButton.Cursor = Cursors.Hand;
        _newGameButton.Click += (_, _) => StartNewGame();
        Controls.Add(_newGameButton);

        _gameTimer.Tick += GameTimer_Tick;
        _gameTimer.Start();

        KeyDown += GameForm_KeyDown;
        ResetScene();
    }

    private float GroundY => ClientSize.Height - GameState.GroundHeight;

    private void ResetScene()
    {
        _obstacles.Clear();
        _player.Reset(GroundY / 2f - _player.Size.Height / 2f);
        _spawnCountdown = 45f;
        _state.Status = GameStatus.Ready;
        Invalidate();
    }

    private void StartNewGame()
    {
        _state.StartNewGame();
        _obstacles.Clear();
        _player.Reset(GroundY / 2f - _player.Size.Height / 2f);
        _spawnCountdown = 45f;
        _frame = 0;
        Invalidate();
    }

    private void GameForm_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
            case Keys.Up:
            case Keys.W:
                if (_state.Status == GameStatus.Ready)
                {
                    StartNewGame();
                    _player.Flap();
                }
                else if (_state.Status == GameStatus.Running)
                {
                    _player.Flap();
                }
                e.Handled = true;
                break;

            case Keys.R:
                StartNewGame();
                e.Handled = true;
                break;

            case Keys.Escape:
                Close();
                break;
        }
    }

    private void GameTimer_Tick(object? sender, EventArgs e)
    {
        _frame++;

        if (_state.Status != GameStatus.Running)
        {
            Invalidate();
            return;
        }

        _player.Update(GroundY);

        // Engelleri hareket ettir ve skoru isle.
        foreach (var obstacle in _obstacles)
        {
            obstacle.Move(-_state.Speed);

            if (!obstacle.Passed && obstacle.X + Obstacle.Width < _player.X)
            {
                obstacle.Passed = true;
                _state.AddScore();
            }
        }

        _obstacles.RemoveAll(o => o.IsOffScreen);

        // Yeni engel uretimi: hiz arttikca uretim sikligi da artar.
        _spawnCountdown -= 1f;
        if (_spawnCountdown <= 0f)
        {
            SpawnObstacle();
            _spawnCountdown = Math.Max(55f, 105f - _state.Speed * 6f);
        }

        if (CheckCollisions())
        {
            _state.EndGame();
        }

        Invalidate();
    }

    private void SpawnObstacle()
    {
        const float minGapY = 70f;
        float maxGapY = GroundY - Obstacle.GapHeight - 90f;
        if (maxGapY <= minGapY)
        {
            maxGapY = minGapY + 1f;
        }

        _obstacles.Add(new Obstacle
        {
            X = ClientSize.Width + 20f,
            GapY = minGapY + (float)_random.NextDouble() * (maxGapY - minGapY),
        });
    }

    private bool CheckCollisions()
    {
        if (_player.Bounds.Bottom >= GroundY)
        {
            return true;
        }

        foreach (var obstacle in _obstacles)
        {
            if (obstacle.CollidesWith(_player.Bounds, GroundY))
            {
                return true;
            }
        }

        return false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        DrawSky(g);
        DrawClouds(g);

        foreach (var obstacle in _obstacles)
        {
            obstacle.Draw(g, GroundY);
        }

        DrawGround(g);
        _player.Draw(g);
        DrawHud(g);

        if (_state.Status == GameStatus.Ready)
        {
            DrawReadyOverlay(g);
        }
        else if (_state.Status == GameStatus.GameOver)
        {
            DrawGameOverOverlay(g);
        }
    }

    private void DrawSky(Graphics g)
    {
        using var brush = new LinearGradientBrush(
            new Rectangle(0, 0, ClientSize.Width, Math.Max(1, (int)GroundY)),
            Color.FromArgb(126, 200, 227),
            Color.FromArgb(196, 233, 240),
            LinearGradientMode.Vertical);
        g.FillRectangle(brush, 0, 0, ClientSize.Width, GroundY);
    }

    private void DrawClouds(Graphics g)
    {
        using var cloud = new SolidBrush(Color.FromArgb(230, 255, 255, 255));
        for (var i = 0; i < 5; i++)
        {
            float speed = 0.25f + i * 0.08f;
            float x = ((_frame * speed) + i * 230f) % (ClientSize.Width + 200f) - 100f;
            float y = 60f + i * 42f;
            g.FillEllipse(cloud, x, y, 90f, 34f);
            g.FillEllipse(cloud, x + 26f, y - 16f, 60f, 40f);
            g.FillEllipse(cloud, x + 55f, y + 2f, 70f, 28f);
        }
    }

    private void DrawGround(Graphics g)
    {
        var groundRect = new RectangleF(0, GroundY, ClientSize.Width, GameState.GroundHeight);

        using (var soil = new SolidBrush(Color.FromArgb(222, 184, 110)))
        {
            g.FillRectangle(soil, groundRect);
        }

        using (var grass = new SolidBrush(Color.FromArgb(120, 190, 90)))
        {
            g.FillRectangle(grass, 0, GroundY, ClientSize.Width, 14f);
        }

        using var stripe = new Pen(Color.FromArgb(200, 160, 90), 2f);
        for (var x = -40; x < ClientSize.Width + 40; x += 34)
        {
            float offset = (_frame * _state.Speed) % 34f;
            g.DrawLine(stripe, x - offset, GroundY + 22f, x - offset + 16f, GroundY + 22f);
        }
    }

    private void DrawHud(Graphics g)
    {
        using var font = new Font("Segoe UI", 26f, FontStyle.Bold);
        using var small = new Font("Segoe UI", 11f, FontStyle.Bold);
        using var shadow = new SolidBrush(Color.FromArgb(90, 0, 0, 0));
        using var white = new SolidBrush(Color.White);

        var scoreText = _state.Score.ToString();
        var size = g.MeasureString(scoreText, font);
        g.DrawString(scoreText, font, shadow, (ClientSize.Width - size.Width) / 2f + 2f, 18f);
        g.DrawString(scoreText, font, white, (ClientSize.Width - size.Width) / 2f, 16f);

        g.DrawString($"Rekor: {_state.HighScore}", small, shadow, 20f, 20f);
        g.DrawString($"Rekor: {_state.HighScore}", small, white, 19f, 19f);

        g.DrawString($"Seviye {_state.Level}  |  Hiz {_state.Speed:0.0}", small, shadow, 20f, 42f);
        g.DrawString($"Seviye {_state.Level}  |  Hiz {_state.Speed:0.0}", small, white, 19f, 41f);
    }

    private void DrawReadyOverlay(Graphics g)
    {
        using var title = new Font("Segoe UI", 34f, FontStyle.Bold);
        using var text = new Font("Segoe UI", 14f);
        using var panel = new SolidBrush(Color.FromArgb(160, 0, 0, 0));
        using var white = new SolidBrush(Color.White);

        var box = new RectangleF(ClientSize.Width / 2f - 250f, ClientSize.Height / 2f - 120f, 500f, 190f);
        g.FillRectangle(panel, box);

        DrawCentered(g, "Flappy Bird", title, white, box.Y + 18f);
        DrawCentered(g, "Baslamak icin SPACE veya yukari ok tusuna bas", text, white, box.Y + 92f);
        DrawCentered(g, "Ziplamak: SPACE / YUKARI / W     Yeniden: R", text, white, box.Y + 122f);
        DrawCentered(g, "Cikis: ESC", text, white, box.Y + 152f);
    }

    private void DrawGameOverOverlay(Graphics g)
    {
        using var title = new Font("Segoe UI", 32f, FontStyle.Bold);
        using var text = new Font("Segoe UI", 14f);
        using var panel = new SolidBrush(Color.FromArgb(175, 20, 10, 10));
        using var white = new SolidBrush(Color.White);
        using var accent = new SolidBrush(Color.FromArgb(255, 214, 64));

        var box = new RectangleF(ClientSize.Width / 2f - 230f, ClientSize.Height / 2f - 110f, 460f, 180f);
        g.FillRectangle(panel, box);

        DrawCentered(g, "OYUN BITTI", title, accent, box.Y + 16f);
        DrawCentered(g, $"Skor: {_state.Score}    Rekor: {_state.HighScore}", text, white, box.Y + 88f);
        DrawCentered(g, "Yeniden baslatmak icin R tusuna bas", text, white, box.Y + 124f);
    }

    private void DrawCentered(Graphics g, string value, Font font, Brush brush, float y)
    {
        var size = g.MeasureString(value, font);
        g.DrawString(value, font, brush, (ClientSize.Width - size.Width) / 2f, y);
    }

    /// <summary>README ekran goruntuleri icin sahneyi hazirlar.</summary>
    internal void PrepareDemoScene(int score, bool gameOver, bool ready = false)
    {
        _state.StartNewGame();
        for (var i = 0; i < score; i++)
        {
            _state.AddScore();
        }

        _obstacles.Clear();

        if (ready)
        {
            _state.Status = GameStatus.Ready;
            _player.Reset(GroundY / 2f - _player.Size.Height / 2f);
            _frame = 0;
            return;
        }

        _obstacles.Add(new Obstacle { X = 520f, GapY = 150f });
        _obstacles.Add(new Obstacle { X = 760f, GapY = 250f });
        _player.Reset(GroundY / 2f - 40f);
        _player.Velocity = -3f;
        _frame = 120;

        if (gameOver)
        {
            _state.EndGame();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _gameTimer.Dispose();
        }

        base.Dispose(disposing);
    }
}
