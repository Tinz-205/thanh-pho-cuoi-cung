using UnityEngine;

public interface IControllable {
    void EnableTimelineControl();
    void DisableTimelineControl();
    void SetMoveInput(float horizontalInput);
    void TriggerJump();
    void TriggerAttack(int attackIndex);
}