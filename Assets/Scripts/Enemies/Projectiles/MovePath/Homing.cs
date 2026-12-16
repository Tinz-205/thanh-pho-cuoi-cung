using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "Homing", menuName = "Enemy/Attack/Projectile Strategies/Homing")]
public class Homing : ProjectileMovementStrategy {
    public float speed;
    public float delay;
    [FormerlySerializedAs("rorationSpeed")] public float rotationSpeed;

    private float time;

    public override void Init(Transform projectileTransform, Transform playerTransform, Rigidbody2D projectileRb) {
        time = 0f;
    }

    public override void Execute(Transform projectileTransform, Transform playerTransform, Rigidbody2D projectileRb) {
        time += Time.deltaTime;
        if (time < delay) {
            float initDirection = Mathf.Sign(projectileTransform.localScale.x);
            projectileRb.linearVelocity = new Vector2(initDirection * speed, 0f);
        }
        else {
            if (playerTransform == null) return;
            Vector2 playerDirection = (playerTransform.position - projectileTransform.position).normalized;
            float angle = Mathf.Atan2(playerDirection.y, playerDirection.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);

            projectileTransform.rotation = Quaternion.RotateTowards(projectileTransform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            projectileRb.linearVelocity = projectileTransform.right * speed;
        }
    }
}
