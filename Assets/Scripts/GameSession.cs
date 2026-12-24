using UnityEngine;

// Remembers the chosen mode between scenes and stores one best score per mode.
public static class GameSession
{
    private const string ModeKey = "LastMode";

    public static GameMode Mode
    {
        get => (GameMode)PlayerPrefs.GetInt(ModeKey, (int)GameMode.Timed);
        set => PlayerPrefs.SetInt(ModeKey, (int)value);
    }

    public static int GetBest(GameMode mode)
    {
        return PlayerPrefs.GetInt(BestKey(mode), 0);
    }

    public static void SetBest(GameMode mode, int score)
    {
        PlayerPrefs.SetInt(BestKey(mode), score);
    }

    // Timed keeps the original key so old best scores are not lost
    private static string BestKey(GameMode mode)
    {
        return mode == GameMode.Timed ? "BestScore" : "BestScore" + mode;
    }
}
