using TMPro;
using UnityEngine;

/// <summary>Bảng kết quả khi thua hoặc chiến thắng, kèm thống kê của lượt chơi.</summary>
public class ResultPanel : UIPanel {
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI killsText;
    [SerializeField] private TextMeshProUGUI potionsText;

    public override void Show() {
        int seconds = Mathf.FloorToInt(GameSession.PlayTime);
        timeText.text = $"{seconds / 60:00}:{seconds % 60:00}";
        killsText.text = GameSession.Kills.ToString();
        potionsText.text = GameSession.PotionsUsed.ToString();
        base.Show();
    }
}
