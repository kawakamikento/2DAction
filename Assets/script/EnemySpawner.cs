using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] Transform player;
    private float timer = 0f;

    void Start()
    {
        if (prefab == null)
        {
            Debug.LogError("Prefab is not assigned in the inspector");
            return;
        }

        SpawnEnemy();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 5f)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        if (prefab == null)
        {
            Debug.LogError("Prefab is not assigned in the inspector");
            return;
        }

        for (int i = 0; i < 3; i++) // 例として3個のインスタンスを作成
        {
            float x = Random.Range(-80f, 80f); // X座標を0から80の間でランダムに選ぶ
            float y = Random.Range(-10f, 30f); // Y座標を0から30の間でランダムに選ぶ
            float z = Random.Range(0f, 50f); // Z座標を0から50の間でランダムに選ぶ
            Vector3 position = new Vector3(x, y, z);

            Vector3 direction = player.position - position;
            Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);

            Instantiate(prefab, position, Quaternion.identity); // プレハブのインスタンス化
        }
    }
}
