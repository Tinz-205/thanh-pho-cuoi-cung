using UnityEngine;
using UnityEngine.Events;

public class EnergySystem : MonoBehaviour {
    public int maxEnergy;
    public int currentEnergy;

    [Tooltip("Mana tự hồi mỗi giây.")]
    public float regenPerSecond = 1.5f;

    public UnityEvent<int, int> OnEnergyChanged;

    private float regenBuffer;

    void Awake() {
        currentEnergy = maxEnergy;
    }

    void Start() {
        OnEnergyChanged.Invoke(currentEnergy, maxEnergy);
    }

    void Update() {
        if (currentEnergy >= maxEnergy || regenPerSecond <= 0f) {
            regenBuffer = 0f;
            return;
        }

        regenBuffer += regenPerSecond * Time.deltaTime;
        if (regenBuffer < 1f) return;

        int whole = Mathf.FloorToInt(regenBuffer);
        regenBuffer -= whole;
        Restore(whole);
    }

    public bool HasEnough(int amount) => currentEnergy >= amount;

    public bool SpendEnergy(int amount) {
        if (!HasEnough(amount)) return false;
        currentEnergy -= amount;
        OnEnergyChanged.Invoke(currentEnergy, maxEnergy);
        return true;
    }

    public void Restore(int amount) {
        currentEnergy = Mathf.Clamp(currentEnergy + amount, 0, maxEnergy);
        OnEnergyChanged.Invoke(currentEnergy, maxEnergy);
    }
}
