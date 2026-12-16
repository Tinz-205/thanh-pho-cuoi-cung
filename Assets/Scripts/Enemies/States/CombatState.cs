using UnityEngine;

public class CombatState : State {
    // Nếu clip Attack bị ngắt và không gửi Animation Event thì tự thoát sau khoảng này.
    private const float AttackTimeout = 2.5f;

    private float attackTimer;
    private float attackStartTime;
    private bool isAttacking;

    public CombatState(EnemyBrain brain) : base(brain) { }

    public override void Execute() {
        if (brain.IsTimelineControlled) return;

        if (isAttacking) {
            brain.Move(0f);
            if (Time.time - attackStartTime > AttackTimeout) brain.TriggerFinishAnimation();
            return;
        }

        brain.FacePlayer();
        attackTimer += Time.deltaTime;

        if (brain.IsPlayerInAttackRange()) {
            brain.Move(0f);
            if (attackTimer >= brain.GetCurrentAttackCooldown()) {
                isAttacking = true;
                attackStartTime = Time.time;
                attackTimer = 0f;
                brain.PerformAttack();
            }
        } else if (brain.IsWallAhead() || brain.IsLedgeAhead()) {
            brain.Move(0f);
        } else {
            float direction = Mathf.Sign(brain.player.position.x - brain.transform.position.x);
            brain.Move(direction * brain.data.moveSpeed * brain.data.chaseSpeedMultiplier);
        }

        if (!isAttacking && !brain.IsPlayerInDetectionRange()) brain.ChangeState(new WanderState(brain));
    }

    public override void OnAttackFinished() => isAttacking = false;
}
