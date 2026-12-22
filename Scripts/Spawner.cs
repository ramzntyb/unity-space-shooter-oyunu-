using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject meteorPrefab;
    public float spawnInterval = 1.5f;
    public float minX = -2.2f;
    public float maxX = 2.2f;
    public float spawnY = 5.5f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnObject), 1f, spawnInterval);
    }

    void SpawnObject()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

        if (Random.value < 0.5f && enemyPrefab != null)
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        else if (meteorPrefab != null)
            Instantiate(meteorPrefab, spawnPos, Quaternion.identity);
    }
}