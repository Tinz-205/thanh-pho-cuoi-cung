using UnityEngine;

/// <summary>Sóng kiếm: bay thẳng và xuyên qua nhiều kẻ địch.</summary>
public class RangedAttack : MonoBehaviour {
    public float speed;
    public int damage;
    public float lifeTime;
    public Rigidbody2D rb;

    public void InitDirection(bool isFacingRight) {
        rb.linearVelocityX = (isFacingRight ? 1 : -1) * speed;
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D hit) {
        if (!hit.CompareTag("Enemy")) return;
        if (hit.TryGetComponent(out HealthSystem enemyHealth)) enemyHealth.TakeDamage(damage, transform.position);
    }
}
