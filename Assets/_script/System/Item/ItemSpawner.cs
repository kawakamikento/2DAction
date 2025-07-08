using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField] GameObject ItemPrefab_01;
    [SerializeField] GameObject ItemPrefab_02;
    [SerializeField] private float spawnInterval = 10f;
    private float spawnTime;
    void Start()
    {
        if (ItemPrefab_01 == null)
        {
            Debug.LogError("Item1が存在していません");
        }

        if (ItemPrefab_02 == null)
        {
            Debug.LogError("Item2が存在していません");
        }

        spawnTime = Time.time;
    }

    void Update()
    {
        if (Time.time - spawnTime >= spawnInterval)
        {
            ItemSpawn();
            spawnTime = Time.time;
        }
    }

    void ItemSpawn()
    {
        GameObject randomItem = Random.Range(0, 2) == 0 ? ItemPrefab_01 : ItemPrefab_02;
        Instantiate(randomItem, transform.position, Quaternion.identity);
    }
}