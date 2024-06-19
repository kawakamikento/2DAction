using UnityEngine;
using Game;
using System.Collections;

public class BossEnemy : MonoBehaviour
{
    private Transform player; // プレイヤーの位置
    public BossEnemyInfo BossInfo;
    private PlayerController playerController;
    private Collider2D enemyCollider;

    private enum BossState { Normal, Charging, Pausing }
    private BossState currentState = BossState.Normal;

    private float normalSpeed;
    private float chargeSpeed;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // プレイヤーの位置を取得
        playerController = player.GetComponent<PlayerController>(); // プレイヤーのPlayerControllerを取得
        enemyCollider = GetComponent<Collider2D>(); // コライダーの取得
        BossInfo = new BossEnemyInfo();
        BossInfo.name = "BossBat";
        BossInfo.hp = 300;
        BossInfo.atk = 2;
        BossInfo.spd = 4;

        normalSpeed = BossInfo.spd;
        chargeSpeed = BossInfo.spd *3;

        StartCoroutine(BossBehavior());
    }

    // Update is called once per frame
    void Update()
    {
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
            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

            // プレイヤーの方向に移動
            float currentSpeed = currentState == BossState.Charging ? chargeSpeed : normalSpeed;
            transform.position = Vector2.MoveTowards(transform.position, player.position, currentSpeed * Time.deltaTime);
        }

        if (BossInfo.hp <= 0)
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
                BossInfo.hp -= playerController.playerInfo.atk; // プレイヤーの攻撃力を使用する
                Debug.Log("BOSS HP: " + BossInfo.hp);
                if (BossInfo.hp <= 0)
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

    private IEnumerator BossBehavior()
    {
        while (true)
        {
            // Normal state
            currentState = BossState.Normal;
            yield return new WaitForSeconds(4f);

            // Charging state
            currentState = BossState.Charging;
            yield return new WaitForSeconds(2f);

            // Pausing state
            currentState = BossState.Pausing;
            yield return new WaitForSeconds(2f);
        }
    }
}

