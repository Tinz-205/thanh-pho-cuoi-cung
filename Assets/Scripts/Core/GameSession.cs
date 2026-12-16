using UnityEngine;

/// <summary>
/// Dữ liệu sống qua nhiều scene trong một lượt chơi: số bình thuốc, thống kê, tiến trình lưu.
/// </summary>
public static class GameSession {
    private const string KeyScene = "save.scene";
    private const string KeyHealthPotions = "save.healthPotions";
    private const string KeyManaPotions = "save.manaPotions";

    public const int StartHealthPotions = 2;
    public const int StartManaPotions = 1;

    public static int HealthPotions { get; set; } = StartHealthPotions;
    public static int ManaPotions { get; set; } = StartManaPotions;

    public static int Kills { get; private set; }
    public static int PotionsUsed { get; set; }
    public static float PlayTime { get; set; }

    public static bool HasSave => !string.IsNullOrEmpty(SavedScene);
    public static string SavedScene => PlayerPrefs.GetString(KeyScene, "");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => ResetRun();

    private static void ResetRun() {
        HealthPotions = StartHealthPotions;
        ManaPotions = StartManaPotions;
        Kills = 0;
        PotionsUsed = 0;
        PlayTime = 0f;
    }

    public static void StartNewGame() {
        PlayerPrefs.DeleteKey(KeyScene);
        PlayerPrefs.DeleteKey(KeyHealthPotions);
        PlayerPrefs.DeleteKey(KeyManaPotions);
        ResetRun();
    }

    /// <summary>Gọi khi bắt đầu một màn: ghi lại tiến trình để "Tiếp tục" và "Chơi lại".</summary>
    public static void SaveCheckpoint(string sceneName) {
        PlayerPrefs.SetString(KeyScene, sceneName);
        PlayerPrefs.SetInt(KeyHealthPotions, HealthPotions);
        PlayerPrefs.SetInt(KeyManaPotions, ManaPotions);
        PlayerPrefs.Save();
    }

    /// <summary>Khôi phục số bình thuốc về lúc vừa vào màn (khi chơi lại hoặc tiếp tục).</summary>
    public static void RestoreCheckpoint() {
        HealthPotions = PlayerPrefs.GetInt(KeyHealthPotions, StartHealthPotions);
        ManaPotions = PlayerPrefs.GetInt(KeyManaPotions, StartManaPotions);
    }

    public static void ClearSave() => PlayerPrefs.DeleteKey(KeyScene);

    public static void RegisterKill() => Kills++;
}
