using UnityEngine;
using Game;
using System.Collections;

public class BossEnemy : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float attackTimer = 5f;
    [SerializeField] int bulletCount = 3;
    [SerializeField] float bulletSpeed = 20f; // 弾の速度を設定
    public Canvas BossCanvas;
    public BossEnemyInfo BossInfo;
    private Transform player;
    public GameManager gameManager;
    private PlayerController playerController;
    private Collider2D enemyCollider;
    private BoxCollider2D AtkCollider;
    private bool BossFire = false;
    private enum BossState { Normal, Charging, Pausing }
    private BossState currentState = BossState.Normal;
    private float normalSpeed;
    private float chargeSpeed;
    private float MaxWidth = 6f;
    public RectTransform BossHPUI;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // プレイヤーを取得
        gameManager = FindFirstObjectByType<GameManager>();
        playerController = player.GetComponent<PlayerController>(); // プレイヤーのPlayerControllerを取得
        enemyCollider = GetComponent<Collider2D>(); // 自分のColliderを取得
        AtkCollider = GetComponent<BoxCollider2D>();
        AtkCollider.enabled = false;
        BossInfo = new BossEnemyInfo();
        BossInfo.name = "BossBat";
        BossInfo.hp = 150;
        BossInfo.atk = 1;
        BossInfo.spd = 4;
        normalSpeed = BossInfo.spd;
        chargeSpeed = BossInfo.spd * 3;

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
            if (attackTimer <= 0f && BossFire == false)
            {
                BossFire = true;
                StartCoroutine (BossBulletFire());
                attackTimer = 5f;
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

        //ボスHPの減少
        float UI = (float)BossInfo.hp / 150;
        float newWidth = MaxWidth * UI;
        Vector2 hpsize = BossHPUI.sizeDelta;
        hpsize.x = newWidth;
        BossHPUI.sizeDelta = hpsize;
        BossCanvas.transform.rotation = Camera.main.transform.rotation;


    }

    private IEnumerator BossBulletFire()
    {
        Debug.Log("BossBulletFire called"); // デバッグログを追加

        for (int i = 0; i < bulletCount; i++)
        {
            if (bulletPrefab != null)
            {
                GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
                bullet.GetComponent<BossBullet>().SetSpeed(bulletSpeed); // 弾の方向と速度を設定
                yield return new WaitForSeconds(0.1f); // 0.1秒待つ
            }
        }

        BossFire = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            AtkCollider.enabled = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            AtkCollider.enabled = false;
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
                    StartCoroutine(BossEnemyDie());
                }
            }
        }

        else if (other.CompareTag("Player") && playerController.playerInfo.hp <= 0)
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

    private IEnumerator BossEnemyDie()
    {
        if (gameManager != null)
        {
            Debug.Log("GameManagerに転送します");
            gameManager.OnBossEnemyDestroyed();
        }

        yield return new WaitForSeconds(2f);

        Destroy(gameObject);
        Debug.Log("Enemy Destroyed!");
    }
}
