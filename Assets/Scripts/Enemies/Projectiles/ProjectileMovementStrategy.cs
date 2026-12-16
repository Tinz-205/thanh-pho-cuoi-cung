using UnityEngine;

public abstract class ProjectileMovementStrategy : ScriptableObject {
    public virtual void Init(Transform projectileTransform, Transform playerTransform, Rigidbody2D projectileRb) { }
    public abstract void Execute(Transform projectileTransform, Transform playerTransform, Rigidbody2D projectileRb);
}