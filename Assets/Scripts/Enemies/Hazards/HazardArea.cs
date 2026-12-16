using System.Collections;
using UnityEngine;

/// <summary>Sấm sét: hiện vùng cảnh báo, sau đó gây sát thương trong vùng.</summary>
public class HazardArea : MonoBehaviour, IHazard {
    [Header("Settings")]
    public float warningTime = 1.0f;
    public float activeTime = 0.2f;
    public int damage = 20;
    public LayerMask playerLayer;

    [Header("References")]
    public SpriteRenderer warningSprite;
    public GameObject damageObject;
    public BoxCollider2D damageCollider;

    void Awake() {
        damageObject.SetActive(false);
        damageCollider.enabled = false;
        warningSprite.enabled = true;
    }

    void Start() => StartCoroutine(ExecuteHazard());

    public void ScaleDamage(float multiplier) => damage = Mathf.RoundToInt(damage * multiplier);

    private IEnumerator ExecuteHazard() {
        // Nháy nhanh dần để người chơi canh được thời điểm né.
        Color color = warningSprite.color;
        for (float t = 0f; t < warningTime; t += Time.deltaTime) {
            float speed = Mathf.Lerp(6f, 24f, t / warningTime);
            warningSprite.color = new Color(color.r, color.g, color.b, color.a * (0.55f + 0.45f * Mathf.Sin(t * speed)));
            yield return null;
        }

        warningSprite.enabled = false;
        damageObject.SetActive(true);
        CameraController.Shake(0.3f, 0.2f);

        Vector2 worldSize = damageCollider.size * (Vector2)damageObject.transform.lossyScale;
        foreach (Collider2D hit in Physics2D.OverlapBoxAll(damageObject.transform.position, worldSize, 0f, playerLayer)) {
            if (hit.TryGetComponent(out HealthSystem health)) health.TakeDamage(damage, transform.position);
        }

        yield return new WaitForSeconds(activeTime);
        Destroy(gameObject);
    }
}
