using UnityEngine;
using Game;

public class Enemy_02 : MonoBehaviour
{
    //public float points = 1f; // この敵を破壊したときに得られるポイント
    /*private PointCounter pointCounter;*/
    private Transform player; // プレイヤーの位置
    public Enemies_02 enemy_02;
    private PlayerController playerController;
    private Collider2D enemyCollider;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // プレイヤーの位置を取得
        /*pointCounter = FindFirstObjectByType<PointCounter>();*/
        playerController = player.GetComponent<PlayerController>(); // プレイヤーのPlayerControllerを取得
        enemyCollider = GetComponent<Collider2D>(); // コライダーの取得
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemy_02 = new Enemies_02();
        enemy_02.name = "Dog";
        enemy_02.hp = 3;
        enemy_02.atk = 2;
        enemy_02.spd = 9;
    }

    void Update()
    {
        if (player != null)
        {
            spriteRenderer.flipX = (player.position.x < transform.position.x);

            // プレイヤーの方向に移動
            transform.position = Vector2.MoveTowards(transform.position, player.position, enemy_02.spd * Time.deltaTime);
        }

        if (enemy_02.hp <= 0)
        {
            Destroy(gameObject);
            Debug.Log("Enemy Destroyed!");
        }

        if (player == null)
        {
            return;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 衝突したオブジェクトが弾かどうかをチェック
        if (other.CompareTag("Bullet"))
        {
            if (playerController != null && playerController.playerInfo != null) // playerControllerとplayerInfoの存在をチェック
            {
                enemy_02.hp -= playerController.playerInfo.atk; // プレイヤーの攻撃力を使用する
                Debug.Log("Enemy HP: " + enemy_02.hp);
                if (enemy_02.hp <= 0)
                {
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
