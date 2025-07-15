using UnityEngine;
using Characters;

public class Enemy_01 : MonoBehaviour, IAttackable
{
    // ===== プロパティ =====
    [Header("ステータス")]
    public int HP => enemyStatus.HP;
    public int Attack => enemyStatus.Attack;

    // ===== 内部変数 =====
    private Rigidbody2D rb2d;
    public Transform playerTransform;
    public EnemyStatus enemyStatus;
    public Player player;
    private HPSlider slider;

    // ===== 初期化処理 =====
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        slider = GetComponentInChildren<HPSlider>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        enemyStatus = new EnemyStatus("bat", 10, 1, 3, EnemyType.Enemy_01);
        slider.SetHpSlider(enemyStatus);
    }

    // ===== 移動処理 =====
    void FixedUpdate()
    {
        if (playerTransform == null) return;

        Vector3 moveDirection = (playerTransform.position - transform.position).normalized;
        rb2d.linearVelocity = moveDirection * enemyStatus.moveSpeed;
        UpdateFacing(moveDirection);
    }

    private void UpdateFacing(Vector3 moveDirection)
    {
        float x = Mathf.Abs(transform.localScale.x);
        if (moveDirection.x < 0) x = -x;
        transform.localScale = new Vector3(x, transform.localScale.y, transform.localScale.z);
    }

    // ===== 衝突処理 =====
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Bullet")) return;

        ProcessBulletHit(collision);
    }

    private void ProcessBulletHit(Collision2D collision)
    {
        var bulletDamage = collision.gameObject.GetComponent<IAttackable>();
        enemyStatus.TakeDamage(bulletDamage.Attack);
        slider.UpdateHP();
        Debug.Log($"残りHP:{enemyStatus.HP}");

        if (enemyStatus.IsDead)
        {
            EnemySpawner.spawnedEnemies.Remove(gameObject);
            Destroy(gameObject);
        }
    }
}