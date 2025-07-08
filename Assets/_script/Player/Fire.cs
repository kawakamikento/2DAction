using UnityEngine;
using Characters;

public class Fire : MonoBehaviour
{
    [SerializeField] private float shootSpeed = 10f;
    private Rigidbody2D rb2d;
    private int Damage;
    float lifeTime = 10f;
    float spawnTime;

    private void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.linearVelocity = transform.right * shootSpeed;
        spawnTime = Time.time;
    }

    private void Update()
    {

        if (Time.time - spawnTime >= lifeTime)
        {
            Destroy(gameObject);
        }
    }

    public void SetDamage(int damage)
    {
        Damage = damage;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            EnemyStatus enemy = other.gameObject.GetComponent<EnemyStatus>();
            if (enemy != null)
            {
                enemy.TakeDamage(Damage);
            }
        }

        if (other.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
