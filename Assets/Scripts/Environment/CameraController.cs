using UnityEngine;

public class CameraController : MonoBehaviour {
    private static CameraController active;

    public Transform target;
    public float smoothTime;
    public Vector3 offset;
    public bool isFollowing = true;

    private Vector3 velocity;
    private Vector3 shakeOffset;
    private float shakeStrength;
    private float shakeDuration;
    private float shakeTimeLeft;

    void OnEnable() => active = this;

    void OnDisable() {
        if (active == this) active = null;
    }

    /// <summary>Rung màn hình khi trúng đòn hoặc có nổ.</summary>
    public static void Shake(float strength, float duration) {
        if (active == null) return;
        active.shakeStrength = strength;
        active.shakeDuration = active.shakeTimeLeft = duration;
    }

    void LateUpdate() {
        if (Time.deltaTime <= 0f) return;

        transform.position -= shakeOffset;
        shakeOffset = Vector3.zero;
        if (!isFollowing || target == null) return;

        transform.position = Vector3.SmoothDamp(transform.position, target.position + offset, ref velocity, smoothTime);

        if (shakeTimeLeft > 0f) {
            shakeTimeLeft -= Time.deltaTime;
            shakeOffset = Random.insideUnitCircle * (shakeStrength * Mathf.Clamp01(shakeTimeLeft / shakeDuration));
            transform.position += shakeOffset;
        }
    }

    // Được gọi từ Timeline / Animation Event.
    public void StartFollowing() => isFollowing = true;
    public void StopFollowing() => isFollowing = false;
}
