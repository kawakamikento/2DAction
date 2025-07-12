using UnityEngine;
using Characters;
using Items;
using UnityEngine.InputSystem;
using System.Linq;

public class PlayerController : MonoBehaviour, IAttackable
{
    private GameManager gameManager;
    private Rigidbody2D rb2D;
    private Animator animator;
    private Player playerStatus;
    private Game_Input gameInput;
    private Vector2 moveInputValue;
    private Vector2 shootInputValue;
    private ItemDisplay itemDisplay;
    public GameObject bulletPrefab;
    private bool isJump = false;
    private bool isFlip = false;
    [SerializeField] private Transform fireTransform;
    [SerializeField] private PlayerHpSlider slider;
    private float startDamageTime;
    private float invincibilityTime = 2f;

    //アイテム
    public int UseitemId;
    private bool GetItems = false;
    public int Attack => playerStatus.Attack;
    private bool isDamage = false;
    public bool isAutoShooting;
    public float autoShotEndTime = 0f;
    public float autoTime = 0f;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb2D = GetComponent<Rigidbody2D>();
        playerStatus = new Player(10, 1, 10, 13);
        slider.SetHpSlider(playerStatus);
        startDamageTime = Time.time;

        GetMoveInput();
    }

    private void GetMoveInput()
    {
        gameInput = new Game_Input();

        // Move
        gameInput.Player.Move.performed += OnMove;
        gameInput.Player.Move.canceled += OnCancelMove;

        gameInput.Player.ShootDirection.performed += ctx => shootInputValue = ctx.ReadValue<Vector2>();
        gameInput.Player.ShootDirection.canceled += ctx => shootInputValue = Vector2.zero;

        // Jump
        gameInput.Player.Jump.performed += OnJump;

        // Attack
        gameInput.Player.Attack.performed += OnAttack;

        // Dash
        gameInput.Player.Dash.performed += OnDash;
        gameInput.Player.Dash.canceled += OnDashCancel;

        gameInput.Player.Item.performed += UseItem;

        gameInput.Enable();
    }

    private void OnDestroy()
    {
        gameInput.Disable();
    }

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>(); //シングルトンパターンに直せ！！
        itemDisplay = FindFirstObjectByType<ItemDisplay>(); // ItemDisplayのインスタンスを取得
    }

    private void Update()
    {
        if (isDamage && Time.time - startDamageTime >= invincibilityTime)
        {
            isDamage = false;
            gameObject.layer = LayerMask.NameToLayer("Player");
            startDamageTime = Time.time;
        }

        if (isAutoShooting && Time.time >= autoShotEndTime)
        {
            isAutoShooting = false;
            Debug.Log("AutoShot 終了");
        }

        if (moveInputValue == Vector2.zero)
        {
            animator.SetFloat("Speed", 0.01f, 0.1f, Time.deltaTime);
        }

        else
        {
            animator.SetFloat("Speed", 1, 0.1f, Time.deltaTime);
        }
    }

    void FixedUpdate()
    {
        Vector2 moveDirection = rb2D.linearVelocity;
        moveDirection.x = moveInputValue.x * playerStatus.moveSpeed;

        // 向きの反転
        if (moveInputValue.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            isFlip = true;
        }
        else if (moveInputValue.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
            isFlip = false;
        }

        // ジャンプ処理
        if (isJump && gameInput.Player.Jump.ReadValue<float>() > 0)
        {
            moveDirection.y = playerStatus.jumpPower;
            isJump = false;
        }

        rb2D.linearVelocity = moveDirection;
    }




    private void OnMove(InputAction.CallbackContext context)
    {
        moveInputValue = context.ReadValue<Vector2>();

    }

    private void OnCancelMove(InputAction.CallbackContext context)
    {
        moveInputValue = Vector2.zero;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (isJump)
        {
            animator.SetTrigger("Jump");
        }
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (isAutoShooting)
        {
            GameObject AutoBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Fire firescript = AutoBullet.GetComponent<Fire>();
            firescript.SetAttack(playerStatus.Attack);
            firescript.ProcessAutoShot(autoTime);
        }
        else
        {
            Vector2 fireDirection;

            if (shootInputValue != Vector2.zero)
            {
                fireDirection = shootInputValue.normalized;
            }
            else
            {
                fireDirection = isFlip ? Vector2.left : Vector2.right;
            }

            float angle = Mathf.Atan2(fireDirection.y, fireDirection.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            GameObject bullet = Instantiate(bulletPrefab, fireTransform.position, rotation);
            Fire firescript = bullet.GetComponent<Fire>();
            firescript.SetAttack(playerStatus.Attack);

        }

        animator.SetTrigger("Attack");
    }


    private void OnDash(InputAction.CallbackContext context)
    {
        playerStatus.ChangeDashSpeed(1.5f);
    }

    private void OnDashCancel(InputAction.CallbackContext context)
    {
        playerStatus.ChangeNormalSpeed(1.5f);
    }

    private void UseItem(InputAction.CallbackContext context)
    {
        if (UseitemId != -1)
        {
            ItemManager.ProcessItem(UseitemId, this);
            UseitemId = -1;
            itemDisplay.ItemDestroy();
        }
    }

    public void ProcessHeal(int Heal)
    {
        playerStatus.HealPlayer(Heal);
        slider.UpdateHP();
        Debug.Log($"回復! 現在HP: {playerStatus.HP}");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        string tag = collision.gameObject.tag;

        if (tag == "Ground")
        {
            isJump = true;
        }


        if (tag == "Items")
        {
            GetItems = true;
            AudioManager.Instance.SEPlay("GetItem");
            ReturnItemID returnItemScript = collision.gameObject.GetComponent<ReturnItemID>();
            if (returnItemScript != null)
            {
                UseitemId = returnItemScript.ItemID;
                if (itemDisplay != null)
                {
                    itemDisplay.ItemSet(UseitemId);
                }
                Debug.Log("Itemid:" + UseitemId);
                Debug.Log("GetItems flag set to true");
            }
            else
            {
                Debug.LogError("Items component not found on collided object!");
            }
        }

        if (tag == "Enemy" || tag == "Boss")
        {
            if (!isDamage)
            {
                isDamage = true;
                AudioManager.Instance.SEPlay("Damage");
                gameObject.layer = LayerMask.NameToLayer("PlayerDamage");
                var enemyStatus = collision.gameObject.GetComponent<IAttackable>();
                playerStatus.TakeDamage(enemyStatus.Attack);
                slider.UpdateHP();
                Debug.Log($"残りHP:{playerStatus.HP}");
            }

            if (playerStatus.IsDead)
            {
                Destroy(gameObject);
                gameManager.OnPlayerDestroyed();
            }
        }
    }
}
