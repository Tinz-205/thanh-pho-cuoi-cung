using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, Paused, GameOver, Victory }

/// <summary>Quản lý trạng thái ván chơi. Giao diện (GameUI) chỉ lắng nghe StateChanged.</summary>
public class GameManager : MonoBehaviour {
    public const string MainMenuScene = "MainMenu";

    public static GameManager Instance { get; private set; }

    [SerializeField] private float gameOverDelay = 1.2f;
    [SerializeField] private float victoryDelay = 1.5f;

    public GameState State { get; private set; } = GameState.Playing;
    public event Action<GameState> StateChanged;

    private bool isEnding;

    void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
        GameSession.SaveCheckpoint(SceneManager.GetActiveScene().name);
    }

    void Start() {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && player.TryGetComponent(out HealthSystem health)) health.OnDeath.AddListener(TriggerGameOver);
    }

    void OnDestroy() {
        if (Instance == this) Instance = null;
    }

    void Update() {
        if (State == GameState.Playing) GameSession.PlayTime += Time.deltaTime;
        if (isEnding) return;

        if (GameInput.Pause.WasPressedThisFrame()) {
            if (State == GameState.Paused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame() {
        if (State != GameState.Playing || isEnding) return;
        Time.timeScale = 0f;
        SetState(GameState.Paused);
    }

    public void ResumeGame() {
        if (State != GameState.Paused) return;
        Time.timeScale = 1f;
        SetState(GameState.Playing);
    }

    public void TriggerGameOver() {
        if (isEnding) return;
        isEnding = true;
        StartCoroutine(EndRoutine(GameState.GameOver, 1f, gameOverDelay));
    }

    public void TriggerVictory() {
        if (isEnding) return;
        isEnding = true;
        GameSession.ClearSave();
        StartCoroutine(EndRoutine(GameState.Victory, 0.5f, victoryDelay));
    }

    private IEnumerator EndRoutine(GameState state, float slowMotion, float delay) {
        Time.timeScale = slowMotion;
        yield return new WaitForSecondsRealtime(delay);
        Time.timeScale = 0f;
        SetState(state);
    }

    private void SetState(GameState state) {
        State = state;
        StateChanged?.Invoke(state);
    }

    public void RestartLevel() {
        GameSession.RestoreCheckpoint();
        SceneLoader.Load(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu() => SceneLoader.Load(MainMenuScene);

    public void QuitGame() => Application.Quit();
}
