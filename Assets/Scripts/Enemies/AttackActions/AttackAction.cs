using UnityEngine;

public abstract class AttackAction : ScriptableObject {
    public float coolDown;
    public abstract void Act(EnemyBrain brain);
}
