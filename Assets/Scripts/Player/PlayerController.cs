using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour, IControllable {
    private enum ChargeKind { None, Ranged, Special }

    private static readonly int SpeedX = Animator.StringToHash("speedX");
    private static readonly int SpeedY = Animator.StringToHash("speedY");
    private static readonly int IsGround = Animator.StringToHash("isGround");
    private static readonly int TurnAround = Animator.StringToHash("turnAround");
    private static readonly int Attack1 = Animator.StringToHash("attack1");
    private static readonly int Attack2 = Animator.StringToHash("attack2");
    private static readonly int Attack1State = Animator.StringToHash("Attack1");
    private static readonly int Attack2State = Animator.StringToHash("Attack2");

    [Header("Movement Settings")]
    public float moveSpeed;
    public float jumpForce;
    [Tooltip("Số lần nhảy thêm khi đang ở trên không.")]
    public int extraJumpValue;
    [Tooltip("Vẫn nhảy được trong khoảng ngắn sau khi bước hụt khỏi mép.")]
    public float coyoteTime = 0.1f;
    [Tooltip("Bấm nhảy sớm trước khi chạm đất vẫn được ghi nhận.")]
    public float jumpBufferTime = 0.12f;
    [Tooltip("Thả phím nhảy sớm thì nhảy thấp hơn (1 = tắt).")]
    [Range(0.1f, 1f)] public float jumpCutMultiplier = 0.55f;

    [Header("Ground Check Settings")]
    public Transform groundCheckPoint;
    public Vector2 groundCheckSize;

    [Header("Layers")]
    public LayerMask groundLayer;
    public LayerMask lowerGroundLayer;
    public LayerMask playerLayer;

    [Header("Attack Settings")]
    public float comboResetTime;
    public Transform hitboxController;

    [Header("Ranged Attack Settings")]
    public GameObject projectiveThing;
    public Transform rangedAttackStartPoint;
    public int rangedAttackCost;
    public float minimalChargeTime;

    [Header("Special Attack")]
    public GameObject specialAttackPrefab;
    public int specialAttackCost = 50;
    public Transform specialAttackSpawnPoint;

    [Header("VFX Settings")]
    public ParticleSystem chargeVFX;

    [Header("Trúng đòn")]
    public float knockbackForce = 6f;
    public float knockbackDuration = 0.12f;

    private Rigidbody2D rb;
    private Animator animator;
    private EnergySystem energySystem;
    private HealthSystem healthSystem;
    private CharacterSoundController soundController;

    private float moveInput;
    private bool isGround;
    private bool isTimelineControlled;
    private int extraJump;
    private float lastGroundedTime = float.NegativeInfinity;
    private float lastJumpPressedTime = float.NegativeInfinity;
    private bool isJumping;

    private int comboCounter;
    private float lastAttackTime;
    private ChargeKind charge;
    private float chargeStartTime;
    private float knockbackUntil;
    private float knockbackVelocity;

    /// <summary>Tiến độ gồng chiêu 0..1 (0 khi không gồng) để HUD hiển thị.</summary>
    public float ChargeProgress =>
        charge == ChargeKind.None ? 0f : Mathf.Clamp01((Time.time - chargeStartTime) / Mathf.Max(0.01f, minimalChargeTime));
    public bool IsChargingRanged => charge == ChargeKind.Ranged;
    public bool IsChargingSpecial => charge == ChargeKind.Special;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        energySystem = GetComponent<EnergySystem>();
        healthSystem = GetComponent<HealthSystem>();
        soundController = GetComponent<CharacterSoundController>();
        extraJump = extraJumpValue;
    }

    void OnEnable() {
        if (healthSystem) healthSystem.Damaged += OnDamaged;
    }

    void OnDisable() {
        if (healthSystem) healthSystem.Damaged -= OnDamaged;
        CancelCharge();
    }

    void Update() {
        animator.SetFloat(SpeedY, rb.linearVelocityY);

        // Đang tạm dừng (timeScale = 0) thì không nhận phím.
        if (!isTimelineControlled && Time.timeScale > 0f) HandlePlayerInput();
    }

    private void HandlePlayerInput() {
        moveInput = GameInput.Move.ReadValue<float>();

        HandleJump();
        if (GameInput.Drop.WasPressedThisFrame() && isGround) StartCoroutine(DisablePlatformCollision());

        if (Time.time - lastAttackTime > comboResetTime) comboCounter = 0;
        if (GameInput.Attack.WasPressedThisFrame()) Attack();

        HandleCharge();
    }

    private void HandleJump() {
        if (GameInput.Jump.WasPressedThisFrame()) lastJumpPressedTime = Time.time;

        if (Time.time - lastJumpPressedTime <= jumpBufferTime) {
            bool canGroundJump = !isJumping && Time.time - lastGroundedTime <= coyoteTime;
            if (canGroundJump) {
                Jump();
            } else if (extraJump > 0) {
                extraJump--;
                Jump();
            }
        }

        if (isJumping && GameInput.Jump.WasReleasedThisFrame() && rb.linearVelocityY > 0f) {
            rb.linearVelocityY *= jumpCutMultiplier;
        }
    }

    private void Jump() {
        lastJumpPressedTime = float.NegativeInfinity;
        isJumping = true;
        rb.linearVelocityY = jumpForce;
        if (soundController) soundController.PlayJumpSound();
    }

    private void HandleCharge() {
        if (charge == ChargeKind.None) {
            if (GameInput.Ranged.WasPressedThisFrame()) BeginCharge(ChargeKind.Ranged, rangedAttackCost);
            else if (GameInput.Special.WasPressedThisFrame()) BeginCharge(ChargeKind.Special, specialAttackCost);
            return;
        }

        bool released = charge == ChargeKind.Ranged
            ? GameInput.Ranged.WasReleasedThisFrame()
            : GameInput.Special.WasReleasedThisFrame();
        if (!released) return;

        ChargeKind kind = charge;
        bool isReady = ChargeProgress >= 1f;
        CancelCharge();
        if (!isReady) return;

        if (kind == ChargeKind.Ranged) Shoot();
        else TriggerSpecialAttack();
    }

    private void BeginCharge(ChargeKind kind, int cost) {
        if (!energySystem.HasEnough(cost)) {
            GameUI.Notify("Không đủ mana!");
            return;
        }

        charge = kind;
        chargeStartTime = Time.time;
        if (chargeVFX) chargeVFX.Play();
    }

    private void CancelCharge() {
        charge = ChargeKind.None;
        if (chargeVFX) chargeVFX.Stop();
    }

    void FixedUpdate() {
        CheckGround();

        bool isKnockedBack = Time.time < knockbackUntil;
        rb.linearVelocityX = isKnockedBack ? knockbackVelocity : moveInput * moveSpeed;
        animator.SetFloat(SpeedX, Mathf.Abs(moveInput * moveSpeed));

        if (moveInput != 0f && Mathf.Sign(moveInput) * transform.localScale.x < 0f) {
            if (isGround) animator.SetBool(TurnAround, true);
            else if (!IsSlashing) RealFlip(); // không xoay người giữa nhát chém trên không
        }
    }

    /// <summary>Gọi từ Animation Event cuối clip TurnAround.</summary>
    void RealFlip() {
        Vector3 scale = transform.localScale;
        scale.x = moveInput != 0f ? Mathf.Sign(moveInput) * Mathf.Abs(scale.x) : -scale.x;
        transform.localScale = scale;
        animator.SetBool(TurnAround, false);
    }

    private IEnumerator DisablePlatformCollision() {
        int player = LayerIndex(playerLayer);
        int platform = LayerIndex(lowerGroundLayer);
        Physics2D.IgnoreLayerCollision(player, platform, true);
        yield return new WaitForSeconds(0.25f);
        Physics2D.IgnoreLayerCollision(player, platform, false);
    }

    private static int LayerIndex(LayerMask mask) => Mathf.RoundToInt(Mathf.Log(mask.value, 2));

    // Chém được cả trên mặt đất lẫn khi đang nhảy hoặc rơi.
    private void Attack(int attackIndex = -1) {
        lastAttackTime = Time.time;
        comboCounter = attackIndex != -1 ? attackIndex : comboCounter + 1;

        if (comboCounter == 1) animator.SetTrigger(Attack1);
        else if (comboCounter == 2) animator.SetTrigger(Attack2);

        if (comboCounter >= 2) comboCounter = 0;
    }

    // Hai hàm dưới được gọi từ Animation Event của các clip Attack.
    public void ActivateHitbox(string hitboxName) {
        Transform hitbox = hitboxController.Find(hitboxName);
        if (hitbox) hitbox.GetComponent<PolygonCollider2D>().enabled = true;
    }

    public void DeactivateHitbox() {
        foreach (Transform child in hitboxController) child.GetComponent<PolygonCollider2D>().enabled = false;
    }

    private void Shoot() {
        if (!energySystem.SpendEnergy(rangedAttackCost)) return;
        bool isFacingRight = transform.localScale.x > 0f;
        Quaternion rotation = Quaternion.Euler(0f, 0f, isFacingRight ? -90f : 90f);
        GameObject wave = Instantiate(projectiveThing, rangedAttackStartPoint.position, rotation);
        wave.GetComponent<RangedAttack>().InitDirection(isFacingRight);
    }

    private void TriggerSpecialAttack() {
        if (!energySystem.SpendEnergy(specialAttackCost)) return;
        if (soundController) soundController.PlaySpecialSound();
        Instantiate(specialAttackPrefab, specialAttackSpawnPoint.position, Quaternion.identity);
    }

    private bool IsSlashing {
        get {
            int state = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
            return state == Attack1State || state == Attack2State;
        }
    }

    private void CheckGround() {
        int mask = groundLayer | lowerGroundLayer;
        isGround = Physics2D.BoxCast(groundCheckPoint.position, groundCheckSize, 0f, Vector2.down, 0.1f, mask);
        animator.SetBool(IsGround, isGround);

        if (isGround && rb.linearVelocityY <= 0.1f) {
            isJumping = false;
            extraJump = extraJumpValue;
            lastGroundedTime = Time.time;
        }
    }

    private void OnDamaged(DamageInfo info) {
        CameraController.Shake(0.22f, 0.15f);
        if (!info.hasSource || isTimelineControlled) return;

        float direction = Mathf.Sign(transform.position.x - info.source.x);
        knockbackVelocity = direction * knockbackForce;
        knockbackUntil = Time.time + knockbackDuration;
    }

    #region IControllable (Timeline điều khiển nhân vật trong cắt cảnh)
    public void EnableTimelineControl() {
        isTimelineControlled = true;
        moveInput = 0f;
        rb.linearVelocity = Vector2.zero;
        CancelCharge();
    }

    public void DisableTimelineControl() {
        isTimelineControlled = false;
    }

    public void SetMoveInput(float horizontalInput) {
        if (isTimelineControlled) moveInput = Mathf.Clamp(horizontalInput, -1f, 1f);
    }

    public void TriggerJump() {
        if (isTimelineControlled) rb.linearVelocityY = jumpForce;
    }

    public void TriggerAttack(int attackIndex) {
        if (isTimelineControlled) Attack(attackIndex);
    }
    #endregion

    void OnDrawGizmosSelected() {
        if (groundCheckPoint == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundCheckPoint.position, groundCheckSize);
    }
}
