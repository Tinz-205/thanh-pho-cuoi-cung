using System.Collections;
using UnityEngine;

/// <summary>Cầu lửa: rung tại chỗ một lúc rồi rơi xuống.</summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class HazardFalling : MonoBehaviour, IHazard {
    [Header("Settings")]
    public int damage = 15;
    public LayerMask groundLayer;
    public LayerMask lowerGroundLayer;
    public LayerMask playerLayer;

    [Header("Visual")]
    public float delay;
    public float gravity;
    public float wobbleIntensity;
    public GameObject impactVFX;

    private Rigidbody2D rb;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    void Start() => StartCoroutine(FallRoutine());

    public void ScaleDamage(float multiplier) => damage = Mathf.RoundToInt(damage * multiplier);

    private IEnumerator FallRoutine() {
        Vector3 origin = transform.position;
        for (float t = 0f; t < delay; t += Time.deltaTime) {
            transform.position = origin + (Vector3)(Random.insideUnitCircle * wobbleIntensity);
            yield return null;
        }

        transform.position = origin;
        rb.gravityScale = gravity;
    }

    void OnTriggerEnter2D(Collider2D collision) {
        int mask = groundLayer | lowerGroundLayer | playerLayer;
        if (((1 << collision.gameObject.layer) & mask) == 0) return;

        if (collision.CompareTag("Player") && collision.TryGetComponent(out HealthSystem health)) {
            health.TakeDamage(damage, transform.position);
        }

        if (impactVFX != null) Instantiate(impactVFX, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
