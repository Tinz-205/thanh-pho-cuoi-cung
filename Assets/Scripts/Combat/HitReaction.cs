using System.Collections;
using UnityEngine;

public class HitReaction : MonoBehaviour {
    private static readonly int HitTrigger = Animator.StringToHash("hit");
    private static readonly int HitState = Animator.StringToHash("Hit");
    private static readonly int AttackingBool = Animator.StringToHash("isAttacking");

    [Header("Hit flash fx")]
    public Color flashColor = new Color(1f, 0.45f, 0.45f, 1f);
    public float flashDuration = 0.12f;

    private SpriteRenderer sr;
    private Animator animator;
    private CharacterSoundController soundController;
    private bool hasHitAnimation;
    private bool hasAttackingParameter;
    private Coroutine flashRoutine;

    /// <summary>Màu gốc của sprite (quái tinh anh có màu riêng).</summary>
    public Color BaseColor { get; private set; } = Color.white;

    void Awake() {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        soundController = GetComponent<CharacterSoundController>();
        BaseColor = sr.color;

        if (animator == null || animator.runtimeAnimatorController == null) return;
        bool hasHitParameter = false;
        foreach (AnimatorControllerParameter parameter in animator.parameters) {
            if (parameter.nameHash == AttackingBool) hasAttackingParameter = true;
            if (parameter.nameHash == HitTrigger) hasHitParameter = true;
        }
        hasHitAnimation = hasHitParameter && animator.HasState(0, HitState);
    }

    public void SetBaseColor(Color color) {
        BaseColor = color;
        sr.color = color;
    }

    public void TriggerReaction() {
        if (soundController) soundController.PlayHitSound();
        if (!isActiveAndEnabled) return;

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashCoroutine());

        // Đang ra đòn thì không bị ngắt động tác, chỉ nháy màu.
        bool isAttacking = hasAttackingParameter && animator.GetBool(AttackingBool);
        if (hasHitAnimation && !isAttacking) animator.SetTrigger(HitTrigger);
    }

    private IEnumerator FlashCoroutine() {
        sr.color = flashColor;
        yield return new WaitForSeconds(Mathf.Max(0.05f, flashDuration));
        sr.color = BaseColor;
        flashRoutine = null;
    }

    void OnDisable() {
        if (sr) sr.color = BaseColor;
    }
}
