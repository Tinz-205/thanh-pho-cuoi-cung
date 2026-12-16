using UnityEngine;

/// <summary>Cầu nối giữa Signal của Timeline và nhân vật có IControllable.</summary>
public class TimelineSignalReceiver : MonoBehaviour {
    public MonoBehaviour target;
    private IControllable controllable;

    void Awake() {
        controllable = target as IControllable;
        if (controllable == null) Debug.LogError($"{name}: target chưa gán hoặc không có IControllable.", this);
    }

    public void EnableControl() => controllable?.EnableTimelineControl();
    public void DisableControl() => controllable?.DisableTimelineControl();
    public void Move(float horizontalInput) => controllable?.SetMoveInput(horizontalInput);
    public void StopMove() => controllable?.SetMoveInput(0f);
    public void Jump() => controllable?.TriggerJump();
    public void Attack(int attackIndex) => controllable?.TriggerAttack(attackIndex);
}
