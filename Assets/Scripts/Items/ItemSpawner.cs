using System.Collections;
using UnityEngine;

/// <summary>Định kỳ sinh vật phẩm (dùng ở phòng boss). Chỉ sinh cái mới khi cái cũ đã được nhặt.</summary>
public class ItemSpawner : MonoBehaviour {
    [Header("Spawner Settings")]
    public GameObject itemPrefab;
    public float spawnInterval = 10f;
    public float startDelay = 2f;

    [Header("Visuals")]
    public ParticleSystem spawnVFX;

    private GameObject currentItem;

    IEnumerator Start() {
        if (itemPrefab == null) yield break;
        yield return new WaitForSeconds(startDelay);

        var wait = new WaitForSeconds(spawnInterval);
        while (true) {
            if (currentItem == null) SpawnItem();
            yield return wait;
        }
    }

    private void SpawnItem() {
        if (spawnVFX != null) spawnVFX.Play();
        currentItem = Instantiate(itemPrefab, transform.position, Quaternion.identity);
        if (currentItem.TryGetComponent(out Rigidbody2D body)) body.AddForce(Vector2.up * 3f, ForceMode2D.Impulse);
    }

    void OnDrawGizmos() {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
