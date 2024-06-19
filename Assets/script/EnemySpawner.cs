using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] Transform player;
    private float timer = 5f;
    private float SPEnemyTimer = 60f;
    private bool isEnemyTimer = true;

    private float destroyTimer = 60f; // 追加：エネミー削除タイマー

    void Start()
    {
        if (prefab == null)
        {
            Debug.LogError("Prefab is not assigned in the inspector");
            return;
        }
    }

    void Update()
    {
        timer -= Time.deltaTime;
        SPEnemyTimer -= Time.deltaTime;

        if (timer <= 1f && isEnemyTimer)
        {
            SpawnEnemy();
            timer = 5f; // タイマーをリセット
        }

        if (SPEnemyTimer <= 0f)
        {
            isEnemyTimer = false;
        }

        destroyTimer -= Time.deltaTime; // エネミー削除タイマーを減少させる

        if (destroyTimer <= 0f)
        {
            DestroyAllEnemies(); // エネミーをすべて削除する
        }
    }

    void SpawnEnemy()
    {
        if (prefab == null)
        {
            Debug.LogError("Prefab is not assigned in the inspector");
            return;
        }

        if (isEnemyTimer) // isEnemyTimer == true と同じ意味
        {
            for (int i = 0; i < 4; i++) // 例として4個のインスタンスを作成
            {
                float x = Random.Range(-80f, 80f); // X座標を-80から80の間でランダムに選ぶ
                float y = Random.Range(-10f, 30f); // Y座標を-10から30の間でランダムに選ぶ
                float z = Random.Range(0f, 50f); // Z座標を0から50の間でランダムに選ぶ
                Vector3 position = new Vector3(x, y, z);

                Vector3 direction = player.position - position;
                Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);

                GameObject spawnedEnemy = Instantiate(prefab, position, rotation); // プレハブのインスタンス化
            }
        }
    }

    void DestroyAllEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy"); // タグが "Enemy" のすべてのオブジェクトを取得

        foreach (GameObject enemy in enemies)
        {
            Destroy(enemy); // エネミーを削除
        }
    }
}
