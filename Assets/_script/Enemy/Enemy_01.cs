using UnityEngine;
using UnityEngine.UI;
using Characters;

public class Enemy_01 : MonoBehaviour,IAttackable
{
    private Rigidbody2D rb2d;
    public Transform playerTransform; // プレイヤーの位置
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
        enemyStatus = new EnemyStatus("bat", 10, 1, 3, EnemyType.Enemy_01);
        slider.SetHpSlider(enemyStatus);
    }

    void FixedUpdate()
    {
        if (playerTransform == null) return;

        Vector3 moveDirection = (playerTransform.position - transform.position).normalized;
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


    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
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
}