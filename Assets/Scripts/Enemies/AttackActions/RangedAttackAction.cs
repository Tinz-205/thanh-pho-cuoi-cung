using UnityEngine;

[CreateAssetMenu(fileName = "New Ranged Attack Action", menuName = "Enemy/Attack/Ranged")]
public class RangedAttackAction : AttackAction {
    public EnemyProjectileData projectileData;

    public override void Act(EnemyBrain brain) {
        brain.FacePlayer();
        float direction = Mathf.Sign(brain.transform.localScale.x);
        GameObject projectile = Instantiate(projectileData.projectileThing, brain.wallCheck.position, Quaternion.identity);
        projectile.GetComponent<EnemyProjectile>().Init(projectileData, direction, brain.player, brain.ScaleDamage(projectileData.damage));
    }
}
