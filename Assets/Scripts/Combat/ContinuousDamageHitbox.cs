using UnityEngine;

/// <summary>Vùng môi trường gây sát thương liên tục (nước, gai...).</summary>
public class ContinuousDamageHitbox : MonoBehaviour {
    public int damage = 10;
    public float damageCooldown = 1.0f;

    private float nextDamageTime;

    void OnTriggerStay2D(Collider2D collision) {
        if (Time.time < nextDamageTime || !collision.CompareTag("Player")) return;
        if (!collision.TryGetComponent(out HealthSystem playerHealth)) return;

        playerHealth.TakeDamage(damage);
        nextDamageTime = Time.time + damageCooldown;
    }
}
