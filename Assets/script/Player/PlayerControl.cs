using System.Collections;
using UnityEngine;
using Game;

public class PlayerController : MonoBehaviour
{
    private float jumpPower = 27.0f;
    private float MaxWidth = 400f;
    private float NomalSpeed = 10f;
    private float ChangeSpeed = 15f;
    private GameManager gameManager;
    private Rigidbody2D rigidbody2d;
    private bool isGrounded = true;
    private bool GetItems = false;
    private int UseitemId; // アイテムIDを保持する変数を追加
    public Animator animator;
    public Player playerInfo; // プレイヤーのステータス
    public RectTransform HPUI;

    private void Awake()
    {
        TryGetComponent(out animator);
        isGrounded = true; // 初期値を設定
    }

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>(); // GameManagerのインスタンスを取得
        rigidbody2d = GetComponent<Rigidbody2D>();
        playerInfo = new Player(); // プレイヤーのステータスを初期化
        playerInfo.name = "Player";
        playerInfo.hp = 10;
        playerInfo.atk = 1;
        playerInfo.spd = NomalSpeed;
    }

    void Update()
    {
        if (rigidbody2d == null)
        {
            return;
        }

        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            Debug.Log("ダッシュ！");
            playerInfo.spd = ChangeSpeed;
        }
        else
        {
            playerInfo.spd = NomalSpeed;
        }

        // 移動
        var horizontal = Input.GetKey(KeyCode.LeftArrow) ? -1 : (Input.GetKey(KeyCode.RightArrow) ? 1 : 0);
        var velocity = new Vector2(horizontal, 0).normalized;

        rigidbody2d.velocity = new Vector2(velocity.x * playerInfo.spd, rigidbody2d.velocity.y);

        // ジャンプ
        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {
            rigidbody2d.velocity = new Vector2(rigidbody2d.velocity.x, jumpPower); // y方向にジャンプパワーを与える
            isGrounded = false; // ジャンプ直後は空中にいる状態にする
            animator.speed = 0.8f;
            animator.SetTrigger("Jump"); // ジャンプアニメーションをトリガー
            Debug.Log("Jumping!"); // デバッグログを追加
        }

        // アイテム使用時の処理
        if (Input.GetKeyDown(KeyCode.E) && GetItems)
        {
            Debug.Log("UsingItem");
            gameManager.ProcessItem(UseitemId);// アイテムIDを渡してItemsに通知
            GetItems = false; // アイテムを使用したのでフラグをリセット
        }

        // プレイヤーの位置が画面外に行ったら消滅させる
        if (!IsVisible())
        {
            Destroy(gameObject);
            gameManager.OnPlayerDestroyed();
        }

        if (horizontal != 0)
        {
            transform.rotation = Quaternion.Euler(0, horizontal < 0 ? 180 : 0, 0);
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontal) * playerInfo.spd);
        }

        //HPゲージ
        float UI = (float)playerInfo.hp / 10;

        float newWidth = MaxWidth * UI;
        Vector2 hpsize = HPUI.sizeDelta;
        hpsize.x = newWidth;
        HPUI.sizeDelta = hpsize;
    }

    // ジャンプ
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.ResetTrigger("Jump"); // ジャンプアニメーションをリセット
            Debug.Log("ジャンプ!"); // デバッグログを追加
        }

        if (collision.gameObject.CompareTag("UpGround"))
        {
             isGrounded = true;
             animator.ResetTrigger("Jump"); // ジャンプアニメーションをリセット
             Debug.Log("ジャンプ!"); // デバッグログを追加
        }

        if (collision.gameObject.CompareTag("Items"))
        {
            GetItems = true;
            UseitemId = collision.gameObject.GetComponent<Items>().itemId; // アイテムのIDを取得
            Debug.Log("Itemid:" + UseitemId);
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

    // ダメージを受けた時の処理
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy_01"))
        {
            Enemy_01 enemyComponent = other.GetComponent<Enemy_01>();
            if (enemyComponent != null && enemyComponent.enemy_01 != null)
            {
                playerInfo.hp -= enemyComponent.enemy_01.atk; // エネミーの攻撃力を使用する
                Debug.Log("Player HP: " + playerInfo.hp);

                if (playerInfo.hp <= 0)
                {
                    StartCoroutine(Death());
                }
            }
            else
            {
                Debug.LogWarning("Enemy component or EnemyesInfo not found on the collided object!");
            }
        }

        if (other.CompareTag("Enemy_02"))
        {
            Enemy_02 enemyComponent = other.GetComponent<Enemy_02>();
            if (enemyComponent != null && enemyComponent.enemy_02 != null)
            {
                playerInfo.hp -= enemyComponent.enemy_02.atk; // エネミーの攻撃力を使用する
                Debug.Log("Player HP: " + playerInfo.hp);

                if (playerInfo.hp <= 0)
                {
                    StartCoroutine(Death());
                }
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

        if (other.CompareTag("BossBullet"))
        {
            playerInfo.hp -= 1;
            Debug.Log("Player HP:" + playerInfo.hp);

            if(playerInfo.hp <= 0)
            {
                StartCoroutine(Death());
            }
        }
    }

    private IEnumerator Death()
    {
        animator.SetTrigger("Death"); // 死ぬアニメーションをトリガー
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length); // アニメーションの再生が完了するまで待機

        Destroy(gameObject); // プレイヤーを破壊
        gameManager.OnPlayerDestroyed(); // ゲームマネージャーにプレイヤーが破壊されたことを通知
        Debug.Log("Player Destroyed!"); // デバッグログを追加
    }
}
