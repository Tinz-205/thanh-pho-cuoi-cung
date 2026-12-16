using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy Projective Data", menuName = "Enemy/Data/Projectiles Data")]
public class EnemyProjectileData : ScriptableObject {
    [Header("Var")]
    public GameObject projectileThing;
    public int damage;
    public float lifeTime;

    [Header("VFX")]
    public GameObject impactVFX;

    [Header("Movement Path")]
    public ProjectileMovementStrategy movementStrategy;
}