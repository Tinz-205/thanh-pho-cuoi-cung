using UnityEngine;
using UnityEngine.Playables;

public class CutSceneTrigger : MonoBehaviour {
    public PlayableDirector timeline;

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            if (timeline != null) timeline.Play();
            gameObject.SetActive(false);
        }
    }
}