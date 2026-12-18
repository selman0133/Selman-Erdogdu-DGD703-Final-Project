using UnityEngine;

public static class GameData
{
    public const int MaxLevel = 3;

    private const string LevelKey = "Game_CurrentLevel";
    private const string CoinsKey = "Game_Coins";

    // Oynanacak level. Menüden Level butonuna basınca ayarlanır, Restart aynı leveli tekrar oynatır.
    public static int PlayLevel { get; set; }

    public static int CurrentLevel
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(LevelKey, 1), 1, MaxLevel); }
        set
        {
            PlayerPrefs.SetInt(LevelKey, Mathf.Clamp(value, 1, MaxLevel));
            PlayerPrefs.Save();
        }
    }

    public static int Coins
    {
        get { return Mathf.Max(0, PlayerPrefs.GetInt(CoinsKey, 0)); }
        set
        {
            PlayerPrefs.SetInt(CoinsKey, Mathf.Max(0, value));
            PlayerPrefs.Save();
            if (CoinsChanged != null) CoinsChanged();
        }
    }

    // Coin miktarı değişince (mağaza alışverişi gibi) göstergeleri yenilemek için.
    public static event System.Action CoinsChanged;

    // İlerleme sıfırlanınca ana menü yazılarını yenilemek için.
    public static event System.Action ProgressReset;

    // Level 1'e ve 0 coine döner (Settings > Reset Progress).
    public static void ResetProgress()
    {
        PlayerPrefs.SetInt(LevelKey, 1);
        PlayerPrefs.SetInt(CoinsKey, 0);
        PlayerPrefs.Save();
        SkinData.ResetAll();
        TutorialPanel.ResetSeen();
        PlayLevel = 0;
        PendingCoinGain = 0;
        PendingCoinStart = 0;

        if (ProgressReset != null) ProgressReset();
    }

    // Ana menüde coin uçuş animasyonu için: kazanılan miktar ve animasyondan önceki toplam.
    public static int PendingCoinGain { get; set; }
    public static int PendingCoinStart { get; set; }

    public static void CompleteLevel(int coinsEarned)
    {
        PendingCoinStart = Coins;
        PendingCoinGain = coinsEarned;
        Coins += coinsEarned;

        // Son levelde kalır (CurrentLevel MaxLevel'i aşamaz). Baştan başlamak için Settings > Reset Progress.
        CurrentLevel = CurrentLevel + 1;
    }
}
