using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class EnemyProjectile : MonoBehaviour {
    private Rigidbody2D rb;
    private EnemyProjectileData data;
    private Transform playerTransform;
    private ProjectileMovementStrategy strategy;
    private int damage;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
        GetComponent<Collider2D>().isTrigger = true;
        rb.gravityScale = 0f;
    }

    public void Init(EnemyProjectileData projectileData, float direction, Transform player, int scaledDamage) {
        data = projectileData;
        playerTransform = player;
        damage = scaledDamage;

        Vector3 scale = transform.localScale;
        if (direction < 0f) transform.localScale = new Vector3(-Mathf.Abs(scale.x), scale.y, scale.z);

        // Mỗi viên đạn có bản sao riêng vì strategy có lưu trạng thái (thời gian, hướng).
        strategy = Instantiate(data.movementStrategy);
        strategy.Init(transform, playerTransform, rb);
        Destroy(gameObject, data.lifeTime);
    }

    void OnDestroy() {
        if (strategy != null) Destroy(strategy);
    }

    void FixedUpdate() {
        if (strategy != null) strategy.Execute(transform, playerTransform, rb);
    }

    void OnTriggerEnter2D(Collider2D collision) {
        if (data == null || !collision.CompareTag("Player")) return;

        if (collision.TryGetComponent(out HealthSystem playerHealth)) playerHealth.TakeDamage(damage, transform.position);
        if (data.impactVFX != null) Instantiate(data.impactVFX, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
