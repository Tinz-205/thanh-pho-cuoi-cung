using UnityEngine;

[CreateAssetMenu(fileName = "Straight", menuName = "Enemy/Attack/Projectile Strategies/Straight")]
public class Straight : ProjectileMovementStrategy {
    public float speed;
    public LayerMask groundLayer;
    public LayerMask lowerGroundLayer;
    private Vector2 direction;

    public override void Init(Transform projectileTransform, Transform playerTransform, Rigidbody2D projectileRb) {
        direction = (projectileTransform.localScale.x > 0) ? Vector2.right : Vector2.left;
        projectileRb.linearVelocity = direction * speed;
    }

    public override void Execute(Transform projectileTransform, Transform playerTransform, Rigidbody2D projectileRb) {
        // Bản cũ kiểm tra groundLayer hai lần nên đạn bay xuyên qua bục (lowerGround).
        int mask = groundLayer | lowerGroundLayer;
        if (Physics2D.Raycast(projectileTransform.position, projectileRb.linearVelocity.normalized, 0.2f, mask)) {
            Destroy(projectileTransform.gameObject);
        }
    }
}
