using System;
using System.IO;

namespace YMH219.FlappyBird;

public enum GameStatus
{
    Ready,
    Running,
    GameOver,
}

/// <summary>
/// Oyunun hiz, skor ve durum bilgilerini tutan sinif.
/// Tum sayisal ayarlar tek yerde toplanir.
/// </summary>
public sealed class GameState
{
    public const float BaseSpeed = 3.4f;
    public const float MaxSpeed = 8.5f;
    public const float GroundHeight = 90f;

    public GameStatus Status { get; set; } = GameStatus.Ready;
    public int Score { get; private set; }
    public int HighScore { get; private set; }

    /// <summary>Skora gore artan engel hizi.</summary>
    public float Speed => Math.Min(BaseSpeed + Score * 0.12f, MaxSpeed);

    /// <summary>Her 5 puanda bir seviye artar.</summary>
    public int Level => Score / 5 + 1;

    public GameState()
    {
        HighScore = HighScoreStore.Load();
    }

    public void StartNewGame()
    {
        Score = 0;
        Status = GameStatus.Running;
    }

    public void AddScore()
    {
        Score++;
        if (Score > HighScore)
        {
            HighScore = Score;
            HighScoreStore.Save(HighScore);
        }
    }

    public void EndGame()
    {
        Status = GameStatus.GameOver;
        if (Score > HighScore)
        {
            HighScore = Score;
            HighScoreStore.Save(HighScore);
        }
    }
}

/// <summary>En yuksek skoru kullanici profilinde saklar.</summary>
public static class HighScoreStore
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "YMH219-FlappyBird");

    private static readonly string FilePath = Path.Combine(Folder, "highscore.txt");

    public static int Load()
    {
        try
        {
            return File.Exists(FilePath) && int.TryParse(File.ReadAllText(FilePath).Trim(), out var value)
                ? Math.Max(0, value)
                : 0;
        }
        catch (IOException)
        {
            return 0;
        }
        catch (UnauthorizedAccessException)
        {
            return 0;
        }
    }

    public static void Save(int score)
    {
        try
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FilePath, score.ToString());
        }
        catch (IOException)
        {
            // Skor kaydedilemezse oyun akisi bozulmasin.
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
