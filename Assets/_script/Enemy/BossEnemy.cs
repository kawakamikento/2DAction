using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Characters;

public enum BossState
{
    Normal,
    Charging,
    Pausing
}
public class BossEnemy : MonoBehaviour
{
    private Rigidbody2D rb2d;
    private GameManager gameManager;
    private Transform playerTransform;
    public EnemyStatus enemy;
    public Player player;
    private BossState currentState;
    //遠距離
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] int bulletCount = 3;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform; // プレイヤーを取得
        gameManager = FindFirstObjectByType<GameManager>();

        enemy = new EnemyStatus("Boss", 100, 3, 3, EnemyType.Boss);
    }

    void Update()
    {
        if (player == null) return;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector3 moveDirection = (playerTransform.position - transform.position).normalized;
        float speed = currentState == BossState.Charging ? enemy.moveSpeed * 1.5f : enemy.moveSpeed;
        rb2d.linearVelocity = moveDirection * speed;
    }

    private void OnDestroy()
    {
        gameManager.OnBossEnemyDestroyed();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            enemy.TakeDamage(player.Attack);

            if (enemy.IsDead)
            {
                Destroy(gameObject);
            }
        }
    }

    public void SetTarget(Transform target)
    {
        playerTransform = target;
    }
}
