using UnityEngine;
using UnityEngine.UI;
using Characters;

public class Enemy_02 : MonoBehaviour
{
    private Rigidbody2D rb2d;
    private Transform playerTransform;
    public EnemyStatus enemy;
    public Player player;

    public Slider HpSlider_02;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        enemy = new EnemyStatus("bat", 8, 2, 4, EnemyType.Enemy_02);

        HpSlider_02.value = 3;
    }

    void FixedUpdate()
    {
        if (player == null)
        {
            Debug.Log("見つかりませんでした");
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
