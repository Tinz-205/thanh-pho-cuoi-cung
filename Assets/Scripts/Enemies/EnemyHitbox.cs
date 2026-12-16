using UnityEngine;

public class EnemyHitbox : MonoBehaviour {
    private EnemyBrain brain;

    void Awake() {
        brain = GetComponentInParent<EnemyBrain>();
    }

    void OnTriggerEnter2D(Collider2D collision) {
        if (!collision.CompareTag("Player")) return;
        if (collision.TryGetComponent(out HealthSystem playerHealth)) {
            playerHealth.TakeDamage(brain.GetCurrentAttackDamage(), brain.transform.position);
        }
    }
}
