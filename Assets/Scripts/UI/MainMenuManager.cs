using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour {
    public string firstLevelName;

    [Header("Bảng")]
    [SerializeField] private UIPanel mainPanel;
    [SerializeField] private UIPanel settingsPanel;
    [SerializeField] private UIPanel helpPanel;
    [SerializeField] private Button continueButton;

    void Start() {
        Time.timeScale = 1f;
        continueButton.interactable = GameSession.HasSave;
        mainPanel.Show();
        if (GameSession.HasSave) continueButton.Select();
    }

    void Update() {
        if (GameInput.Pause.WasPressedThisFrame() && !mainPanel.IsVisible) BackToMain();
    }

    public void StartGame() {
        GameSession.StartNewGame();
        SceneLoader.Load(firstLevelName);
    }

    public void ContinueGame() {
        GameSession.RestoreCheckpoint();
        SceneLoader.Load(GameSession.SavedScene);
    }

    public void OpenSettings() {
        mainPanel.Hide();
        settingsPanel.Show();
    }

    public void OpenHelp() {
        mainPanel.Hide();
        helpPanel.Show();
    }

    public void BackToMain() {
        settingsPanel.Hide();
        helpPanel.Hide();
        mainPanel.Show();
    }

    public void QuitGame() {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
