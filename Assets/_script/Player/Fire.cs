using UnityEngine;

public class Fire : MonoBehaviour, IAttackable
{
    // ===== 内部変数 =====
    private Rigidbody2D rb2d;

    [Header("弾の速度")]
    public float shootSpeed = 5f;

    private GameObject target;
    private bool isAutoShot = false;
    private float autoEndTime = 0f;

    private int attack;
    public int Attack => attack;

    // ===== 初期化処理 =====
    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.linearVelocity = transform.right * shootSpeed;
    }

    // ===== 自動追尾弾処理の開始 =====
    public void ProcessAutoShot(float autoTime)
    {
        target = GetNearestEnemy();
        if (target == null)
        {
            Debug.LogWarning("AutoShot: ターゲットが見つかりません");
            return;
        }

        isAutoShot = true;
        autoEndTime = Time.time + autoTime;
    }

    // ===== 更新処理（自動追尾） =====
    private void Update()
    {
        if (!isAutoShot) return;

        if (Time.time >= autoEndTime)
        {
            Destroy(gameObject);
            return;
        }

        if (target == null || !target.activeInHierarchy)
        {
            target = GetNearestEnemy();
            if (target == null) return;
        }

        Vector2 dir = (target.transform.position - transform.position).normalized;
        rb2d.linearVelocity = dir * shootSpeed;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    // ===== 最も近い敵を取得 =====
    private GameObject GetNearestEnemy()
    {
        float minDist = float.MaxValue;
        GameObject nearest = null;

        foreach (var enemy in EnemySpawner.spawnedEnemies)
        {
            if (enemy == null) continue;

            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = enemy;
            }
        }

        return nearest;
    }

    // ===== 衝突処理 =====
    private void OnCollisionEnter2D(Collision2D collision)
    {
        string tag = collision.gameObject.tag;

        if (tag == "Ground" || tag == "Enemy" || tag == "Boss")
        {
            Destroy(gameObject);
        }
    }

    // ===== 攻撃力の設定 =====
    public void SetAttack(int playerAttack)
    {
        attack = playerAttack;
    }
}
