using UnityEngine;

public class KeepScale : MonoBehaviour {
    public Transform parentTransform;
    void LateUpdate() {
        if (parentTransform.localScale.x * transform.localScale.x < 0) {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }
}