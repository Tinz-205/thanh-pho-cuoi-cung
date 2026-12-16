using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue System/Dialogue Object")]
public class DialogueObject : ScriptableObject {
    public List<DialogueLine> lines;
}