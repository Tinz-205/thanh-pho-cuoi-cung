using TMPro;
using UnityEngine;

/// <summary>Thanh máu boss cỡ lớn, tự hiện khi boss bắt đầu giao chiến.</summary>
public class BossBar : MonoBehaviour {
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private StatBar bar;

    private EnemyBrain boss;

    void Awake() => group.alpha = 0f;

    void Update() {
        EnemyBrain active = EnemyBrain.ActiveBoss;
        bool isFighting = active != null && !active.IsTimelineControlled;

        if (isFighting && boss != active) Bind(active);
        if (boss != null) bar.SetValue(boss.Health.currentHealth, boss.Health.maxHealth);
        group.alpha = Mathf.MoveTowards(group.alpha, isFighting ? 1f : 0f, 2.5f * Time.deltaTime);
    }

    private void Bind(EnemyBrain target) {
        boss = target;
        nameText.text = boss.data.displayName;
        bar.SetValue(boss.Health.currentHealth, boss.Health.maxHealth);
        bar.Snap();
    }
}
