using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    // ===== 設定値 =====
    [SerializeField] private GameObject[] ItemPrefabs;
    [SerializeField] private Transform[] spawnTransform;
    [SerializeField] private float spawnInterval = 10f;

    // ===== 内部変数 =====
    private float spawnTime;

    // ===== 初期化処理 =====
    void Start()
    {
        if (ItemPrefabs == null)
        {
            Debug.LogError("Item1が存在していません");
        }

        spawnTime = Time.time;
    }

    // ===== 更新処理 =====
    void Update()
    {
        if (Time.time - spawnTime >= spawnInterval)
        {
            ItemSpawn();
            spawnTime = Time.time;
        }
    }

    // ===== アイテム生成処理 =====
    void ItemSpawn()
    {
        int transformIndex = Random.Range(0, spawnTransform.Length);
        Transform spawnPoint = spawnTransform[transformIndex];

        int itemIndex = Random.Range(0, ItemPrefabs.Length);
        GameObject randomItem = ItemPrefabs[itemIndex];

        if (spawnTransform == null)
        {
            Debug.LogWarning("SpawnTransformがnullです インスペクターを確認してください");
            return;
        }

        Instantiate(randomItem, spawnPoint.position, Quaternion.identity);
    }
}
