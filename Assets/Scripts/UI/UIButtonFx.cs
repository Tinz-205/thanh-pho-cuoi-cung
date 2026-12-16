using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Âm thanh và hiệu ứng phóng nhẹ cho nút bấm (chuột, bàn phím và tay cầm).</summary>
public class UIButtonFx : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler, IPointerClickHandler, ISubmitHandler {
    private const float SelectedScale = 1.05f;

    private float targetScale = 1f;

    public void OnPointerEnter(PointerEventData eventData) {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData eventData) => targetScale = SelectedScale;
    public void OnDeselect(BaseEventData eventData) => targetScale = 1f;
    public void OnPointerClick(PointerEventData eventData) => PlayClick();
    public void OnSubmit(BaseEventData eventData) => PlayClick();

    void OnDisable() {
        targetScale = 1f;
        transform.localScale = Vector3.one;
    }

    void Update() {
        float scale = Mathf.Lerp(transform.localScale.x, targetScale, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));
        transform.localScale = Vector3.one * scale;
    }

    private static void PlayClick() {
        if (AudioManager.Instance) AudioManager.Instance.PlayClick();
    }
}
