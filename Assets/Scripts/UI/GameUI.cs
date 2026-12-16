using UnityEngine;

/// <summary>
/// Gốc của toàn bộ giao diện trong màn chơi: HUD, hội thoại, tạm dừng, cài đặt, kết quả.
/// Chỉ cần kéo prefab GameUI vào scene, các thành phần tự tìm người chơi và GameManager.
/// </summary>
public class GameUI : MonoBehaviour {
    public static GameUI Instance { get; private set; }

    [Header("Bảng")]
    [SerializeField] private UIPanel pausePanel;
    [SerializeField] private UIPanel settingsPanel;
    [SerializeField] private UIPanel helpPanel;
    [SerializeField] private ResultPanel gameOverPanel;
    [SerializeField] private ResultPanel victoryPanel;

    [Header("Thông báo")]
    [SerializeField] private ToastList toasts;

    private GameManager game;

    void Awake() => Instance = this;

    void Start() {
        game = GameManager.Instance;
        if (game != null) game.StateChanged += OnStateChanged;
    }

    void OnDestroy() {
        if (game != null) game.StateChanged -= OnStateChanged;
        if (Instance == this) Instance = null;
    }

    public static void Notify(string message) {
        if (Instance != null && Instance.toasts != null) Instance.toasts.Show(message);
    }

    private void OnStateChanged(GameState state) {
        settingsPanel.Hide();
        helpPanel.Hide();
        pausePanel.SetVisible(state == GameState.Paused);
        if (state == GameState.GameOver) gameOverPanel.Show();
        if (state == GameState.Victory) victoryPanel.Show();
    }

    // ---- Các hàm gán cho nút bấm ----
    public void Resume() => game.ResumeGame();
    public void Restart() => game.RestartLevel();
    public void BackToMenu() => game.ReturnToMainMenu();

    public void OpenSettings() => Swap(pausePanel, settingsPanel);
    public void CloseSettings() => Swap(settingsPanel, pausePanel);
    public void OpenHelp() => Swap(pausePanel, helpPanel);
    public void CloseHelp() => Swap(helpPanel, pausePanel);

    private static void Swap(UIPanel from, UIPanel to) {
        from.Hide();
        to.Show();
    }
}
