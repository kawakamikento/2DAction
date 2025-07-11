using UnityEngine;
using Characters;
using System.Linq;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public GameManager gameManager;

    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject enemyprefab_01;
    [SerializeField] private GameObject enemyprefab_02;
    [SerializeField] private GameObject bossPrefab;

    [Header("Spawn Target")]
    [SerializeField] private EnemyType spawnType = EnemyType.Enemy_01;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints_Enemy01;
    [SerializeField] private Transform[] spawnPoints_Enemy02;
    [SerializeField] private Transform[] spawnPoint_Boss;

    private float timer = 5f;
    private float spawnBossTimer = 30f;

    private bool isEnemyTimer = true;
    private bool isBossEnemy = false;
    public static List<GameObject> spawnedEnemies = new List<GameObject>();


    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();

        if (enemyprefab_01 == null) Debug.LogError("エネミー01のプレハブが未設定");
        if (enemyprefab_02 == null) Debug.LogError("エネミー02のプレハブが未設定");
        if (bossPrefab == null) Debug.LogError("ボスのプレハブが未設定");
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        spawnBossTimer -= Time.deltaTime;

        if (timer <= 1f && isEnemyTimer)
        {
            int spawnedCount = 0;

            while (spawnedCount < 2)
            {
                EnemyType randomType = (EnemyType)Random.Range(0, System.Enum.GetValues(typeof(EnemyType)).Length);

                if (randomType == EnemyType.Boss)
                    continue;

                SpawnEnemy(randomType);
                spawnedCount++;
            }

            timer = 5f;
        }

        if (spawnBossTimer <= 0f && !isBossEnemy)
        {
            isEnemyTimer = false;
            isBossEnemy = true;
            DestroyAllEnemies();
            SpawnEnemy(EnemyType.Boss);
            Debug.Log("呼ばれたよ");
        }
    }

    private void SpawnEnemy(EnemyType type)
    {
        Transform point = GetSpawnPointByType(type);
        GameObject enemyObj = null;
        if (point == null) return;


        switch (type)
        {
            case EnemyType.Enemy_01:
                {
                    enemyObj = Instantiate(enemyprefab_01, point.position, Quaternion.identity);
                    break;
                }
            case EnemyType.Enemy_02:
                {
                    enemyObj = Instantiate(enemyprefab_02, point.position, Quaternion.identity);
                    break;
                }
            case EnemyType.Boss:
                {
                    enemyObj = Instantiate(bossPrefab, point.position, Quaternion.identity);
                    break;
                }
        }

        if (enemyObj != null)
        {
            spawnedEnemies.Add(enemyObj);
        }

        Debug.Log("spawnedEnemies リスト: " + string.Join(", ", spawnedEnemies.Select(e => e == null ? "null" : e.name)));

    }

    private Transform GetSpawnPointByType(EnemyType type)
    {
        Transform[] points = null;

        switch (type)
        {
            case EnemyType.Enemy_01:
                points = spawnPoints_Enemy01;
                break;
            case EnemyType.Enemy_02:
                points = spawnPoints_Enemy02;
                break;
            case EnemyType.Boss:
                points = spawnPoint_Boss;
                break;
        }

        if (points == null || points.Length == 0)
        {
            Debug.LogWarning($"Spawn points not set for {type}.");
            return null;
        }

        int index = Random.Range(0, points.Length);
        return points[index];
    }

    private void DestroyAllEnemies()
    {
        foreach (var enemy in FindObjectsOfType<Enemy_01>())
        {
            Destroy(enemy.gameObject);
        }

        foreach (var enemy in FindObjectsOfType<Enemy_02>())
        {
            Destroy(enemy.gameObject);
        }
    }
}
