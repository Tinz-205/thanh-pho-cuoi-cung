using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Số sát thương / hồi phục bay lên trên đầu nhân vật. Có pool để không tạo rác bộ nhớ.</summary>
public class DamagePopup : MonoBehaviour {
    private const float LifeTime = 0.8f;

    private static readonly Color NormalColor = new Color(1f, 0.97f, 0.9f);
    private static readonly Color CriticalColor = new Color(1f, 0.82f, 0.28f);
    private static readonly Color PlayerHurtColor = new Color(1f, 0.38f, 0.42f);
    private static readonly Color HealColor = new Color(0.5f, 1f, 0.55f);
    private static readonly Color ManaColor = new Color(0.5f, 0.78f, 1f);

    private static readonly Stack<DamagePopup> Pool = new();

    private static Material shadowMaterial;

    private TextMeshPro label;
    private Vector3 velocity;
    private float age;
    private float baseScale;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPool() => Pool.Clear();

    public static void ShowDamage(Vector3 position, int amount, bool isCritical, bool isPlayer) {
        Color color = isPlayer ? PlayerHurtColor : isCritical ? CriticalColor : NormalColor;
        Spawn(position, isCritical ? $"{amount}!" : amount.ToString(), color, isCritical ? 1.45f : 1f);
    }

    public static void ShowHeal(Vector3 position, int amount) => Spawn(position, $"+{amount}", HealColor, 1.1f);

    public static void ShowMana(Vector3 position, int amount) => Spawn(position, $"+{amount} MP", ManaColor, 1f);

    private static void Spawn(Vector3 position, string text, Color color, float scale) {
        DamagePopup popup = null;
        while (Pool.Count > 0 && popup == null) popup = Pool.Pop(); // bỏ qua phần tử đã bị huỷ theo scene cũ
        if (popup == null) popup = Create();

        popup.transform.position = position + new Vector3(Random.Range(-0.4f, 0.4f), 0.2f, -1f);
        popup.velocity = new Vector3(Random.Range(-0.8f, 0.8f), 4.2f, 0f);
        popup.age = 0f;
        popup.baseScale = scale;
        popup.label.text = text;
        popup.label.color = color;
        popup.gameObject.SetActive(true);
    }

    private static DamagePopup Create() {
        var go = new GameObject("DamagePopup");
        var popup = go.AddComponent<DamagePopup>();
        popup.label = go.AddComponent<TextMeshPro>();
        popup.label.alignment = TextAlignmentOptions.Center;
        popup.label.textWrappingMode = TextWrappingModes.NoWrap;
        popup.label.fontSize = 8f;
        popup.label.fontSharedMaterial = GetShadowMaterial(popup.label);
        popup.label.sortingOrder = 500;
        return popup;
    }

    // Dùng chung một material có bóng đổ để số nổi rõ trên nền sáng.
    private static Material GetShadowMaterial(TMP_Text text) {
        if (shadowMaterial != null) return shadowMaterial;
        shadowMaterial = new Material(text.fontSharedMaterial);
        shadowMaterial.EnableKeyword(ShaderUtilities.Keyword_Underlay);
        shadowMaterial.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0.07f, 0.03f, 0.12f, 1f));
        shadowMaterial.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0.4f);
        shadowMaterial.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.4f);
        shadowMaterial.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.6f);
        return shadowMaterial;
    }

    void Update() {
        age += Time.deltaTime;
        if (age >= LifeTime) {
            gameObject.SetActive(false);
            Pool.Push(this);
            return;
        }

        transform.position += velocity * Time.deltaTime;
        velocity.y = Mathf.MoveTowards(velocity.y, 0.4f, 9f * Time.deltaTime);

        float pop = age < 0.1f ? Mathf.Lerp(0.5f, 1.2f, age / 0.1f) : Mathf.Lerp(1.2f, 1f, (age - 0.1f) / 0.12f);
        transform.localScale = Vector3.one * (baseScale * pop);
        label.alpha = Mathf.Clamp01((LifeTime - age) / 0.3f);
    }
}
