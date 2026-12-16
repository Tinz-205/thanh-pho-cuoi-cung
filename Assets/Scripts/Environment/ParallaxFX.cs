using UnityEngine;

public class ParallaxFX : MonoBehaviour {
    public GameObject cam;

    [Tooltip("Giá trị càng nhỏ, vật thể di chuyển càng chậm và cảm giác càng ở xa. X ngang, Y dọc.")]
    public Vector2 parallaxEffectMultiplier;

    private float length;
    private Vector2 startPosition;

    void Start() {
        startPosition = transform.position;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void LateUpdate() {
        Vector2 cameraPosition = cam.transform.position;
        Vector2 shift = cameraPosition * parallaxEffectMultiplier;
        transform.position = new Vector3(startPosition.x + shift.x, startPosition.y + shift.y, transform.position.z);

        float relativeX = cameraPosition.x - shift.x;
        if (relativeX > startPosition.x + length) startPosition.x += length;
        else if (relativeX < startPosition.x - length) startPosition.x -= length;
    }
}
