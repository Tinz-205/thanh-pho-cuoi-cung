using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Một ô trên thanh hành động: bình thuốc hoặc chiêu thức.</summary>
public class ActionSlot : MonoBehaviour {
    private static readonly Color Dimmed = new Color(0.42f, 0.4f, 0.5f, 0.85f);

    [SerializeField] private Image icon;
    [SerializeField] private Image cooldownOverlay;
    [SerializeField] private TextMeshProUGUI countText;

    public void SetCount(int count, int max) {
        countText.text = $"{count}/{max}";
        countText.color = count > 0 ? Color.white : new Color(1f, 0.45f, 0.45f);
    }

    public void SetAvailable(bool isAvailable) => icon.color = isAvailable ? Color.white : Dimmed;

    /// <summary>0 = không phủ, 1 = phủ kín ô.</summary>
    public void SetOverlay(float amount) => cooldownOverlay.fillAmount = amount;
}
