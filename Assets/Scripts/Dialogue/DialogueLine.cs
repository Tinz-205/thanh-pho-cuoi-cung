using UnityEngine;

[System.Serializable]
public class DialogueLine {
    public CharacterData speaker;
    [TextArea(3, 10)]
    public string text;
}
