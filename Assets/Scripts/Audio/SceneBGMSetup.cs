using UnityEngine;

public class SceneBGMSetup : MonoBehaviour {
    public AudioClip backgroundMusic;
    [Range(0f, 1f)]
    public float sceneVolume = 1f;
    public bool playOnStart = true;
    void Start() {
        if (playOnStart) {
            TriggerMusic();
        }
    }

    public void TriggerMusic() {
        if (AudioManager.Instance == null) return;
        if (backgroundMusic != null) {
            AudioManager.Instance.PlayBGM(backgroundMusic, sceneVolume);
        } else {
            AudioManager.Instance.StopBGM();
        }
    }
}