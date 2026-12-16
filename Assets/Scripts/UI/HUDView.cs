using UnityEngine;
using UnityEngine.UI;

/// <summary>Máu, mana, bình thuốc và chiêu thức của người chơi.</summary>
public class HUDView : MonoBehaviour {
    private const float LowHealthRatio = 0.3f;

    [SerializeField] private CanvasGroup group;

    [Header("Chỉ số")]
    [SerializeField] private StatBar healthBar;
    [SerializeField] private StatBar energyBar;
    [SerializeField] private Image lowHealthVignette;

    [Header("Ô hành động")]
    [SerializeField] private ActionSlot healthPotionSlot;
    [SerializeField] private ActionSlot manaPotionSlot;
    [SerializeField] private ActionSlot rangedSlot;
    [SerializeField] private ActionSlot specialSlot;

    private PlayerController player;
    private HealthSystem health;
    private EnergySystem energy;
    private PlayerInventory inventory;

    void Update() {
        group.alpha = Mathf.MoveTowards(group.alpha, DialogueManager.IsOpen ? 0f : 1f, 6f * Time.deltaTime);

        // Cắt cảnh có thể đổi nhân vật (Player <-> Player_CutScene) nên phải bám lại khi cần.
        if (player == null || !player.gameObject.activeInHierarchy) Bind();
        if (player == null) return;

        UpdateSlots();
        UpdateVignette();
    }

    private void Bind() {
        Unbind();
        GameObject found = GameObject.FindGameObjectWithTag("Player");
        if (found == null || !found.TryGetComponent(out player)) return;

        health = found.GetComponent<HealthSystem>();
        energy = found.GetComponent<EnergySystem>();
        inventory = found.GetComponent<PlayerInventory>();

        health.OnHealthChanged.AddListener(healthBar.SetValue);
        energy.OnEnergyChanged.AddListener(energyBar.SetValue);
        inventory.Changed += UpdatePotions;

        healthBar.SetValue(health.currentHealth, health.maxHealth);
        energyBar.SetValue(energy.currentEnergy, energy.maxEnergy);
        healthBar.Snap();
        energyBar.Snap();
        UpdatePotions();
    }

    private void Unbind() {
        if (health != null) health.OnHealthChanged.RemoveListener(healthBar.SetValue);
        if (energy != null) energy.OnEnergyChanged.RemoveListener(energyBar.SetValue);
        if (inventory != null) inventory.Changed -= UpdatePotions;
        player = null;
    }

    void OnDestroy() => Unbind();

    private void UpdatePotions() {
        healthPotionSlot.SetCount(inventory.HealthPotions, inventory.maxPotions);
        manaPotionSlot.SetCount(inventory.ManaPotions, inventory.maxPotions);
    }

    private void UpdateSlots() {
        float cooldown = inventory.CooldownRatio;
        healthPotionSlot.SetAvailable(inventory.HealthPotions > 0);
        healthPotionSlot.SetOverlay(inventory.HealthPotions > 0 ? cooldown : 0f);
        manaPotionSlot.SetAvailable(inventory.ManaPotions > 0);
        manaPotionSlot.SetOverlay(inventory.ManaPotions > 0 ? cooldown : 0f);

        // Với chiêu thức, lớp phủ rút dần trong lúc gồng: hết lớp phủ là thả phím được.
        rangedSlot.SetAvailable(energy.HasEnough(player.rangedAttackCost));
        rangedSlot.SetOverlay(player.IsChargingRanged ? 1f - player.ChargeProgress : 0f);
        specialSlot.SetAvailable(energy.HasEnough(player.specialAttackCost));
        specialSlot.SetOverlay(player.IsChargingSpecial ? 1f - player.ChargeProgress : 0f);
    }

    private void UpdateVignette() {
        float danger = health.IsDead ? 1f : Mathf.Clamp01((LowHealthRatio - health.Ratio) / LowHealthRatio);
        float pulse = 0.75f + 0.25f * Mathf.Sin(Time.time * 5f);
        Color color = lowHealthVignette.color;
        color.a = danger > 0f ? Mathf.Lerp(0.25f, 0.7f, danger) * pulse : 0f;
        lowHealthVignette.color = color;
    }
}
