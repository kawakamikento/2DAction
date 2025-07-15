using System.Collections;
using UnityEngine;
using Characters;

public enum BossState
{
    Normal,
    Dash,
    Fire
}

public class BossEnemy : MonoBehaviour, IAttackable
{
    // ===== プロパティ =====
    [Header("ステータス")]
    public int HP => enemyStatus.HP;
    public int Attack => enemyStatus.Attack;
    
    // ===== 外部参照 =====
    [Header("攻撃設定")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform fireTransfrom;
    
    // ===== ステート管理 =====
    [Header("ステートタイミング")]
    private float normalStateTime = 5f;
    private float dashStateTime = 3f;
    private float fireInterval = 0.5f;
    private int bulletCount = 6;
    private bool isDash;

    // ===== 内部変数 =====
    private Rigidbody2D rb2d;
    private GameManager gameManager;
    private Transform playerTransform;
    public EnemyStatus enemyStatus;
    public Player player;
    private HPSlider slider;

    // ===== 初期化処理 =====
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        slider = GetComponentInChildren<HPSlider>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        gameManager = FindFirstObjectByType<GameManager>();
        enemyStatus = new EnemyStatus("Boss", 85, 3, 3, EnemyType.Boss);
        SetBossState(BossState.Normal);
        AudioManager.Instance.SEPlay("BossEnemy");
        slider.SetHpSlider(enemyStatus);
    }

    // ===== 移動処理 =====
    void FixedUpdate()
    {
        if (playerTransform == null) return;

        Vector2 moveDirection = (playerTransform.position - transform.position).normalized;
        UpdateFacing(moveDirection);
        rb2d.linearVelocity = moveDirection * enemyStatus.moveSpeed;
    }

    private void UpdateFacing(Vector2 moveDirection)
    {
        float x = Mathf.Abs(transform.localScale.x);
        if (moveDirection.x < 0) x = -x;
        transform.localScale = new Vector3(x, transform.localScale.y, transform.localScale.z);
    }

    // ===== ステート管理 =====
    private void SetBossState(BossState bossState)
    {
        StartCoroutine(bossState switch
        {
            BossState.Normal => NormalState(),
            BossState.Dash => DashState(),
            BossState.Fire => FireState(),
            _ => NormalState()
        });
    }

    // ===== 各ステートの処理 =====
    private IEnumerator NormalState()
    {
        yield return new WaitForSeconds(normalStateTime);
        SetBossState(BossState.Dash);
    }

    private IEnumerator DashState()
    {
        if (isDash) yield break;
        
        isDash = true;
        enemyStatus.ChangeDashSpeed(2f);
        yield return new WaitForSeconds(dashStateTime);
        enemyStatus.ChangeNormalSpeed(2f);
        isDash = false;
        SetBossState(BossState.Fire);
    }

    private IEnumerator FireState()
    {
        enemyStatus.ChangeFireSpeed();
        
        for (int i = 0; i < bulletCount; i++)
        {
            yield return new WaitForSeconds(fireInterval);
            FireBullet();
        }
        
        yield return new WaitForSeconds(fireInterval);
        enemyStatus.ChangeDefaultSpeed();
        SetBossState(BossState.Normal);
    }

    private void FireBullet()
    {
        GameObject bullet = Instantiate(bulletPrefab, fireTransfrom.position, Quaternion.identity);
        BossBullet bossBulletScript = bullet.GetComponent<BossBullet>();
        bossBulletScript.SetTarget(playerTransform);
        bossBulletScript.SetAttack(enemyStatus.Attack);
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
            gameManager.OnBossEnemyDestroyed();
            Destroy(gameObject);
        }
    }
}