using UnityEngine;
using UnityEngine.UI;
using Characters;

public class Enemy_01 : MonoBehaviour
{
    private Rigidbody2D rb2d;
    private Transform playerTransform; // プレイヤーの位置
    public EnemyStatus enemy;
    public Player player;
    public Slider HpSlider_01;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        enemy = new EnemyStatus("bat", 10, 1, 3, EnemyType.Enemy_01);

        HpSlider_01.value = 5;
    }

    void FixedUpdate()
    {
        if (playerTransform == null)
        {
            Debug.Log("見つかりませんでした０");
            return;
        }
        Vector3 moveDirection = (playerTransform.position - transform.position).normalized;
        rb2d.linearVelocity = moveDirection * enemy.moveSpeed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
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