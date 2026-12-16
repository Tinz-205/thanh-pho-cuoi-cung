using UnityEngine;

public class FlyingWanderState : State {
    private const float WaitTime = 1.5f;

    private Vector2 targetPosition;
    private float waitTimer;

    public FlyingWanderState(EnemyBrain brain) : base(brain) { }

    public override void Enter() => PickWaypoint();

    public override void Execute() {
        if (brain.IsTimelineControlled) return;

        Vector2 toTarget = targetPosition - (Vector2)brain.transform.position;
        if (toTarget.sqrMagnitude < 0.04f) {
            SetVelocity(Vector2.zero);
            waitTimer += Time.deltaTime;
            if (waitTimer > WaitTime) PickWaypoint();
        } else {
            SetVelocity(toTarget.normalized * brain.data.moveSpeed);
            if (toTarget.x * brain.transform.localScale.x < 0f) brain.Flip();

            // Bị vướng tường quá lâu thì đổi điểm đến.
            waitTimer += Time.deltaTime;
            if (waitTimer > 4f) PickWaypoint();
        }

        if (brain.IsPlayerInDetectionRange()) brain.ChangeState(new FlyingCombatState(brain));
    }

    private void SetVelocity(Vector2 velocity) {
        if (!brain.IsKnockedBack) brain.Body.linearVelocity = velocity;
    }

    private void PickWaypoint() {
        waitTimer = 0f;
        targetPosition = brain.InitialPosition + Random.insideUnitCircle * brain.data.wanderRange;
    }
}
