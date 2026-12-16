using UnityEngine;

/// <summary>
/// Vật phẩm rơi trên đất.
/// Bình nhỏ (Health/Energy): hồi ngay khi chạm. Bình lớn (HealthPotion/ManaPotion): cất vào túi.
/// Nếu đang đầy máu/mana hoặc túi đã đầy thì vật phẩm nằm lại trên đất.
/// </summary>
public class PickupItem : MonoBehaviour {
    // Giữ nguyên giá trị 0 và 1 để không hỏng prefab cũ.
    public enum PickupType { Health = 0, Energy = 1, HealthPotion = 2, ManaPotion = 3 }

    public PickupType type;
    [Tooltip("Lượng hồi của bình nhỏ. Bình lớn dùng chỉ số trong PlayerInventory.")]
    public int amount;
    public string displayName;

    [Header("Hành vi")]
    public Transform visual;
    public SpriteRenderer[] renderers;
    [Tooltip("Khoảng cách bắt đầu bị hút về phía người chơi.")]
    public float magnetRadius = 2.5f;
    public float magnetSpeed = 12f;
    [Tooltip("Tự biến mất sau số giây này (0 = không biến mất).")]
    public float lifeTime = 25f;

    private const float PickupDelay = 0.45f;
    private const float BlinkTime = 5f;

    private Rigidbody2D body;
    private Collider2D playerBody;
    private float spawnTime;
    private float bobPhase;
    private bool isCollected;

    public bool RestoresHealth => type == PickupType.Health || type == PickupType.HealthPotion;

    void Awake() {
        body = GetComponent<Rigidbody2D>();
        spawnTime = Time.time;
        bobPhase = Random.value * Mathf.PI * 2f;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerBody = player.GetComponent<Collider2D>();
    }

    void Update() {
        float age = Time.time - spawnTime;
        if (visual) visual.localPosition = new Vector3(0f, 0.1f + 0.08f * Mathf.Sin(Time.time * 3.5f + bobPhase), 0f);

        if (lifeTime <= 0f) return;
        float timeLeft = lifeTime - age;
        if (timeLeft <= 0f) {
            Destroy(gameObject);
        } else if (timeLeft < BlinkTime) {
            bool isVisible = Mathf.Repeat(timeLeft * 5f, 1f) > 0.35f;
            foreach (SpriteRenderer item in renderers) item.enabled = isVisible;
        }
    }

    void FixedUpdate() {
        if (playerBody == null || Time.time - spawnTime < PickupDelay) return;

        Vector2 toPlayer = playerBody.bounds.center - transform.position;
        bool isPulled = toPlayer.sqrMagnitude < magnetRadius * magnetRadius && CanCollect(playerBody.gameObject);
        body.gravityScale = isPulled ? 0f : 1f;
        if (isPulled) body.linearVelocity = toPlayer.normalized * magnetSpeed;
    }

    void OnTriggerEnter2D(Collider2D collision) => TryCollect(collision);
    void OnTriggerStay2D(Collider2D collision) => TryCollect(collision);

    private void TryCollect(Collider2D collision) {
        if (isCollected || Time.time - spawnTime < PickupDelay) return;
        if (!collision.CompareTag("Player") || !CanCollect(collision.gameObject)) return;
        if (!Apply(collision.gameObject)) return;

        isCollected = true;
        if (AudioManager.Instance) AudioManager.Instance.PlayPickup();
        Destroy(gameObject);
    }

    private bool CanCollect(GameObject target) {
        switch (type) {
            case PickupType.Health:
                return target.TryGetComponent(out HealthSystem health) && !health.IsDead && health.currentHealth < health.maxHealth;
            case PickupType.Energy:
                return target.TryGetComponent(out EnergySystem energy) && energy.currentEnergy < energy.maxEnergy;
            case PickupType.HealthPotion:
                return target.TryGetComponent(out PlayerInventory bag) && bag.HealthPotions < bag.maxPotions;
            case PickupType.ManaPotion:
                return target.TryGetComponent(out PlayerInventory manaBag) && manaBag.ManaPotions < manaBag.maxPotions;
            default:
                return false;
        }
    }

    private bool Apply(GameObject target) {
        switch (type) {
            case PickupType.Health:
                target.GetComponent<HealthSystem>().Restore(amount);
                return true;
            case PickupType.Energy:
                target.GetComponent<EnergySystem>().Restore(amount);
                DamagePopup.ShowMana(target.transform.position, amount);
                return true;
            case PickupType.HealthPotion:
                if (!target.GetComponent<PlayerInventory>().TryAddHealthPotion()) return false;
                break;
            case PickupType.ManaPotion:
                if (!target.GetComponent<PlayerInventory>().TryAddManaPotion()) return false;
                break;
        }

        GameUI.Notify($"+1 {displayName}");
        return true;
    }
}
