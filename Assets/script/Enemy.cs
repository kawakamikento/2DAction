using UnityEngine;
using Game;

public class Enemy : MonoBehaviour
{
    public float points = 1f; // この敵を破壊したときに得られるポイント
    private PointCounter pointCounter;
    private Transform player; // プレイヤーの位置
    private Enemyes EnemyesInfo;
    private PlayerController playerController;
    private float speed;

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
        if (player != null)
        {
            // プレイヤーの位置からエネミーの位置への方向ベクトルを計算し、Y軸の回転角度を求める
            Vector3 direction = (player.position - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, direction);
            float yRotation = targetRotation.eulerAngles.y;

            if(direction.x < 0)
            {
                yRotation += 180f;
            }

            // Y軸の回転角度を計算する際に、X軸とZ軸の回転角度は固定したままにする
            Vector3 currentRotation = transform.rotation.eulerAngles;
            transform.rotation = Quaternion.Euler(currentRotation.x, yRotation, currentRotation.z);

            // プレイヤーの方向に移動
            transform.position = Vector2.MoveTowards(transform.position, player.position, EnemyesInfo.spd * Time.deltaTime);
        }

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 衝突したオブジェクトが弾かどうかをチェック
        if (other.CompareTag("Bullet"))
        {
            if (playerController != null && playerController.characterInfo != null) // playerControllerとcharacterInfoの存在をチェック
            {
                EnemyesInfo.hp -= playerController.characterInfo.atk; // プレイヤーの攻撃力を使用する
                Debug.Log("Enemy HP: " + EnemyesInfo.hp);
                if (EnemyesInfo.hp <= 0)
                {
                    Destroy(gameObject);
                    Debug.Log("Enemy Destroyed!");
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
