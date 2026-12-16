using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Bảng giao diện có hiệu ứng hiện/ẩn, chạy được cả khi game đang tạm dừng.</summary>
[RequireComponent(typeof(CanvasGroup))]
public class UIPanel : MonoBehaviour {
    private const float FadeSpeed = 7f;

    [Tooltip("Khung nội dung sẽ phóng nhẹ khi hiện ra.")]
    [SerializeField] private RectTransform window;
    [Tooltip("Nút được chọn sẵn để điều khiển bằng bàn phím hoặc tay cầm.")]
    [SerializeField] private Selectable firstSelected;

    private CanvasGroup group;

    public bool IsVisible => gameObject.activeSelf;

    public void SetVisible(bool isVisible) {
        if (isVisible) Show();
        else Hide();
    }

    public virtual void Show() {
        gameObject.SetActive(true);
        if (group == null) group = GetComponent<CanvasGroup>();
        group.alpha = 0f;

        if (firstSelected != null && EventSystem.current != null) {
            EventSystem.current.SetSelectedGameObject(firstSelected.gameObject);
        }
    }

    public void Hide() => gameObject.SetActive(false);

    void Update() {
        if (group == null) group = GetComponent<CanvasGroup>();
        if (group.alpha >= 1f) return;

        group.alpha = Mathf.MoveTowards(group.alpha, 1f, FadeSpeed * Time.unscaledDeltaTime);
        if (window != null) window.localScale = Vector3.one * Mathf.Lerp(0.94f, 1f, group.alpha);
    }
}
