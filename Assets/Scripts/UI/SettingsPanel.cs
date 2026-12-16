using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Âm lượng và toàn màn hình. Giá trị được AudioManager lưu vào PlayerPrefs.</summary>
public class SettingsPanel : UIPanel {
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TextMeshProUGUI musicValue;
    [SerializeField] private TextMeshProUGUI sfxValue;
    [SerializeField] private Toggle fullscreenToggle;

    void Awake() {
        musicSlider.onValueChanged.AddListener(OnMusicChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        fullscreenToggle.onValueChanged.AddListener(isOn => Screen.fullScreen = isOn);
    }

    public override void Show() {
        base.Show();
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager != null) {
            musicSlider.SetValueWithoutNotify(audioManager.MusicVolume);
            sfxSlider.SetValueWithoutNotify(audioManager.SfxVolume);
        }
        fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
        RefreshLabels();
    }

    private void OnMusicChanged(float value) {
        if (AudioManager.Instance) AudioManager.Instance.SetMusicVolume(value);
        RefreshLabels();
    }

    private void OnSfxChanged(float value) {
        if (AudioManager.Instance) AudioManager.Instance.SetSfxVolume(value);
        RefreshLabels();
    }

    private void RefreshLabels() {
        musicValue.text = $"{Mathf.RoundToInt(musicSlider.value * 100f)}%";
        sfxValue.text = $"{Mathf.RoundToInt(sfxSlider.value * 100f)}%";
    }
}
