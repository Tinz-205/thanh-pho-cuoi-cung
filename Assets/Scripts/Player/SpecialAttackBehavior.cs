using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class SpecialAttackBehavior : MonoBehaviour {
    [Header("Settings")]
    public int damage = 100;
    public float delayBeforeFall = 1.0f;
    public float fallGravity = 5.0f;
    public float explosionRadius = 3.5f;
    public LayerMask targetLayer;
    public LayerMask groundLayer;
    public LayerMask lowerGroundLayer;

    [Header("Visuals")]
    public GameObject explosionVFX;
    public float fadeDuration = 0.5f;
    public Sprite explosionSprite;
    public Color flashColor = new Color(1f, 0.5f, 0f, 0.8f);
    public float fxRadius = 3f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool hasExploded = false;
    private Collider2D col;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void Start() {
        transform.rotation = Quaternion.Euler(0, 0, 180f);
        rb.gravityScale = 0;
        rb.linearVelocity = Vector2.zero;
        
        rb.freezeRotation = true; 

        StartCoroutine(HoverAndFallRoutine());
    }

    IEnumerator HoverAndFallRoutine() {
        float elapsed = 0f;
        Vector3 originalPos = transform.position;
        
        while (elapsed < delayBeforeFall) {
            float xOffset = Random.Range(-0.05f, 0.05f);
            float yOffset = Random.Range(-0.05f, 0.05f);
            transform.position = originalPos + new Vector3(xOffset, yOffset, 0);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        transform.position = originalPos;

        rb.gravityScale = fallGravity;
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if (hasExploded) return;

        int mask = groundLayer | targetLayer | lowerGroundLayer;
        if (((1 << collision.gameObject.layer) & mask) != 0) Explode();
    }

    void Explode() {
        hasExploded = true;
        CameraController.Shake(0.5f, 0.3f);

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;
        col.enabled = false;

        if (explosionSprite != null) {
            StartCoroutine(SolidCircleFlashRoutine());
        }

        if (explosionVFX != null) {
            Instantiate(explosionVFX, transform.position, Quaternion.identity);
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, explosionRadius, targetLayer);
        foreach (Collider2D enemy in hitEnemies) {
            HealthSystem enemyHealth = enemy.GetComponent<HealthSystem>();
            if (enemyHealth != null) {
                enemyHealth.TakeDamage(damage, transform.position);
            }
        }

        StartCoroutine(FadeOutAndDestroy());
    }

    IEnumerator FadeOutAndDestroy() {
        float timer = 0;
        Color startColor = sr.color;

        while (timer < fadeDuration) {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(startColor.a, 0, timer / fadeDuration);
            sr.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        Destroy(gameObject);
    }

    IEnumerator SolidCircleFlashRoutine() {
        GameObject flashObj = new GameObject("ExplosionFlash");
        flashObj.transform.position = transform.position;
        
        SpriteRenderer flashSr = flashObj.AddComponent<SpriteRenderer>();
        flashSr.sprite = explosionSprite;
        flashSr.color = flashColor;
        
        flashObj.transform.localScale = new Vector3(fxRadius, fxRadius, 1f);

        float timer = 0f;
        while (timer < fadeDuration) {
            timer += Time.deltaTime;
            float progress = timer / fadeDuration;
            
            Color c = flashSr.color;
            c.a = Mathf.Lerp(flashColor.a, 0f, progress);
            flashSr.color = c;
            
            yield return null;
        }
        
        Destroy(flashObj);
    }

    void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}