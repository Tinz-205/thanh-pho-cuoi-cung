using UnityEngine;

public class AudioManager : MonoBehaviour {
    private const string KeyMusic = "settings.music";
    private const string KeySfx = "settings.sfx";

    public static AudioManager Instance { get; private set; }

    [Header("Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Clips - Global")]
    public AudioClip clickSound;
    public AudioClip pickupSound;
    public AudioClip potionSound;

    private float sceneMusicVolume = 1f;

    public float MusicVolume { get; private set; } = 0.8f;
    public float SfxVolume { get; private set; } = 1f;

    void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        MusicVolume = PlayerPrefs.GetFloat(KeyMusic, MusicVolume);
        SfxVolume = PlayerPrefs.GetFloat(KeySfx, SfxVolume);
        ApplyVolumes();
    }

    public void SetMusicVolume(float value) {
        MusicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KeyMusic, MusicVolume);
        ApplyVolumes();
    }

    public void SetSfxVolume(float value) {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KeySfx, SfxVolume);
        ApplyVolumes();
    }

    private void ApplyVolumes() {
        if (bgmSource) bgmSource.volume = sceneMusicVolume * MusicVolume;
        if (sfxSource) sfxSource.volume = SfxVolume;
    }

    public void PlaySFX(AudioClip clip, float volume = 1f) {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, volume);
    }

    public void PlayBGM(AudioClip clip, float volume = 1f) {
        if (clip == null || bgmSource == null) return;
        sceneMusicVolume = volume;
        ApplyVolumes();
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void StopBGM() {
        if (bgmSource == null) return;
        bgmSource.Stop();
        bgmSource.clip = null;
    }

    public void PlayClick() => PlaySFX(clickSound, 0.6f);
    public void PlayPickup() => PlaySFX(pickupSound, 0.6f);
    public void PlayPotion() => PlaySFX(potionSound, 0.7f);
}
