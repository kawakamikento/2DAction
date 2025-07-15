using UnityEngine;

public class BossBullet : MonoBehaviour, IAttackable
{
    // ===== プロパティ =====
    [Header("攻撃パラメータ")]
    public int Attack => attack;
    private int attack;

    [Header("移動パラメータ")]
    private float shootSpeed = 10f;
    
    // ===== 内部変数 =====
    private Vector2 targetPosition;
    private Rigidbody2D rb;

    // ===== 初期化処理 =====
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Vector2 moveDirection = (targetPosition - (Vector2)transform.position).normalized;
        rb.linearVelocity = moveDirection * shootSpeed;
    }

    // ===== 衝突処理 =====
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }

    // ===== セッターメソッド =====
    public void SetTarget(Transform player) => targetPosition = player.position;
    public void SetAttack(int enemyAttack) => attack = enemyAttack;
}