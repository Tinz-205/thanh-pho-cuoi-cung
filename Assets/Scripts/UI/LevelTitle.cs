using TMPro;
using UnityEngine;

/// <summary>Tên màn chơi hiện lên rồi mờ đi khi vào màn.</summary>
[RequireComponent(typeof(CanvasGroup))]
public class LevelTitle : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI chapterText;
    [SerializeField] private TextMeshProUGUI titleText;

    [Header("Nội dung của màn")]
    [SerializeField] private string chapter;
    [SerializeField] private string title;

    private const float Delay = 0.6f;
    private const float FadeTime = 0.8f;
    private const float HoldTime = 2.2f;

    private CanvasGroup group;
    private float age;

    void Awake() {
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;
        chapterText.text = chapter;
        titleText.text = title;
        if (string.IsNullOrEmpty(title)) gameObject.SetActive(false);
    }

    void Update() {
        age += Time.deltaTime;
        float fadeIn = Mathf.Clamp01((age - Delay) / FadeTime);
        float fadeOut = Mathf.Clamp01((age - Delay - FadeTime - HoldTime) / FadeTime);
        group.alpha = fadeIn * (1f - fadeOut);
        if (fadeOut >= 1f) gameObject.SetActive(false);
    }
}
