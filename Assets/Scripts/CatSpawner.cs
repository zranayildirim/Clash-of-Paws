using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public Transform spawnPoint;

    [Header("Cat Prefabs")]
    public GameObject meleeCatPrefab;
    public GameObject rangedCatPrefab;
    public GameObject tankCatPrefab;

    [Header("Timing")]
    public float spawnInterval = 5f;   
    public int maxAliveCats = 10;     

    private float nextSpawnTime = 0f;

    void Update()
    {
        if (spawnPoint == null)
        {
            Debug.LogWarning("CatSpawner: No spawnPoint assigned!");
            return;
        }

        int aliveCats = GameObject.FindGameObjectsWithTag("Cat").Length;
        if (aliveCats >= maxAliveCats)
            return;

        // Time to spawn?
        if (Time.time >= nextSpawnTime)
        {
            SpawnRandomCat();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void SpawnRandomCat()
    {
        GameObject prefabToSpawn = ChooseRandomCatPrefab();

        if (prefabToSpawn == null)
        {
            Debug.LogWarning("CatSpawner: No cat prefab assigned!");
            return;
        }

        float yOffset = 0f;
        SpawnOffset offset = prefabToSpawn.GetComponent<SpawnOffset>();
        if (offset != null)
        {
            yOffset = offset.yOffset;
        }

        Vector3 spawnPos = spawnPoint.position + new Vector3(0f, yOffset, 0f);

        Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
    }

    GameObject ChooseRandomCatPrefab()
    {
        float r = Random.value;

        if (r < 0.5f)
            return meleeCatPrefab;
        else if (r < 0.8f)
            return rangedCatPrefab;
        else
            return tankCatPrefab;
    }
}
