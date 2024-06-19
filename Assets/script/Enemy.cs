using UnityEngine;
using Game;

public class Enemy : MonoBehaviour
{
    public float points = 1f; // この敵を破壊したときに得られるポイント
    private float DSEnemyTimer = 10f;
    /*private PointCounter pointCounter;*/
    private Transform player; // プレイヤーの位置
    public Enemyes EnemyesInfo;
    private PlayerController playerController;
    private Collider2D enemyCollider;
    private bool isDestroyed = false; // 敵がすでに破壊されたかどうかを確認するためのフラグ

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // プレイヤーの位置を取得
        /*pointCounter = FindFirstObjectByType<PointCounter>();*/
        playerController = player.GetComponent<PlayerController>(); // プレイヤーのPlayerControllerを取得
        enemyCollider = GetComponent<Collider2D>(); // コライダーの取得
        EnemyesInfo = new Enemyes
        {
            Enemyesname = 1,
            hp = 5,
            atk = 1,
            spd = 5
        };
    }

    void Update()
    {
        DSEnemyTimer -= Time.deltaTime;
        Debug.Log(DSEnemyTimer + " seconds");

        if (player != null)
        {
            // プレイヤーの位置からエネミーの位置への方向ベクトルを計算し、Y軸の回転角度を求める
            Vector3 direction = (player.position - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, direction);
            float yRotation = targetRotation.eulerAngles.y;

            if (direction.x < 0)
            {
                yRotation += 180f;
            }

            // Y軸の回転角度を計算する際に、X軸とZ軸の回転角度は固定したままにする
            Vector3 currentRotation = transform.rotation.eulerAngles;
            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

            // プレイヤーの方向に移動
            transform.position = Vector2.MoveTowards(transform.position, player.position, EnemyesInfo.spd * Time.deltaTime);
        }

        // 敵のHPが0以下またはタイマーが0以下になった場合に敵を破壊する
        if ((EnemyesInfo.hp <= 0 || DSEnemyTimer <= 0) && !isDestroyed)
        {
            isDestroyed = true;
            Destroy(gameObject);
            Debug.Log("Enemy Destroyed!");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 衝突したオブジェクトが弾かどうかをチェック
        if (other.CompareTag("Bullet"))
        {
            if (playerController != null && playerController.playerInfo != null) // playerControllerとplayerInfoの存在をチェック
            {
                EnemyesInfo.hp -= playerController.playerInfo.atk; // プレイヤーの攻撃力を使用する
                Debug.Log("Enemy HP: " + EnemyesInfo.hp);
                if (EnemyesInfo.hp <= 0 && !isDestroyed)
                {
                    isDestroyed = true;
                    Destroy(gameObject);
                    Debug.Log("Enemy Destroyed!");
                }
            }
        }

        if (other.CompareTag("Player") && playerController.playerInfo.hp <= 0)
        {
            enemyCollider.enabled = false;
        }
    }
}

/*private void OnDestroy()
{
    if (pointCounter != null)
    {
        pointCounter.AddPoints(points);
    }
}*/