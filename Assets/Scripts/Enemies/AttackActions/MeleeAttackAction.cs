using UnityEngine;

[CreateAssetMenu(fileName = "New Melee Attack Action", menuName = "Enemy/Attack/Melee")]
public class MeleeAttackAction : AttackAction {
    public int damage;

    // Sát thương thật sự được gây khi Animation Event bật hitbox.
    public override void Act(EnemyBrain brain) => brain.SetCurrentAttackDamage(damage);
}
