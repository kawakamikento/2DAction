using UnityEngine;
using Game;
using System.Collections;

public class BossEnemy : MonoBehaviour
{
    private Transform player; // ?v???C???[?????u
    public BossEnemyInfo BossInfo;
    private PlayerController playerController;
    private Collider2D enemyCollider;

    private enum BossState { Normal, Charging, Pausing }
    private BossState currentState = BossState.Normal;

    private float normalSpeed;
    private float chargeSpeed;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // ?v???C???[?????u??????
        playerController = player.GetComponent<PlayerController>(); // ?v???C???[??PlayerController??????
        enemyCollider = GetComponent<Collider2D>(); // ?R???C?_?[??????
        BossInfo = new BossEnemyInfo();
        BossInfo.name = "BossBat";
        BossInfo.hp = 150;
        BossInfo.atk = 1;
        BossInfo.spd = 4;

        normalSpeed = BossInfo.spd;
        chargeSpeed = BossInfo.spd *3;

        StartCoroutine(BossBehavior());
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            // ?v???C???[?????u?????G?l?~?[?????u?????????x?N?g?????v?Z???AY???????]?p?x????????
            Vector3 direction = (player.position - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, direction);
            float yRotation = targetRotation.eulerAngles.y;

            if (direction.x < 0)
            {
                yRotation += 180f;
            }

            // Y???????]?p?x???v?Z?????????AX????Z???????]?p?x????????????????????
            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

            // ?v???C???[????????????
            float currentSpeed = currentState == BossState.Charging ? chargeSpeed : normalSpeed;
            transform.position = Vector2.MoveTowards(transform.position, player.position, currentSpeed * Time.deltaTime);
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

    void OnTriggerEnter2D(Collider2D other)
    {
        // ?????????I?u?W?F?N?g???e???????????`?F?b?N
        if (other.CompareTag("Bullet"))
        {
            if (playerController != null && playerController.playerInfo != null) // playerController??playerInfo?????????`?F?b?N
            {
                BossInfo.hp -= playerController.playerInfo.atk; // ?v???C???[???U???????g?p????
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
            // Normal state
            currentState = BossState.Normal;
            yield return new WaitForSeconds(4f);

            // Charging state
            currentState = BossState.Charging;
            yield return new WaitForSeconds(2f);

            // Pausing state
            currentState = BossState.Pausing;
            yield return new WaitForSeconds(2f);
        }
    }
}

