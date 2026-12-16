using UnityEngine;

/// <summary>Đi tuần quanh vị trí ban đầu, quay đầu khi gặp tường, mép vực hoặc ra khỏi phạm vi.</summary>
public class WanderState : State {
    private const float TurnCooldown = 0.3f;

    private float direction = 1f;
    private float nextTurnTime;

    public WanderState(EnemyBrain brain) : base(brain) { }

    public override void Enter() {
        direction = Mathf.Sign(brain.transform.localScale.x);
    }

    public override void Execute() {
        if (brain.IsTimelineControlled) return;

        if (Time.time >= nextTurnTime && (brain.IsWallAhead() || brain.IsLedgeAhead() || IsLeavingArea())) {
            direction = -direction;
            nextTurnTime = Time.time + TurnCooldown;
        }

        brain.Move(direction * brain.data.moveSpeed);
        if (brain.IsPlayerInDetectionRange()) brain.ChangeState(new CombatState(brain));
    }

    // Chỉ quay đầu khi đang đi RA XA; nếu không quái sẽ lật hướng liên tục ở ngoài biên.
    private bool IsLeavingArea() {
        float offset = brain.transform.position.x - brain.InitialPosition.x;
        return brain.data.wanderRange > 0f && Mathf.Abs(offset) > brain.data.wanderRange && offset * direction > 0f;
    }
}
