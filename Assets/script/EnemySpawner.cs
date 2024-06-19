using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] GameObject Boss;
    [SerializeField] Transform player;
    private float timer = 5f;
    private float SpawnEnemyTimer = 60f;
    private bool isEnemyTimer = true;
    private bool isBossEnemy = false;

    private float destroyTimer = 60f; // 追加：エネミー削除タイマー

    void Start()
    {
        if (prefab == null)
        {
            Debug.LogError("エネミーのプレハブが存在しません");
            return;
        }

        if (Boss == null)
        {
            Debug.LogError("ボスのプレハブが存在しません");
            return;
        }
    }

    void Update()
    {
        timer -= Time.deltaTime;
        SpawnEnemyTimer -= Time.deltaTime;

        if (timer <= 1f && isEnemyTimer)
        {
            SpawnEnemy();
            timer = 5f; // タイマーをリセット
        }

        if (SpawnEnemyTimer <= 0f && !isBossEnemy)
        {
            isEnemyTimer = false;
            isBossEnemy = true;
            SpawnBossEnemy(); // ボスをスポーンする
        }

        destroyTimer -= Time.deltaTime; // エネミー削除タイマーを減少させる

        if (destroyTimer <= 1f)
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
                spawnedEnemy.tag = "Enemy"; // エネミーにタグを設定
            }
        }
    }

    void SpawnBossEnemy()
    {
        if (Boss == null)
        {
            Debug.LogError("ボスのプレハブが存在しません");
            return;
        }

        if (isBossEnemy)
        {
            float x = 70f;
            float y = 25f;
            float z = 0f;
            Vector3 position = new Vector3(x, y, z);

            Vector3 direction = player.position - position;
            Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);

            GameObject spawnedBoss = Instantiate(Boss, position, rotation); // ボスのインスタンス化
            spawnedBoss.tag = "Boss"; // ボスにタグを設定
        }
    }

    void DestroyAllEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy"); // タグが "Enemy" のすべてのオブジェクトを取得

        foreach (GameObject enemy in enemies)
        {
            if (enemy.tag != "Boss") // タグが "Boss" でないオブジェクトのみを削除
            {
                Destroy(enemy); // エネミーを削除
            }
        }
    }
}
