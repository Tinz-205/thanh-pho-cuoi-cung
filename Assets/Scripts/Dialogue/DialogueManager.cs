using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Hộp thoại có chữ chạy. Bấm lần đầu để hiện hết câu, bấm tiếp để qua câu sau.</summary>
public class DialogueManager : MonoBehaviour {
    public static DialogueManager Instance { get; private set; }

    [Header("Giao diện")]
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI contentText;
    [SerializeField] private GameObject continueHint;

    [Header("Cài đặt")]
    [SerializeField] private float charactersPerSecond = 45f;

    private readonly Queue<DialogueLine> lines = new();
    private Action onFinished;
    private float visibleCharacters;
    private bool isActive;

    /// <summary>HUD ẩn đi trong lúc hội thoại để không che hộp thoại.</summary>
    public static bool IsOpen => Instance != null && Instance.isActive;

    private bool IsTyping => contentText.maxVisibleCharacters < contentText.textInfo.characterCount;

    void Awake() {
        Instance = this;
        group.alpha = 0f;
    }

    void OnDestroy() {
        if (Instance == this) Instance = null;
    }

    void Update() {
        group.alpha = Mathf.MoveTowards(group.alpha, isActive ? 1f : 0f, 6f * Time.deltaTime);
        if (!isActive || Time.timeScale <= 0f) return;

        if (IsTyping) {
            visibleCharacters += charactersPerSecond * Time.deltaTime;
            contentText.maxVisibleCharacters = Mathf.FloorToInt(visibleCharacters);
        }
        continueHint.SetActive(!IsTyping);

        if (!GameInput.Advance.WasPressedThisFrame()) return;
        if (IsTyping) contentText.maxVisibleCharacters = int.MaxValue;
        else ShowNextLine();
    }

    public void StartDialogue(DialogueObject dialogue, Action onFinished = null) {
        this.onFinished = onFinished;
        lines.Clear();
        foreach (DialogueLine line in dialogue.lines) lines.Enqueue(line);

        isActive = true;
        ShowNextLine();
    }

    private void ShowNextLine() {
        if (lines.Count == 0) {
            EndDialogue();
            return;
        }

        DialogueLine line = lines.Dequeue();
        CharacterData speaker = line.speaker;

        nameText.text = speaker.characterName;
        nameText.color = speaker.nameColor;
        portraitImage.enabled = speaker.characterPortrait != null;
        portraitImage.sprite = speaker.characterPortrait;

        visibleCharacters = 0f;
        contentText.text = line.text;
        contentText.maxVisibleCharacters = 0;
        contentText.ForceMeshUpdate();
    }

    private void EndDialogue() {
        isActive = false;
        Action callback = onFinished;
        onFinished = null;
        callback?.Invoke();
    }
}
