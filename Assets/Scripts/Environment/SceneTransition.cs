using UnityEngine;

/// <summary>Cửa qua màn: chạm vào là chuyển sang scene tiếp theo.</summary>
public class SceneTransition : MonoBehaviour {
    public string sceneToLoad;

    void OnTriggerEnter2D(Collider2D collision) {
        if (!collision.CompareTag("Player")) return;
        SceneLoader.Load(sceneToLoad);
        enabled = false;
    }
}
