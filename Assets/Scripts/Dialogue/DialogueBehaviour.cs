using UnityEngine;
using UnityEngine.Playables;

/// <summary>Clip hội thoại trên Timeline: tạm dừng timeline cho tới khi đọc xong.</summary>
public class DialogueBehaviour : PlayableBehaviour {
    public DialogueObject dialogueObject;
    private bool hasPlayed;

    public override void OnBehaviourPlay(Playable playable, FrameData info) {
        if (!Application.isPlaying || dialogueObject == null || hasPlayed || DialogueManager.Instance == null) return;
        if (playable.GetGraph().GetResolver() is not PlayableDirector director) return;

        hasPlayed = true;
        director.Pause();
        DialogueManager.Instance.StartDialogue(dialogueObject, director.Resume);
    }
}
