using UnityEngine;


public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    private float timer = 0f;


    void Start()
    {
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

            // xとzの範囲でランダムな位置にプレハブをインスタンス化
            for (int i = 0; i < 3; i++) // 例として100個のインスタンスを作成
            {
                float x = Random.Range(0f, 80f); // X座標を0から1000の間でランダムに選ぶ
                float y = Random.Range(0f, 30f); // Z座標を0から1000の間でランダムに選ぶ
                Vector3 position = new Vector3(x, y, -7f); // Y座標は常に50

                Instantiate(prefab, position, Quaternion.identity); // プレハブのインスタンス化

            }
    }
}