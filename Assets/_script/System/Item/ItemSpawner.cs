using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] ItemPrefabs;
    [SerializeField] private Transform[] spawnTransform;
    [SerializeField] private float spawnInterval = 10f;
    private float spawnTime;
    void Start()
    {
        if (ItemPrefabs == null)
        {
            Debug.LogError("Item1が存在していません");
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
        //スポーン地点の決定
        int transformIndex = Random.Range(0, spawnTransform.Length);
        Transform spawnPoint = spawnTransform[transformIndex];

        //スポーンアイテムの決定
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