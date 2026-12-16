using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Thanh chỉ số có phần "vệt" tụt chậm phía sau để dễ thấy lượng vừa mất.</summary>
public class StatBar : MonoBehaviour {
    private const float FillSpeed = 12f;
    private const float TrailDelay = 0.4f;
    private const float TrailSpeed = 0.6f;

    [SerializeField] private RectTransform fill;
    [SerializeField] private RectTransform trail;
    [SerializeField] private TextMeshProUGUI valueText;

    private float target = 1f;
    private float current = 1f;
    private float trailValue = 1f;
    private float trailStartTime;

    public void SetValue(int value, int maxValue) {
        float next = maxValue > 0 ? Mathf.Clamp01((float)value / maxValue) : 0f;
        if (next < target) trailStartTime = Time.time + TrailDelay;
        target = next;
        if (valueText != null) valueText.text = $"{value} / {maxValue}";
    }

    public void Snap() {
        current = trailValue = target;
        Apply();
    }

    void Update() {
        current = Mathf.Lerp(current, target, 1f - Mathf.Exp(-FillSpeed * Time.deltaTime));
        if (trailValue < current) trailValue = current;
        else if (Time.time >= trailStartTime) trailValue = Mathf.MoveTowards(trailValue, current, TrailSpeed * Time.deltaTime);
        Apply();
    }

    private void Apply() {
        fill.anchorMax = new Vector2(current, 1f);
        if (trail != null) trail.anchorMax = new Vector2(trailValue, 1f);
    }
}
