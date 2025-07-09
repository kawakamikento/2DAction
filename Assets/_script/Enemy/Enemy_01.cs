using UnityEngine;
using UnityEngine.UI;
using Characters;
using System.Linq;

public class Enemy_01 : MonoBehaviour
{
    private Rigidbody2D rb2d;
    public Transform playerTransform; // プレイヤーの位置
    public EnemyStatus enemy;
    public Player player;
    public Slider HpSlider_01;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        enemy = new EnemyStatus("bat", 10, 1, 3, EnemyType.Enemy_01);
    }

    void FixedUpdate()
    {
        if (playerTransform == null)
        {
            Debug.Log("見つかりませんでした");
            return;
        }
        Vector3 moveDirection = (playerTransform.position - transform.position).normalized;    
        rb2d.linearVelocity = moveDirection * enemy.moveSpeed;
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            PlayerController player = FindObjectsByType<PlayerController>(FindObjectsSortMode.None).FirstOrDefault();
            enemy.TakeDamage(player.Attack);
            Debug.Log($"残りHP:{enemy.HP}");

            if (enemy.IsDead)
            {
                Destroy(gameObject);
            }
        }
    }
}