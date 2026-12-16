using UnityEngine;

/// <summary>Vùng sát thương cận chiến của người chơi.</summary>
public class Hitbox : MonoBehaviour {
    public int damage;
    [Range(0f, 1f)] public float criticalChance = 0.1f;
    public float criticalMultiplier = 1.75f;

    void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Player")) return;
        if (!collision.TryGetComponent(out HealthSystem enemyHealth)) return;

        bool isCritical = Random.value < criticalChance;
        int finalDamage = isCritical ? Mathf.RoundToInt(damage * criticalMultiplier) : damage;
        enemyHealth.TakeDamage(finalDamage, transform.root.position, isCritical);
    }
}
