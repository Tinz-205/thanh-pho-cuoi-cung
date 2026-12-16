using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/Attack/Spawn Object (Boss)")]
public class SpawnObjectAction : AttackAction {
    [Header("Prefab")]
    public GameObject prefabToSpawn;

    [Header("Settings")]
    public int spawnCount = 1;
    [Tooltip("Độ trễ giữa các lần spawn (nếu count > 1).")]
    public float spawnInterval = 0.2f;

    [Header("Positioning")]
    [Tooltip("True: Sấm sét (nhắm người chơi). False: Mưa lửa (ngẫu nhiên).")]
    public bool spawnOnPlayer = true;

    [Tooltip("Độ cao spawn so với mặt đất (0 = mặt đất, 10 = trên trời).")]
    public float spawnHeightOffset;

    [Tooltip("Phạm vi X ngẫu nhiên tính từ vị trí Boss: x = bên trái, y = bên phải.")]
    public Vector2 randomRangeX = new Vector2(10f, 10f);

    public override void Act(EnemyBrain brain) => brain.StartCoroutine(SpawnRoutine(brain));

    private IEnumerator SpawnRoutine(EnemyBrain brain) {
        var wait = new WaitForSeconds(spawnInterval);
        for (int i = 0; i < spawnCount; i++) {
            if (brain.Health.IsDead) yield break;

            float bossX = brain.transform.position.x;
            float x = spawnOnPlayer && brain.player != null
                ? brain.player.position.x
                : Random.Range(bossX - randomRangeX.x, bossX + randomRangeX.y);

            // Boss luôn đứng trên mặt đất nên lấy Y của boss làm mốc.
            Vector3 position = new Vector3(x, brain.transform.position.y + spawnHeightOffset, 0f);
            GameObject spawned = Instantiate(prefabToSpawn, position, Quaternion.identity);
            if (spawned.TryGetComponent(out IHazard hazard)) hazard.ScaleDamage(brain.CurrentAttackMultiplier);

            yield return wait;
        }
    }
}
