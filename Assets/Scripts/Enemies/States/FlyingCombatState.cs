using UnityEngine;

/// <summary>Quái bay: lượn quanh người chơi, khựng lại lấy đà rồi lao tới.</summary>
public class FlyingCombatState : State {
    private enum SubState { Hover, Charge, Dash }

    private const float ChargeDuration = 0.5f;
    private const float DashDuration = 0.8f;
    private const float DashSpeedMultiplier = 5f;

    private SubState subState;
    private float timer;
    private float hoverDuration;
    private Vector2 dashDirection;
    private CharacterSoundController soundController;

    public FlyingCombatState(EnemyBrain brain) : base(brain) { }

    public override void Enter() {
        soundController = brain.GetComponent<CharacterSoundController>();
        SwitchTo(SubState.Hover);

        if (brain.data.moveSet.Length > 0 && brain.data.moveSet[0] is MeleeAttackAction melee) {
            brain.SetCurrentAttackDamage(melee.damage);
            hoverDuration = melee.coolDown;
        } else {
            brain.SetCurrentAttackDamage(10);
            hoverDuration = 2f;
        }
    }

    public override void Execute() {
        if (brain.IsTimelineControlled) return;
        timer += Time.deltaTime;

        switch (subState) {
            case SubState.Hover: Hover(); break;
            case SubState.Charge: Charge(); break;
            case SubState.Dash: Dash(); break;
        }
    }

    private void Hover() {
        brain.FacePlayer();

        Vector2 toPlayer = brain.player.position - brain.transform.position;
        float preferred = brain.data.attackRange;
        Vector2 direction;
        if (toPlayer.magnitude > preferred + 1f) direction = toPlayer.normalized;
        else if (toPlayer.magnitude < preferred - 1f) direction = -toPlayer.normalized;
        else direction = Vector2.Perpendicular(toPlayer).normalized;

        SetVelocity(direction * (brain.data.moveSpeed * brain.data.chaseSpeedMultiplier));

        if (!brain.IsPlayerInDetectionRange()) brain.ChangeState(new FlyingWanderState(brain));
        else if (timer >= hoverDuration) SwitchTo(SubState.Charge);
    }

    private void Charge() {
        brain.FacePlayer();
        SetVelocity(Vector2.zero);
        dashDirection = (brain.player.position - brain.transform.position).normalized;
        if (timer < ChargeDuration) return;

        SwitchTo(SubState.Dash);
        if (soundController) soundController.PlayAttackSound();
    }

    private void Dash() {
        SetVelocity(dashDirection * (brain.data.moveSpeed * DashSpeedMultiplier));
        if (timer >= DashDuration) SwitchTo(SubState.Hover);
    }

    private void SwitchTo(SubState next) {
        subState = next;
        timer = 0f;
    }

    private void SetVelocity(Vector2 velocity) {
        if (!brain.IsKnockedBack) brain.Body.linearVelocity = velocity;
    }

    public override void Exit() => brain.Body.linearVelocity = Vector2.zero;
}
