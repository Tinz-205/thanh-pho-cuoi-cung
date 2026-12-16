using UnityEngine;

[CreateAssetMenu(fileName = "New Character", menuName = "Dialogue System/Character")]
public class CharacterData : ScriptableObject {
    public string characterName;
    public Sprite characterPortrait;
    public Color nameColor = Color.white;
    public bool isPlayer;
}