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
    private Collider2D playerCollider;
    private bool isGrounded;
    public Animator animator;
    public Player playerInfo; //プレイヤーのステ
    public Enemy_01 enemy_01; //エネミー1.2.3のステ
    public Enemy_02 enemy_02; 
    public BossEnemy boss;
    public RectTransform HPUI;

    private void Awake()
    {
        TryGetComponent(out animator);
        isGrounded = true; // 初期値を設定
    }

    // Start is called before the first frame update
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        gameManager = FindFirstObjectByType<GameManager>();
        playerCollider = GetComponent<Collider2D>();
        playerInfo = new Player();// インスタンスを作成
        playerInfo.name = "Player";
        playerInfo.hp = 10;
        playerInfo.atk = 1;
        playerInfo.spd = (int)NomalSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        if (rigidbody2d == null)
        {
            return;
        }

        // 移動
        var horizontal = Input.GetKey(KeyCode.LeftArrow) ? -1 : (Input.GetKey(KeyCode.RightArrow) ? 1 : 0);
        var velocity = new Vector2(horizontal, 0).normalized;
        var speed = (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.LeftArrow)) ? 1 : 1;

        rigidbody2d.velocity = new Vector2(velocity.x * playerInfo.spd * speed, rigidbody2d.velocity.y);

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            playerInfo.spd = (int)ChangeSpeed;
        }
        else
        {
            playerInfo.spd = (int)NomalSpeed;
        }

        // ジャンプ
        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {
            rigidbody2d.velocity = new Vector2(rigidbody2d.velocity.x, jumpPower); // y方向にジャンプパワーを与える
            isGrounded = false; // ジャンプ直後は空中にいる状態にする
            animator.speed = 0.8f;
            animator.SetTrigger("Jump"); // ジャンプアニメーションをトリガー
            Debug.Log("Jumping!"); // デバッグログを追加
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
            animator.SetFloat("Speed", Mathf.Abs(horizontal) * speed);
        }

        float UI = (float)playerInfo.hp / 10;

        float newWidth = MaxWidth * UI;
        Vector2 hpsize = HPUI.sizeDelta;
        hpsize.x = newWidth;
        HPUI.sizeDelta = hpsize;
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

        if (playerInfo.hp <= 0)
        {
            playerCollider.enabled = false;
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
