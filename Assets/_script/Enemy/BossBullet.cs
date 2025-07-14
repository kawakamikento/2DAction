using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

public class BossBullet : MonoBehaviour, IAttackable
{
    private Vector2 targetPosition;
    private Rigidbody2D rb;
    private float shootSpeed = 10f;
    public int Attack => attack;
    private int attack;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Vector2 moveDirection = (targetPosition - (Vector2)transform.position).normalized;
        rb.linearVelocity = moveDirection * shootSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }

    public void SetTarget(Transform player)
    {
        targetPosition = player.position;
    }

    public void SetAttack(int enemyAttack)
    {
        attack = enemyAttack;
    }
}
