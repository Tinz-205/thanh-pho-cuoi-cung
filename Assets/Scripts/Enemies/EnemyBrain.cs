using UnityEngine;

public class EnemyBrain : MonoBehaviour, IControllable {
    private const float KnockbackForce = 5f;
    private const float KnockbackDuration = 0.14f;
    private const float EliteScale = 1.15f;

    private static readonly int SpeedX = Animator.StringToHash("speedX");
    private static readonly int IsAttackingBool = Animator.StringToHash("isAttacking");

    public EnemyData data;
    public Transform player;
    public bool isStartControlOverride;

    [Header("Detection")]
    public Transform wallCheck;
    public Transform ledgeCheck;
    public LayerMask groundLayer;
    public LayerMask lowerGroundLayer;
    public LayerMask enemyLayer;

    [Header("Combat")]
    public Transform hitboxController;
    public Animator animator;

    private State currentState;
    private Rigidbody2D rb;
    private HealthSystem health;
    private CharacterSoundController soundController;
    private int attackIndex;
    private int currentAttackDamage;
    private float knockbackUntil;

    /// <summary>Boss đang giao chiến, dùng cho thanh máu boss trên HUD.</summary>
    public static EnemyBrain ActiveBoss { get; private set; }

    public HealthSystem Health => health;
    public Rigidbody2D Body => rb;
    public bool IsTimelineControlled { get; private set; }
    public bool IsElite { get; private set; }
    public bool IsKnockedBack => Time.time < knockbackUntil;
    public Vector2 InitialPosition { get; private set; }

    /// <summary>Hệ số tăng thêm khi boss sang giai đoạn 2.</summary>
    public float SpeedBoost { get; set; } = 1f;
    public float AttackBoost { get; set; } = 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => ActiveBoss = null;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<HealthSystem>();
        soundController = GetComponent<CharacterSoundController>();
        IsTimelineControlled = isStartControlOverride;
    }

    void Start() {
        if (data == null) {
            Debug.LogError($"{name}: chưa gán EnemyData.", this);
            enabled = false;
            return;
        }

        FindPlayer();
        InitialPosition = transform.position;

        int maxHealth = data.maxHealth;
        if (!data.isBoss && Random.value < data.eliteChance) {
            IsElite = true;
            maxHealth = Mathf.RoundToInt(maxHealth * data.eliteHealthMultiplier);
            transform.localScale *= EliteScale;
            if (TryGetComponent(out HitReaction reaction)) reaction.SetBaseColor(data.eliteColor);
        }

        health.defense = data.defense;
        health.InitHealth(maxHealth);
        health.Damaged += OnDamaged;
        health.OnDeath.AddListener(OnDied);

        if (data.isBoss) {
            ActiveBoss = this;
            ChangeState(new BossCombatState(this));
        } else if (data.isFlying) {
            rb.gravityScale = 0f;
            ChangeState(new FlyingWanderState(this));
        } else {
            ChangeState(new WanderState(this));
        }
    }

    void OnDestroy() {
        if (ActiveBoss == this) ActiveBoss = null;
        if (health) health.Damaged -= OnDamaged;
    }

    void Update() {
        if (player == null || !player.gameObject.activeInHierarchy) {
            FindPlayer();
            if (player == null) return;
        }

        currentState?.Execute();
        animator.SetFloat(SpeedX, Mathf.Abs(rb.linearVelocityX));
    }

    private void FindPlayer() {
        GameObject found = GameObject.FindGameObjectWithTag("Player");
        player = found ? found.transform : null;
    }

    #region Nhận sát thương, chết và rơi đồ
    private void OnDamaged(DamageInfo info) {
        if (!info.hasSource || IsTimelineControlled || health.IsDead) return;

        float force = KnockbackForce * (1f - data.knockbackResistance);
        if (force < 0.5f) return;

        float direction = Mathf.Sign(transform.position.x - info.source.x);
        knockbackUntil = Time.time + KnockbackDuration;
        rb.linearVelocityX = direction * force;
    }

    private void OnDied() {
        GameSession.RegisterKill();
        foreach (PolygonCollider2D hitbox in hitboxController.GetComponentsInChildren<PolygonCollider2D>()) hitbox.enabled = false;

        LootTable table = IsElite && data.eliteLoot != null ? data.eliteLoot : data.loot;
        if (table != null) table.Drop(transform.position, player ? player.gameObject : null);

        if (!data.isBoss) return;
        ActiveBoss = null;
        CameraController.Shake(0.8f, 0.6f);
        if (GameManager.Instance) GameManager.Instance.TriggerVictory();
    }
    #endregion

    #region Tấn công
    public float CurrentAttackMultiplier =>
        data.attackMultiplier * AttackBoost * (IsElite ? data.eliteAttackMultiplier : 1f);

    public int ScaleDamage(int baseDamage) => Mathf.RoundToInt(baseDamage * CurrentAttackMultiplier);

    public void PerformAttack() {
        if (data.moveSet.Length == 0) return;

        animator.SetBool(IsAttackingBool, true);
        AttackAction currentAttack = data.moveSet[attackIndex];
        if (soundController) soundController.PlayAttackSound();
        currentAttack.Act(this);
        attackIndex = (attackIndex + 1) % data.moveSet.Length;
    }

    public void PerformSpecificAttack(int index) {
        if (data.moveSet == null || index < 0 || index >= data.moveSet.Length) {
            Debug.LogWarning($"{name}: index chiêu thức {index} không hợp lệ.", this);
            return;
        }

        AttackAction attack = data.moveSet[index];
        if (attack is MeleeAttackAction) animator.SetBool(IsAttackingBool, true);
        if (soundController) soundController.PlayAttackSound();
        attack.Act(this);
    }

    public void SetCurrentAttackDamage(int damage) => currentAttackDamage = damage;
    public int GetCurrentAttackDamage() => ScaleDamage(currentAttackDamage);

    public float GetCurrentAttackCooldown() {
        return data.moveSet.Length == 0 ? float.MaxValue : data.moveSet[attackIndex].coolDown;
    }

    // Ba hàm dưới được gọi từ Animation Event.
    public void ActivateHitbox(string hitboxName) => SetHitbox(hitboxName, true);
    public void DeactivateHitbox(string hitboxName) => SetHitbox(hitboxName, false);

    public void TriggerFinishAnimation() {
        animator.SetBool(IsAttackingBool, false);
        currentState?.OnAttackFinished();
    }

    private void SetHitbox(string hitboxName, bool isActive) {
        Transform hitbox = hitboxController.Find(hitboxName);
        if (hitbox) hitbox.GetComponent<PolygonCollider2D>().enabled = isActive;
    }
    #endregion

    #region Di chuyển và cảm biến
    public void ChangeState(State newState) {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }

    public void Move(float speed) {
        if (IsKnockedBack) return;
        rb.linearVelocityX = speed;
        if (transform.localScale.x * speed < 0f) Flip();
    }

    public void Flip() {
        Vector3 scale = transform.localScale;
        scale.x = -scale.x;
        transform.localScale = scale;
    }

    public void FacePlayer() {
        if (IsTimelineControlled) return;
        float side = player.position.x - transform.position.x;
        if (side * transform.localScale.x < 0f) Flip();
    }

    public bool IsWallAhead() {
        Vector2 direction = Vector2.right * Mathf.Sign(transform.localScale.x);
        return Physics2D.Raycast(wallCheck.position, direction, 0.5f, groundLayer | enemyLayer);
    }

    public bool IsLedgeAhead() {
        return !Physics2D.Raycast(ledgeCheck.position, Vector2.down, 1f, groundLayer | lowerGroundLayer);
    }

    public bool IsPlayerInDetectionRange() => IsPlayerWithin(data.detectionRange);
    public bool IsPlayerInAttackRange() => IsPlayerWithin(data.attackRange);

    private bool IsPlayerWithin(float rangeX) {
        Vector2 distance = player.position - transform.position;
        return Mathf.Abs(distance.x) < rangeX && Mathf.Abs(distance.y) < data.detectionYThreshold;
    }
    #endregion

    #region IControllable (Timeline điều khiển trong cắt cảnh)
    public void EnableTimelineControl() {
        IsTimelineControlled = true;
        rb.linearVelocity = Vector2.zero;
    }

    public void DisableTimelineControl() => IsTimelineControlled = false;

    public void SetMoveInput(float horizontalInput) {
        if (IsTimelineControlled) Move(horizontalInput * data.moveSpeed);
    }

    public void TriggerJump() {
        if (IsTimelineControlled) rb.linearVelocityY = 5f;
    }

    public void TriggerAttack(int index) => PerformAttack();
    #endregion
}
