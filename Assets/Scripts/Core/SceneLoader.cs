using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Chuyển scene có hiệu ứng mờ dần. Tự tạo khi cần, không phải đặt vào scene.</summary>
public class SceneLoader : MonoBehaviour {
    private const float FadeTime = 0.35f;

    private static SceneLoader instance;
    private CanvasGroup group;
    private bool isLoading;

    public static void Load(string sceneName) {
        if (instance == null) Create();
        if (instance.isLoading) return;
        instance.StartCoroutine(instance.LoadRoutine(sceneName));
    }

    private static void Create() {
        var go = new GameObject("SceneLoader");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<SceneLoader>();

        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        var imageObject = new GameObject("Fade", typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(go.transform, false);
        var rect = (RectTransform)imageObject.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        imageObject.GetComponent<Image>().color = new Color(0.04f, 0.03f, 0.07f);

        instance.group = go.AddComponent<CanvasGroup>();
        instance.group.alpha = 0f;
        instance.group.blocksRaycasts = false;
    }

    private IEnumerator LoadRoutine(string sceneName) {
        isLoading = true;
        yield return Fade(1f);

        Time.timeScale = 1f;
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        if (operation != null) {
            while (!operation.isDone) yield return null;
        }

        isLoading = false;
        yield return Fade(0f);
    }

    private IEnumerator Fade(float target) {
        while (!Mathf.Approximately(group.alpha, target)) {
            // Giới hạn bước thời gian để khung hình đầu sau khi tải không làm mất hiệu ứng.
            float step = Mathf.Min(Time.unscaledDeltaTime, 0.05f) / FadeTime;
            group.alpha = Mathf.MoveTowards(group.alpha, target, step);
            yield return null;
        }
    }
}
