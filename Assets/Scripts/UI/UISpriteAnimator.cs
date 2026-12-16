using UnityEngine;
using UnityEngine.UI;

/// <summary>Chạy hoạt ảnh sprite trên UI Image (dùng cho hiệp sĩ ở màn hình chính).</summary>
[RequireComponent(typeof(Image))]
public class UISpriteAnimator : MonoBehaviour {
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPerSecond = 10f;

    private Image image;

    void Awake() => image = GetComponent<Image>();

    void Update() {
        if (frames.Length == 0) return;
        image.sprite = frames[(int)(Time.unscaledTime * framesPerSecond) % frames.Length];
    }
}
