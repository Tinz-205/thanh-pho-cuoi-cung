using UnityEngine;

[CreateAssetMenu(fileName = "Arc", menuName = "Enemy/Attack/Projectile Strategies/Arc")]
public class Arc : ProjectileMovementStrategy {
    public float initForce;
    public float upwardAngle;
    public LayerMask groundLayer;
    public LayerMask lowerGroundLayer;
    public override void Init(Transform projectileTransform, Transform playerTransform, Rigidbody2D projectileRb) {
        projectileRb.gravityScale = 1f;
        float directionX = Mathf.Sign(projectileTransform.localScale.x);
        float angleinRad = upwardAngle * Mathf.Deg2Rad;
        Vector2 force = new Vector2(Mathf.Cos(angleinRad) * directionX, Mathf.Sin(angleinRad)).normalized * initForce;
        projectileRb.AddForce(force, ForceMode2D.Impulse);
    }

    public override void Execute(Transform projectileTransform, Transform playerTransform, Rigidbody2D projectileRb) {
        // Bản cũ kiểm tra groundLayer hai lần nên đạn bay xuyên qua bục (lowerGround).
        int mask = groundLayer | lowerGroundLayer;
        if (Physics2D.Raycast(projectileTransform.position, projectileRb.linearVelocity.normalized, 0.2f, mask)) {
            Destroy(projectileTransform.gameObject);
        }
    }
}