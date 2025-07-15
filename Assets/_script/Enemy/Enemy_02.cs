using UnityEngine;
using UnityEngine.UI;
using Characters;

public class Enemy_02 : MonoBehaviour, IAttackable
{
    // ===== プロパティ =====
    public int HP => enemyStatus.HP;
    public int Attack => enemyStatus.Attack;

    // ===== 外部参照 =====
    [Header("外部参照")]
    public Transform playerTransform;
    public Player player;

    // ===== ステータス管理 =====
    [Header("ステータス")]
    public EnemyStatus enemyStatus;

    // ===== 内部変数 =====
    private Rigidbody2D rb2d;
    private HPSlider slider;

    // ===== 初期化処理 =====
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        slider = GetComponentInChildren<HPSlider>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        enemyStatus = new EnemyStatus("Dog", 7, 2, 6, EnemyType.Enemy_02);
        slider.SetHpSlider(enemyStatus);
    }

    void Update()
    {
        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);
        if (viewPos.x < 0 || viewPos.x > 1 || viewPos.y < 0 || viewPos.y > 1)
        {
            EnemySpawner.spawnedEnemies.Remove(gameObject);
            Destroy(gameObject);
        }
    }

    // ===== 移動処理 =====
    void FixedUpdate()
    {
        if (playerTransform == null) return;

        Vector2 moveDirection = rb2d.linearVelocity;
        float directionX = Mathf.Sign(playerTransform.position.x - transform.position.x);
        moveDirection.x = directionX * enemyStatus.moveSpeed;
        rb2d.linearVelocity = moveDirection;

        float x = Mathf.Abs(transform.localScale.x);
        if (moveDirection.x < 0) x = -x;
        transform.localScale = new Vector3(x, transform.localScale.y, transform.localScale.z);
    }

    // ===== 衝突処理 =====
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Bullet")) return;

        var bulletDamage = collision.gameObject.GetComponent<IAttackable>();
        enemyStatus.TakeDamage(bulletDamage.Attack);
        slider.UpdateHP();

        if (enemyStatus.IsDead)
        {
            EnemySpawner.spawnedEnemies.Remove(gameObject);
            Destroy(gameObject);
        }
    }

    // ===== プレイヤーのターゲット設定 =====
    public void SetTarget(Transform target)
    {
        playerTransform = target;
    }
}
