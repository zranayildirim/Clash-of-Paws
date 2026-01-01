using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("UI Panels (assign in Inspector)")]
    public GameObject mainButtonsPanel;
    public GameObject dogTypesPanel;

    [Header("Dog Spawn Settings")]
    public Transform dogSpawnPoint;

    [Header("Melee Dog")]
    public GameObject meleeDogPrefab;
    public int meleeDogCost = 20;

    [Header("Ranged Dog")]
    public GameObject rangedDogPrefab;
    public int rangedDogCost = 35;

    [Header("Tank Dog")]
    public GameObject tankDogPrefab;
    public int tankDogCost = 50;

    public void OpenDogTypesPanel()
    {
        if (mainButtonsPanel == null || dogTypesPanel == null)
        {
            Debug.LogError("❌ Panels not assigned in SpawnManager!");
            return;
        }

        mainButtonsPanel.SetActive(false);
        dogTypesPanel.SetActive(true);
        Debug.Log("Opened DogTypesPanel");
    }

    public void ReturnToMainPanel()
    {
        if (mainButtonsPanel == null || dogTypesPanel == null)
        {
            Debug.LogError("❌ Panels not assigned in SpawnManager!");
            return;
        }

        dogTypesPanel.SetActive(false);
        mainButtonsPanel.SetActive(true);
        Debug.Log("Returned to MainPanel");
    }

    public void SpawnMeleeDog()
    {
        TrySpawnDog(meleeDogPrefab, meleeDogCost, "MeleeDog");
    }

    public void SpawnRangedDog()
    {
        TrySpawnDog(rangedDogPrefab, rangedDogCost, "RangedDog");
    }

    public void SpawnTankDog()
    {
        TrySpawnDog(tankDogPrefab, tankDogCost, "TankDog");
    }

    private void TrySpawnDog(GameObject prefab, int cost, string name)
    {
        if (prefab == null || dogSpawnPoint == null)
        {
            Debug.LogError($"❌ {name} prefab or spawn point missing!");
            return;
        }

        if (GameManager.I == null)
        {
            Debug.LogError("❌ GameManager reference missing!");
            return;
        }

        if (!GameManager.I.SpendCoins(cost))
        {
            Debug.Log($"❌ Not enough coins for {name} (cost: {cost})");
            return;
        }

        float yOffset = 0f;
        SpawnOffset offset = prefab.GetComponent<SpawnOffset>();
        if (offset != null)
        {
            yOffset = offset.yOffset;
        }

        Vector3 spawnPos = dogSpawnPoint.position + new Vector3(0f, yOffset, 0f);

        Instantiate(prefab, spawnPos, Quaternion.identity);
        Debug.Log($"✅ Spawned {name} at {spawnPos} (offset {yOffset})");
    }
}
