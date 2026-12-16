using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class DialogueClip : PlayableAsset {
    public DialogueObject dialogueObject;
    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner) {
        var playable = ScriptPlayable<DialogueBehaviour>.Create(graph);
        DialogueBehaviour db = playable.GetBehaviour();
        db.dialogueObject = dialogueObject;
        return playable;
    }
}