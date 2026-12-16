using UnityEngine;

/// <summary>Boss: đánh cận chiến (chiêu 0) xen kẽ phép. Dưới ngưỡng máu sẽ sang giai đoạn 2.</summary>
public class BossCombatState : State {
    private const float AttackTimeout = 2.5f;
    private const float MeleeHeight = 2f;

    private float spellTimer;
    private float spellCooldown = 3f;
    private float meleeTimer;
    private float attackStartTime;
    private bool isPhase2;
    private bool isAttacking;

    public BossCombatState(EnemyBrain brain) : base(brain) { }

    public override void Execute() {
        if (brain.IsTimelineControlled) return;
        if (!isAttacking) brain.FacePlayer();

        CheckPhaseChange();
        spellTimer += Time.deltaTime;
        meleeTimer += Time.deltaTime;

        if (isAttacking) {
            brain.Move(0f);
            if (Time.time - attackStartTime > AttackTimeout) brain.TriggerFinishAnimation();
        } else {
            Chase();
            TryMelee();
        }

        TrySpell();
    }

    private void Chase() {
        float offset = brain.player.position.x - brain.transform.position.x;
        if (Mathf.Abs(offset) < brain.data.attackRange) brain.Move(0f);
        else brain.Move(Mathf.Sign(offset) * brain.data.moveSpeed * brain.SpeedBoost);
    }

    private void TryMelee() {
        AttackAction[] moves = brain.data.moveSet;
        if (moves.Length == 0 || meleeTimer < moves[0].coolDown / brain.SpeedBoost) return;

        Vector2 distance = brain.player.position - brain.transform.position;
        if (Mathf.Abs(distance.x) >= brain.data.attackRange || Mathf.Abs(distance.y) >= MeleeHeight) return;

        isAttacking = true;
        attackStartTime = Time.time;
        meleeTimer = 0f;
        brain.PerformSpecificAttack(0);
    }

    private void TrySpell() {
        AttackAction[] moves = brain.data.moveSet;
        if (moves.Length < 2 || spellTimer < spellCooldown) return;

        // Giai đoạn 1 chỉ dùng phép đầu tiên, giai đoạn 2 dùng toàn bộ.
        int index = isPhase2 ? Random.Range(1, moves.Length) : 1;
        brain.PerformSpecificAttack(index);

        spellTimer = 0f;
        spellCooldown = moves[index].coolDown * (isPhase2 ? 0.5f : 1f) + Random.Range(-0.5f, 0.5f);
    }

    private void CheckPhaseChange() {
        if (isPhase2 || brain.Health.Ratio > brain.data.phase2HealthRatio) return;

        isPhase2 = true;
        brain.SpeedBoost = brain.data.phase2SpeedMultiplier;
        brain.AttackBoost = brain.data.phase2AttackMultiplier;
        CameraController.Shake(0.6f, 0.5f);
        GameUI.Notify($"{brain.data.displayName} nổi cơn thịnh nộ!");
    }

    public override void OnAttackFinished() => isAttacking = false;
}
