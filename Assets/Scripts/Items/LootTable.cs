using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Bảng vật phẩm rơi. Mỗi dòng được gieo xác suất độc lập.</summary>
[CreateAssetMenu(fileName = "New Loot Table", menuName = "Items/Loot Table")]
public class LootTable : ScriptableObject {
    [Serializable]
    public class Entry {
        public PickupItem prefab;
        [Range(0f, 1f)] public float chance = 0.3f;
        [Min(1)] public int minAmount = 1;
        [Min(1)] public int maxAmount = 1;
    }

    private const float ScatterSpeed = 3f;

    public List<Entry> entries = new();

    [Tooltip("Khi người chơi còn dưới 30% máu hoặc mana, tỉ lệ rơi bình tương ứng được nhân thêm.")]
    public float mercyMultiplier = 1.5f;

    public void Drop(Vector3 position, GameObject player) {
        float healthRatio = 1f, energyRatio = 1f;
        if (player != null) {
            if (player.TryGetComponent(out HealthSystem health)) healthRatio = health.Ratio;
            if (player.TryGetComponent(out EnergySystem energy) && energy.maxEnergy > 0) {
                energyRatio = (float)energy.currentEnergy / energy.maxEnergy;
            }
        }

        foreach (Entry entry in entries) {
            if (entry.prefab == null) continue;

            float ratio = entry.prefab.RestoresHealth ? healthRatio : energyRatio;
            float chance = ratio < 0.3f ? entry.chance * mercyMultiplier : entry.chance;
            if (UnityEngine.Random.value > chance) continue;

            int amount = UnityEngine.Random.Range(entry.minAmount, Mathf.Max(entry.minAmount, entry.maxAmount) + 1);
            for (int i = 0; i < amount; i++) Spawn(entry.prefab, position);
        }
    }

    private static void Spawn(PickupItem prefab, Vector3 position) {
        PickupItem item = Instantiate(prefab, position, Quaternion.identity);
        if (item.TryGetComponent(out Rigidbody2D body)) {
            body.linearVelocity = new Vector2(UnityEngine.Random.Range(-ScatterSpeed, ScatterSpeed), UnityEngine.Random.Range(3f, 5f));
        }
    }
}
