using UnityEngine;
using UnityEngine.UI;
using Characters;
using System.Linq;

public class Enemy_02 : MonoBehaviour
{
    private Rigidbody2D rb2d;
    public Transform playerTransform;
    public EnemyStatus enemy;
    public Player player;

    public Slider HpSlider_02;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        enemy = new EnemyStatus("Dog", 8, 2, 4, EnemyType.Enemy_02);

        HpSlider_02.value = 3;
    }

    void FixedUpdate()
    {
        if (playerTransform == null) return;

        Vector2 velocity = rb2d.linearVelocity;
        float directionX = Mathf.Sign(playerTransform.position.x - transform.position.x);

        velocity.x = directionX * enemy.moveSpeed;
        rb2d.linearVelocity = velocity;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            PlayerController player = FindObjectsByType<PlayerController>(FindObjectsSortMode.None).FirstOrDefault();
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
