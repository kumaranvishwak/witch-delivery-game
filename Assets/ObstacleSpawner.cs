using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ObstacleSpawner : MonoBehaviour
{
    [System.Serializable]
    public class ObstacleType
    {
        public GameObject prefab;
        public float spawnWeight;
    }

    [Header("Obstacle Spawning")]
    public List<ObstacleType> obstacleTypes;
    public float minSpawnInterval = 2f;
    public float maxSpawnInterval = 5f;
    public float spawnDistance = 50f;
    public float horizontalSpawnRange = 8f;

    private float nextObstacleSpawnTime;

    private List<Vector3> activeSpawnPositions = new List<Vector3>();
    public float minimumSpawnDistance = 5f;

    private bool gameEnded = false;

    private void Start()
    {
        foreach (var obstacle in obstacleTypes)
            PoolManager.Instance.CreatePool(obstacle.prefab, 4);

        nextObstacleSpawnTime = Time.time + Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private void Update()
    {
        if (Time.time >= nextObstacleSpawnTime)
        {
            SpawnObstacle();
            nextObstacleSpawnTime = Time.time + Random.Range(minSpawnInterval, maxSpawnInterval);
        }
    }

    private void SpawnObstacle()
    {
        Vector3 spawnPos;
        int maxTries = 10;
        int tries = 0;

        do
        {
            float xPos = Random.Range(-horizontalSpawnRange, horizontalSpawnRange);
            spawnPos = new Vector3(xPos, 0, spawnDistance);
            tries++;
        }
        while (IsTooClose(spawnPos) && tries < maxTries);

        if (tries >= maxTries) return;

        float totalWeight = 0;
        foreach (var enemy in obstacleTypes) totalWeight += enemy.spawnWeight;

        float randomWeight = Random.Range(0, totalWeight);
        float currentWeight = 0;

        foreach (var obstacle in obstacleTypes)
        {
            currentWeight += obstacle.spawnWeight;
            if (randomWeight <= currentWeight)
            {
                PoolManager.Instance.SpawnFromPool(obstacle.prefab, spawnPos, Quaternion.Euler(0, 180, 0));
                activeSpawnPositions.Add(spawnPos);
                StartCoroutine(RemoveSpawnPosAfterDelay(spawnPos, 3f));
                break;
            }
        }
    }

    private bool IsTooClose(Vector3 newPos)
    {
        foreach (Vector3 pos in activeSpawnPositions)
        {
            if (Vector3.Distance(newPos, pos) < minimumSpawnDistance)
                return true;
        }
        return false;
    }

    IEnumerator RemoveSpawnPosAfterDelay(Vector3 pos, float delay)
    {
        yield return new WaitForSeconds(delay);
        activeSpawnPositions.Remove(pos);
    }
}