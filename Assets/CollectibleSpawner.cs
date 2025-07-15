using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class CollectibleSpawner : MonoBehaviour
{
    [System.Serializable]
    public class CollectibleType
    {
        public GameObject prefab;
        public float spawnWeight; // Lower weight = rarer spawn
    }

    [Header("Collectible Spawning")]
    public List<CollectibleType> collectibleTypes;
    public float minSpawnInterval = 2.5f;
    public float maxSpawnInterval = 6f;
    public float spawnDistance = 50f;
    public float horizontalSpawnRange = 8f;
    public float minimumSpawnDistance = 5f;

    private float nextCollectibleSpawnTime;
    private List<Vector3> activeSpawnPositions = new List<Vector3>();

    private PlayerCollisionHandler player; // Reference to track progress

    private void Start()
    {
        foreach (var collectible in collectibleTypes)
            PoolManager.Instance.CreatePool(collectible.prefab, 3);

        player = FindObjectOfType<PlayerCollisionHandler>(); // Get player handler

        nextCollectibleSpawnTime = Time.time + Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private void Update()
    {
        if (Time.time >= nextCollectibleSpawnTime)
        {
            SpawnCollectible();
            nextCollectibleSpawnTime = Time.time + Random.Range(minSpawnInterval, maxSpawnInterval);
        }
    }

    private void SpawnCollectible()
    {
        if (player == null) return;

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

        // Filter out collected goals
        List<CollectibleType> filteredTypes = new List<CollectibleType>();

        foreach (var col in collectibleTypes)
        {
            string prefabName = col.prefab.name;

            if ((prefabName == "Berry" && player.berriesCollected >= player.berriesGoal) ||
                (prefabName == "Mushroom" && player.mushroomsCollected >= player.mushroomsGoal))
            {
                continue; // Skip fully collected ones
            }

            filteredTypes.Add(col);
        }

        if (filteredTypes.Count == 0) return; // Nothing left to spawn

        // Weighted random from remaining types
        float totalWeight = 0;
        foreach (var col in filteredTypes) totalWeight += col.spawnWeight;

        float randomWeight = Random.Range(0, totalWeight);
        float currentWeight = 0;

        foreach (var col in filteredTypes)
        {
            currentWeight += col.spawnWeight;
            if (randomWeight <= currentWeight)
            {
                PoolManager.Instance.SpawnFromPool(col.prefab, spawnPos, Quaternion.Euler(0, 180, 0));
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
