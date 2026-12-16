using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy Data", menuName = "Enemy/Data/General Data")]
public class EnemyData : ScriptableObject {
    [Header("Thông tin")]
    public string displayName = "Quái vật";
    [TextArea(2, 4)] public string description;

    [Header("Stats")]
    public int maxHealth;
    public float moveSpeed;
    [Tooltip("Tốc độ khi đuổi theo người chơi = moveSpeed x giá trị này.")]
    public float chaseSpeedMultiplier = 1.2f;
    [Tooltip("Nhân vào sát thương của mọi chiêu trong moveSet.")]
    public float attackMultiplier = 1f;
    [Tooltip("Tỉ lệ giảm sát thương nhận vào (0.1 = giảm 10%).")]
    [Range(0f, 0.9f)] public float defense;
    [Tooltip("0 = bị đẩy lùi hoàn toàn, 1 = không bị đẩy lùi.")]
    [Range(0f, 1f)] public float knockbackResistance;
    public bool isFlying;
    public bool isBoss;

    [Header("Detection")]
    public float detectionRange;
    public float attackRange;
    public float detectionYThreshold;

    [Header("Wander")]
    public float wanderRange;

    [Header("Combat")]
    public AttackAction[] moveSet;

    [Header("Biến thể tinh anh")]
    [Tooltip("Xác suất quái xuất hiện ở dạng tinh anh: to hơn, trâu hơn, đánh đau hơn và chắc chắn rơi đồ hiếm.")]
    [Range(0f, 1f)] public float eliteChance;
    public float eliteHealthMultiplier = 1.8f;
    public float eliteAttackMultiplier = 1.3f;
    public Color eliteColor = new Color(1f, 0.72f, 0.45f);

    [Header("Boss - giai đoạn 2")]
    [Range(0f, 1f)] public float phase2HealthRatio = 0.5f;
    public float phase2SpeedMultiplier = 1.25f;
    public float phase2AttackMultiplier = 1.2f;

    [Header("Vật phẩm rơi")]
    public LootTable loot;
    public LootTable eliteLoot;
}
