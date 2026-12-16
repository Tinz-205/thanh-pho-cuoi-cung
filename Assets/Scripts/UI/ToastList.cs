using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Danh sách thông báo ngắn (nhặt đồ, hết mana...).</summary>
public class ToastList : MonoBehaviour {
    private const float ShowTime = 2.2f;
    private const float FadeTime = 0.4f;

    private class Row {
        public CanvasGroup group;
        public TextMeshProUGUI label;
        public string message;
        public float hideAt;
    }

    [SerializeField] private CanvasGroup rowTemplate;
    [SerializeField] private int maxRows = 4;

    private readonly List<Row> rows = new();

    void Awake() => rowTemplate.gameObject.SetActive(false);

    public void Show(string message) {
        // Cùng một thông báo đang hiện thì chỉ gia hạn, tránh bị spam khi bấm liên tục.
        Row row = rows.Find(r => r.group.gameObject.activeSelf && r.message == message);
        if (row == null) row = GetFreeRow();

        row.message = message;
        row.label.text = message;
        row.hideAt = Time.unscaledTime + ShowTime;
        row.group.alpha = 1f;
        row.group.gameObject.SetActive(true);
        row.group.transform.SetAsLastSibling();
    }

    private Row GetFreeRow() {
        Row free = rows.Find(r => !r.group.gameObject.activeSelf);
        if (free != null) return free;

        if (rows.Count < maxRows) {
            CanvasGroup group = Instantiate(rowTemplate, transform);
            var row = new Row { group = group, label = group.GetComponentInChildren<TextMeshProUGUI>(true) };
            rows.Add(row);
            return row;
        }

        Row oldest = rows[0];
        foreach (Row row in rows) {
            if (row.hideAt < oldest.hideAt) oldest = row;
        }
        return oldest;
    }

    void Update() {
        foreach (Row row in rows) {
            if (!row.group.gameObject.activeSelf) continue;
            float timeLeft = row.hideAt - Time.unscaledTime;
            row.group.alpha = Mathf.Clamp01(timeLeft / FadeTime);
            if (timeLeft <= 0f) row.group.gameObject.SetActive(false);
        }
    }
}
