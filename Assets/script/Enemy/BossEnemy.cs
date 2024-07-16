using UnityEngine;
using Game;
using System.Collections;

public class BossEnemy : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float attackInterval = 5f;
    [SerializeField] int bulletCount = 3;
    [SerializeField] float bulletSpeed = 15f; // 弾の速度を設定
    public BossEnemyInfo BossInfo;
    private Transform player;
    private PlayerController playerController;
    private Collider2D enemyCollider;
    private enum BossState { Normal, Charging, Pausing }
    private BossState currentState = BossState.Normal;
    private float normalSpeed;
    private float chargeSpeed;
    private float attackTimer;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // プレイヤーを取得
        playerController = player.GetComponent<PlayerController>(); // プレイヤーのPlayerControllerを取得
        enemyCollider = GetComponent<Collider2D>(); // 自分のColliderを取得
        BossInfo = new BossEnemyInfo();
        BossInfo.name = "BossBat";
        BossInfo.hp = 150;
        BossInfo.atk = 1;
        BossInfo.spd = 4;
        normalSpeed = BossInfo.spd;
        chargeSpeed = BossInfo.spd * 3;
        attackTimer = attackInterval;

        StartCoroutine(BossBehavior());
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, direction);
            float yRotation = targetRotation.eulerAngles.y;

            if (direction.x < 0)
            {
                yRotation += 180f;
            }

            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

            float currentSpeed = currentState == BossState.Charging ? chargeSpeed : normalSpeed;
            transform.position = Vector2.MoveTowards(transform.position, player.position, currentSpeed * Time.deltaTime);

            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                BossBulletFire();
                attackTimer = attackInterval;
            }
        }

        if (BossInfo.hp <= 0)
        {
            Destroy(gameObject);
            Debug.Log("Enemy Destroyed!");
        }

        if (player == null)
        {
            return;
        }
    }

    void BossBulletFire()
    {
        if (bulletPrefab != null)
        {
            Debug.Log("BossBulletFire called"); // デバッグログを追加

            for (int i = 0; i < bulletCount; i++)
            {
                Vector3 direction = (player.position - transform.position).normalized;
                GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
                bullet.GetComponent<BossBullet>().SetDirection(direction, bulletSpeed); // 弾の方向と速度を設定
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            if (playerController != null && playerController.playerInfo != null)
            {
                BossInfo.hp -= playerController.playerInfo.atk;
                Debug.Log("BOSS HP: " + BossInfo.hp);
                if (BossInfo.hp <= 0)
                {
                    Destroy(gameObject);
                    Debug.Log("Enemy Destroyed!");
                }
            }
        }

        if (other.CompareTag("Player") && playerController.playerInfo.hp <= 0)
        {
            enemyCollider.enabled = false;
        }
    }

    private IEnumerator BossBehavior()
    {
        while (true)
        {
            currentState = BossState.Normal;
            yield return new WaitForSeconds(4f);

            currentState = BossState.Charging;
            yield return new WaitForSeconds(2f);

            currentState = BossState.Pausing;
            yield return new WaitForSeconds(2f);
        }
    }
}
