using UnityEngine;
using UnityEngine.UI;
using Characters;

public class Enemy_02 : MonoBehaviour, IAttackable
{
    private Rigidbody2D rb2d;
    public Transform playerTransform;
    public EnemyStatus enemyStatus;
    public Player player;
    private HPSlider slider;

    public int HP => enemyStatus.HP;
    public int Attack => enemyStatus.Attack;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        slider = GetComponentInChildren<HPSlider>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        enemyStatus = new EnemyStatus("Dog", 8, 2, 4, EnemyType.Enemy_02);
        slider.SetHpSlider(enemyStatus);
    }

    void FixedUpdate()
    {
        if (playerTransform == null) return;

        Vector2 moveDirection = rb2d.linearVelocity;
        float directionX = Mathf.Sign(playerTransform.position.x - transform.position.x);

        moveDirection.x = directionX * enemyStatus.moveSpeed;
        rb2d.linearVelocity = moveDirection;

        if (moveDirection.x < 0 && transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z); // 左を向く
        }
        else if (moveDirection.x > 0 && transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, transform.localScale.z); // 右を向く
        }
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
