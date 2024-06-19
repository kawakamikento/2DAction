using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game;

public class PlayerController : MonoBehaviour
{
    private float jumpPower = 27.0f;
    private GameManager gameManager;
    private Rigidbody2D rigidbody2d;
    private Transform Enemy;
    private bool isGrounded;
    public Animator animator;
    public Player playerInfo; // パブリックに変更
    public Enemy enemy;
    public BossEnemy boss;

    private void Awake()
    {
        TryGetComponent(out animator);
    }

    // Start is called before the first frame update
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        gameManager = FindFirstObjectByType<GameManager>();
        playerInfo = new Player();// インスタンスを作成
        playerInfo.name = "Player";
        playerInfo.hp = 10;
        playerInfo.atk = 1;
        playerInfo.spd = 10;
    }

    // Update is called once per frame
    void Update()
    {
        if (rigidbody2d == null)
        {
            return;
        }

        // 移動
        var horizontal = Input.GetAxis("Horizontal");
        var velocity = new Vector2(horizontal, 0).normalized;
        var speed = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.A)) ? 1 : 1;

        rigidbody2d.velocity = new Vector2(velocity.x * playerInfo.spd * speed, rigidbody2d.velocity.y);

        // ジャンプ
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rigidbody2d.velocity = new Vector2(rigidbody2d.velocity.x, jumpPower); // y方向にジャンプパワーを与える
            isGrounded = false; // ジャンプ直後は空中にいる状態にする
            animator.speed = 0.8f;
            animator.SetTrigger("Jump"); // ジャンプアニメーションをトリガー
            Debug.Log("Jumping!"); // デバッグログを追加
        }

        if (Enemy != null)
        {
            // プレイヤーの位置からエネミーの位置への方向ベクトルを計算し、Y軸の回転角度を求める
            Vector3 direction = (Enemy.position - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, direction);
            float yRotation = targetRotation.eulerAngles.y;

            if (direction.x < 0)
            {
                yRotation += 180f;
            }
        }

        // プレイヤーの位置が画面外に行ったら消滅させる
        if (!IsVisible())
        {
            Destroy(gameObject);
            gameManager.OnPlayerDestroyed();
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.rotation = Quaternion.Euler(0, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg, 0);
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.rotation = Quaternion.Euler(0, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg, 0);
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontal) * speed);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.ResetTrigger("Jump"); // ジャンプアニメーションをリセット
            Debug.Log("ジャンプ!"); // デバッグログを追加
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            Debug.Log("ジャンプできないよ!"); // デバッグログを追加
        }
    }

    bool IsVisible()
    {
        // プレイヤーの位置が画面内にあるかどうかをチェックする
        Vector3 playerViewportPosition = Camera.main.WorldToViewportPoint(transform.position);
        return playerViewportPosition.x > 0 && playerViewportPosition.x < 1 && playerViewportPosition.y > 0 && playerViewportPosition.y < 1;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemyComponent = other.GetComponent<Enemy>();
            if (enemyComponent != null && enemyComponent.EnemyesInfo != null)
            {
                playerInfo.hp -= enemyComponent.EnemyesInfo.atk; // エネミーの攻撃力を使用する
                Debug.Log("Player HP: " + playerInfo.hp);

                if (playerInfo.hp == 0)
                {
                    StartCoroutine(Death());
                }
            }
            else
            {
                Debug.LogWarning("Enemy component or EnemyesInfo not found on the collided object!");
            }
        }

        if (other.CompareTag("Boss"))
        {
            BossEnemy bossComponent = other.GetComponent<BossEnemy>();
            if (bossComponent != null && bossComponent.BossInfo != null)
            {
                playerInfo.hp -= bossComponent.BossInfo.atk; // エネミーの攻撃力を使用する
                Debug.Log("Player HP: " + playerInfo.hp);

                if (playerInfo.hp <= 0)
                {
                    StartCoroutine(Death());
                }
            }
        }

         IEnumerator Death()
        {
            animator.SetTrigger("Death"); // 死ぬアニメーションをトリガー
            yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length); // アニメーションの再生が完了するまで待機

            Destroy(gameObject); // プレイヤーを破壊
            gameManager.OnPlayerDestroyed(); // ゲームマネージャーにプレイヤーが破壊されたことを通知
            Debug.Log("Player Destroyed!"); // デバッグログを追加
        }


    }
}


//