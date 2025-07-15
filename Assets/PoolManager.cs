using UnityEngine;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;

    private Dictionary<GameObject, Queue<GameObject>> poolDictionary = new();

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void CreatePool(GameObject prefab, int initialSize = 5)
    {
        if (poolDictionary.ContainsKey(prefab)) return;

        Queue<GameObject> objectPool = new Queue<GameObject>();
        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            objectPool.Enqueue(obj);
        }

        poolDictionary[prefab] = objectPool;
    }

    public void SpawnFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        GameObject obj;
        if (poolDictionary[prefab].Count > 0)
        {
            obj = poolDictionary[prefab].Dequeue();
        }
        else
        {
            obj = Instantiate(prefab);
        }

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
    }

    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        poolDictionary[obj].Enqueue(obj);
    }
}
