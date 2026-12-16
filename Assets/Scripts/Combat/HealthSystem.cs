using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Thông tin một lần trúng đòn, dùng cho số sát thương, đẩy lùi, rung camera...</summary>
public readonly struct DamageInfo {
    public readonly int amount;
    public readonly bool isCritical;
    public readonly bool hasSource;
    public readonly Vector2 source;

    public DamageInfo(int amount, bool isCritical, Vector2? source) {
        this.amount = amount;
        this.isCritical = isCritical;
        hasSource = source.HasValue;
        this.source = source ?? Vector2.zero;
    }
}

public class HealthSystem : MonoBehaviour {
    private static readonly int DeathTrigger = Animator.StringToHash("death");

    public int maxHealth;
    public int currentHealth;

    [Header("Phòng thủ")]
    [Tooltip("Tỉ lệ sát thương được giảm (0.2 = giảm 20%).")]
    [Range(0f, 0.9f)] public float defense;
    [Tooltip("Thời gian bất tử sau khi trúng đòn (giây).")]
    public float invulnerableTime;

    public UnityEvent<int, int> OnHealthChanged;
    public UnityEvent OnTakeDamage;
    public UnityEvent OnDeath;

    public event Action<DamageInfo> Damaged;
    public event Action<int> Healed;

    private Animator animator;
    private CharacterSoundController soundController;
    private float invulnerableUntil;

    public bool IsDead { get; private set; }
    public float Ratio => maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
    public bool IsInvulnerable => Time.time < invulnerableUntil;

    void Awake() {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        soundController = GetComponent<CharacterSoundController>();
    }

    void Start() {
        OnHealthChanged.Invoke(currentHealth, maxHealth);
    }

    public void InitHealth(int health) {
        maxHealth = health;
        currentHealth = health;
        OnHealthChanged.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int damage) => TakeDamage(damage, null);

    public void TakeDamage(int damage, Vector2? source, bool isCritical = false) {
        if (IsDead || damage <= 0 || IsInvulnerable) return;

        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(damage * (1f - defense)));
        currentHealth = Mathf.Max(0, currentHealth - finalDamage);
        invulnerableUntil = Time.time + invulnerableTime;

        OnHealthChanged.Invoke(currentHealth, maxHealth);
        OnTakeDamage.Invoke();
        Damaged?.Invoke(new DamageInfo(finalDamage, isCritical, source));
        DamagePopup.ShowDamage(PopupPosition, finalDamage, isCritical, CompareTag("Player"));

        if (currentHealth <= 0) Die();
    }

    public void Restore(int amount) {
        if (IsDead || amount <= 0) return;
        int before = currentHealth;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        int gained = currentHealth - before;

        OnHealthChanged.Invoke(currentHealth, maxHealth);
        if (gained > 0) {
            Healed?.Invoke(gained);
            DamagePopup.ShowHeal(PopupPosition, gained);
        }
    }

    private Vector3 PopupPosition {
        get {
            var body = GetComponent<Collider2D>();
            if (body == null || !body.enabled) return transform.position;
            return new Vector3(body.bounds.center.x, body.bounds.max.y, 0f);
        }
    }

    private void Die() {
        IsDead = true;
        if (soundController) soundController.PlayDeathSound();
        OnDeath.Invoke();

        var brain = GetComponent<EnemyBrain>();
        if (brain != null) brain.enabled = false;

        var body = GetComponent<Rigidbody2D>();
        if (body != null) {
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
        }

        if (TryGetComponent(out Collider2D bodyCollider)) bodyCollider.enabled = false;
        if (animator) animator.SetTrigger(DeathTrigger);

        if (!CompareTag("Player")) StartCoroutine(DestroyFallback());
    }

    // Phòng khi clip Death không có Animation Event "EndDeathAnimation".
    private IEnumerator DestroyFallback() {
        yield return null;
        yield return null;
        float delay = 1f;
        if (animator != null) {
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
            if (info.IsName("Death") || info.IsTag("Death")) delay = info.length;
        }

        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

    /// <summary>Gọi từ Animation Event cuối clip Death.</summary>
    public void EndDeathAnimation() {
        if (!CompareTag("Player")) Destroy(gameObject);
    }
}
