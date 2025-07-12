using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Characters;

public enum BossState
{
    Normal,
    Dash,
    FIre
}

public class BossEnemy : MonoBehaviour, IAttackable
{
    private Rigidbody2D rb2d;
    private GameManager gameManager;
    private Transform playerTransform;
    public EnemyStatus enemyStatus;
    public Player player;
    private BossState currentState;
    private HPSlider slider;

    public int HP => enemyStatus.HP;
    public int Attack => enemyStatus.Attack;

    [SerializeField] GameObject bulletPrefab;
    [SerializeField] int bulletCount = 3;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        slider = GetComponentInChildren<HPSlider>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        gameManager = FindFirstObjectByType<GameManager>();
        enemyStatus = new EnemyStatus("Boss", 10, 3, 5, EnemyType.Boss);
        AudioManager.Instance.SEPlay("BossEnemy");
        slider.SetHpSlider(enemyStatus);
    }

    void FixedUpdate()
    {
        if (playerTransform == null) return;

        Vector2 moveDirection = (playerTransform.position - transform.position).normalized;
        rb2d.linearVelocity = moveDirection * enemyStatus.moveSpeed;

        if (moveDirection.x < 0 && transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z); // 左を向く
        }
        else if (moveDirection.x > 0 && transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, transform.localScale.z); // 右を向く
        }
    }

    private void OnDestroy()
    {
        gameManager.OnBossEnemyDestroyed();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            var bulletDamage = collision.gameObject.GetComponent<IAttackable>();
            enemyStatus.TakeDamage(bulletDamage.Attack);
            slider.UpdateHP();

            if (enemyStatus.IsDead)
            {
                EnemySpawner.spawnedEnemies.Remove(gameObject);
                Destroy(gameObject);
            }
        }
    }

    public void SetTarget(Transform target)
    {
        playerTransform = target;
    }
}
