using UnityEngine;
using System.Collections.Generic;
using Characters;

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
    [SerializeField] private Transform[] spawnPoints_Enemy01_And_Boss;
    [SerializeField] private Transform[] spawnPoints_Enemy02;

    [SerializeField] private Transform player;

    private float timer = 5f;
    private float spawnBossTimer = 60f;

    private bool isEnemyTimer = true;
    private bool isBossEnemy = false;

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

        if (timer <= 0f && isEnemyTimer)
        {
            SpawnEnemy(spawnType);
            timer = 5f;
        }

        if (spawnBossTimer <= 0f && !isBossEnemy)
        {
            isEnemyTimer = false;
            isBossEnemy = true;
            SpawnEnemy(EnemyType.Boss);
            DestroyAllEnemies();
        }
    }

    private void SpawnEnemy(EnemyType type)
    {
        Transform point = GetSpawnPointByType(type);
        if (point == null) return;

        switch (type)
        {
            case EnemyType.Enemy_01:
                {
                    GameObject enemyObj = Instantiate(enemyprefab_01, point.position, Quaternion.identity);
                    Enemy_01 enemyScript = enemyObj.GetComponent<Enemy_01>();
                    if (enemyScript != null) enemyScript.SetTarget(player);
                    break;
                }
            case EnemyType.Enemy_02:
                {
                    GameObject enemyObj = Instantiate(enemyprefab_02, point.position, Quaternion.identity);
                    Enemy_02 enemyScript = enemyObj.GetComponent<Enemy_02>();
                    if (enemyScript != null) enemyScript.SetTarget(player);
                    break;
                }
            case EnemyType.Boss:
                {
                    Vector3 position = point.position;
                    Vector3 direction = player.position - position;
                    Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);
                    GameObject bossObj = Instantiate(bossPrefab, position, rotation);
                    BossEnemy bossScript = bossObj.GetComponent<BossEnemy>();
                    if (bossScript != null) bossScript.SetTarget(player);
                    break;
                }
        }
    }

    private Transform GetSpawnPointByType(EnemyType type)
    {
        Transform[] points = null;

        switch (type)
        {
            case EnemyType.Enemy_01:
            case EnemyType.Boss:
                points = spawnPoints_Enemy01_And_Boss;
                break;
            case EnemyType.Enemy_02:
                points = spawnPoints_Enemy02;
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
        GameObject[] enemies_01 = GameObject.FindGameObjectsWithTag("Enemy_01");
        GameObject[] enemies_02 = GameObject.FindGameObjectsWithTag("Enemy_02");

        foreach (GameObject enemy in enemies_01) Destroy(enemy);
        foreach (GameObject enemy in enemies_02) Destroy(enemy);
    }
}
