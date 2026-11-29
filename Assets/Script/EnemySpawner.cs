using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject enemyPrefab;              // Musuh api kecil (pengejar)
    public GameObject fireThrowerPrefab;        // Musuh baru berhoodie (penyembur api)
    [Range(0f, 1f)]
    public float fireThrowerSpawnChance = 0.35f; // 35% peluang muncul musuh penyembur api

    public Transform playerTransform;
    public float spawnInterval = 2f;
    public float spawnRadius = 11f;

    private float timer;

    void Update()
    {
        if (enemyPrefab == null || playerTransform == null || !playerTransform.gameObject.activeInHierarchy)
            return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 spawnOffset = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle)) * spawnRadius;
        Vector3 spawnPosition = playerTransform.position + (Vector3)spawnOffset;

        GameObject prefabToSpawn = enemyPrefab;
        if (fireThrowerPrefab != null && Random.value < fireThrowerSpawnChance)
        {
            prefabToSpawn = fireThrowerPrefab;
        }

        Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
    }
}