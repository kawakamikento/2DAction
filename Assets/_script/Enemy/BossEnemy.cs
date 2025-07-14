using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Characters;
using System;

public enum BossState
{
    Normal,
    Dash,
    Fire
}

public class BossEnemy : MonoBehaviour, IAttackable
{
    private Rigidbody2D rb2d;
    private GameManager gameManager;
    private Transform playerTransform;
    public EnemyStatus enemyStatus;
    public Player player;
    private HPSlider slider;
    private float normalStateTime = 5f;
    private float dashStateTime = 3f;
    private float fireInterval = 0.5f;
    private bool isDash;

    public int HP => enemyStatus.HP;
    public int Attack => enemyStatus.Attack;

    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform fireTransfrom;
    private int bulletCount = 6;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        slider = GetComponentInChildren<HPSlider>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        gameManager = FindFirstObjectByType<GameManager>();
        enemyStatus = new EnemyStatus("Boss", 85, 3, 3, EnemyType.Boss);
        SetBossState(BossState.Normal);
        AudioManager.Instance.SEPlay("BossEnemy");
        slider.SetHpSlider(enemyStatus);
    }

    void FixedUpdate()
    {
        if (playerTransform == null) return;

        Vector2 moveDirection = (playerTransform.position - transform.position).normalized;

        float x = Mathf.Abs(transform.localScale.x);
        if (moveDirection.x < 0)
            x = -x;
        transform.localScale = new Vector3(x, transform.localScale.y, transform.localScale.z);

        rb2d.linearVelocity = moveDirection * enemyStatus.moveSpeed;
    }

    private void SetBossState(BossState bossState)
    {
        switch (bossState)
        {
            case BossState.Normal:
                StartCoroutine(NormalState());
                break;
            case BossState.Dash:
                if (!isDash)
                    StartCoroutine(DashState());
                break;
            case BossState.Fire:
                StartCoroutine(FireState());
                break;
        }
    }

    private IEnumerator NormalState()
    {
        yield return new WaitForSeconds(normalStateTime);
        SetBossState(BossState.Dash);
    }

    private IEnumerator DashState()
    {
        isDash = true;
        enemyStatus.ChangeDashSpeed(2f);
        yield return new WaitForSeconds(dashStateTime);
        enemyStatus.ChangeNormalSpeed(2f);
        isDash = false;
        SetBossState(BossState.Fire);
    }

    private IEnumerator FireState()
    {
        enemyStatus.ChangeFireSpeed();
        for (int i = 0; i < bulletCount; i++)
        {
            yield return new WaitForSeconds(fireInterval);
            GameObject bullet = Instantiate(bulletPrefab, fireTransfrom.position, Quaternion.identity);
            BossBullet bossBulletScript = bullet.GetComponent<BossBullet>();
            bossBulletScript.SetTarget(playerTransform);
            bossBulletScript.SetAttack(enemyStatus.Attack);
        }
        yield return new WaitForSeconds(fireInterval);
        enemyStatus.ChangeDefaultSpeed();
        SetBossState(BossState.Normal);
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
                gameManager.OnBossEnemyDestroyed();
                Destroy(gameObject);
            }
        }
    }

}
