using UnityEngine;
using Game;

public class Enemy : MonoBehaviour
{
    public float points = 1f; // この敵を破壊したときに得られるポイント
    private PointCounter pointCounter;
    private Transform player; // プレイヤーの位置
    private Enemyes EnemyesInfo;
    private PlayerController playerController;
    private Vector2 direction;
    private float speed;

    public void Initialize(Vector2 dir, float spd)
    {
        direction = dir;
        speed = spd;
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // プレイヤーの位置を取得
        pointCounter = FindFirstObjectByType<PointCounter>();
        playerController = player.GetComponent<PlayerController>(); // プレイヤーのPlayerControllerを取得
        EnemyesInfo = new Enemyes();
        EnemyesInfo.Enemyesname = 1;
        EnemyesInfo.hp = 10;
        EnemyesInfo.atk = 5;
        EnemyesInfo.spd = 5;
    }

    void Update()
    {
        Vector3 position = transform.position;

        if (player != null)
        {
            // プレイヤーの方向を向く
            Vector2 direction = (player.position - transform.position).normalized;
            transform.up = direction;

            // プレイヤーに向かって移動
            transform.position = Vector2.MoveTowards(transform.position, player.position, EnemyesInfo.spd * Time.deltaTime);
        }
        MoveEnemy();
    }

    void MoveEnemy()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 衝突したオブジェクトが弾かどうかをチェック
        if (other.CompareTag("Bullet"))
        {
            if (playerController != null && playerController.characterInfo != null) // playerControllerとcharacterInfoの存在をチェック
            {
                EnemyesInfo.hp -= playerController.characterInfo.atk; // プレイヤーの攻撃力を使用する
                Debug.Log("Enemy HP" + EnemyesInfo.hp);
                if (EnemyesInfo.hp <= 0)
                {
                    Destroy(gameObject);
                    Debug.Log("OH!");
                }
            }
        }
    }

    private void OnDestroy()
    {
        if (pointCounter != null)
        {
            pointCounter.AddPoints(points);
        }
    }
}
