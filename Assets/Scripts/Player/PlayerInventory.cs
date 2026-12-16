using System;
using UnityEngine;

/// <summary>
/// Túi bình thuốc của người chơi. Bình lớn nhặt được sẽ cất vào túi, bấm 1 (máu) / 2 (mana) để dùng.
/// Số lượng được giữ lại khi qua màn nhờ GameSession.
/// </summary>
[RequireComponent(typeof(HealthSystem), typeof(EnergySystem))]
public class PlayerInventory : MonoBehaviour {
    [Header("Sức chứa")]
    public int maxPotions = 5;

    [Header("Hiệu quả mỗi bình")]
    public int healthPerPotion = 150;
    public int manaPerPotion = 50;
    public float cooldown = 1.5f;

    private HealthSystem health;
    private EnergySystem energy;
    private float readyTime;

    public event Action Changed;

    public int HealthPotions => GameSession.HealthPotions;
    public int ManaPotions => GameSession.ManaPotions;
    /// <summary>1 = vừa dùng xong, 0 = sẵn sàng.</summary>
    public float CooldownRatio => cooldown > 0f ? Mathf.Clamp01((readyTime - Time.time) / cooldown) : 0f;

    void Awake() {
        health = GetComponent<HealthSystem>();
        energy = GetComponent<EnergySystem>();
    }

    void Update() {
        if (Time.timeScale <= 0f || health.IsDead) return;
        if (GameInput.HealthPotion.WasPressedThisFrame()) UseHealthPotion();
        if (GameInput.ManaPotion.WasPressedThisFrame()) UseManaPotion();
    }

    public bool TryAddHealthPotion() {
        if (GameSession.HealthPotions >= maxPotions) return false;
        GameSession.HealthPotions++;
        Changed?.Invoke();
        return true;
    }

    public bool TryAddManaPotion() {
        if (GameSession.ManaPotions >= maxPotions) return false;
        GameSession.ManaPotions++;
        Changed?.Invoke();
        return true;
    }

    private void UseHealthPotion() {
        if (Time.time < readyTime) return;
        if (GameSession.HealthPotions <= 0) { GameUI.Notify("Hết bình máu!"); return; }
        if (health.currentHealth >= health.maxHealth) { GameUI.Notify("Máu đang đầy"); return; }

        GameSession.HealthPotions--;
        health.Restore(healthPerPotion);
        FinishUse();
    }

    private void UseManaPotion() {
        if (Time.time < readyTime) return;
        if (GameSession.ManaPotions <= 0) { GameUI.Notify("Hết bình mana!"); return; }
        if (energy.currentEnergy >= energy.maxEnergy) { GameUI.Notify("Mana đang đầy"); return; }

        GameSession.ManaPotions--;
        int before = energy.currentEnergy;
        energy.Restore(manaPerPotion);
        DamagePopup.ShowMana(transform.position, energy.currentEnergy - before);
        FinishUse();
    }

    private void FinishUse() {
        readyTime = Time.time + cooldown;
        GameSession.PotionsUsed++;
        if (AudioManager.Instance) AudioManager.Instance.PlayPotion();
        Changed?.Invoke();
    }
}
