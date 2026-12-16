using UnityEngine;
using UnityEngine.UI;

/// <summary>Thanh máu trên đầu quái: chỉ hiện sau khi quái bị đánh, boss dùng thanh riêng trên HUD.</summary>
public class EnemyUI : MonoBehaviour {
    private const float Smooth = 14f;

    public Slider healthSlider;

    private GameObject canvasObject;
    private float target;
    private bool isBoss;

    void Awake() {
        canvasObject = healthSlider.GetComponentInParent<Canvas>(true).gameObject;
        healthSlider.minValue = 0f;
        healthSlider.maxValue = 1f;
        healthSlider.interactable = false;
        healthSlider.value = target = 1f;

        var brain = GetComponent<EnemyBrain>();
        isBoss = brain != null && brain.data != null && brain.data.isBoss;
        canvasObject.SetActive(false);
    }

    // Được gọi từ sự kiện OnHealthChanged của HealthSystem (gán sẵn trong prefab).
    public void UpdateHealth(int currentHealth, int maxHealth) {
        target = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
        if (canvasObject != null) canvasObject.SetActive(!isBoss && currentHealth > 0 && currentHealth < maxHealth);
    }

    void Update() {
        healthSlider.value = Mathf.Lerp(healthSlider.value, target, 1f - Mathf.Exp(-Smooth * Time.deltaTime));
    }
}
