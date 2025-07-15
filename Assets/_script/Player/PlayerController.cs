using UnityEngine;
using Characters;
using Items;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour, IAttackable
{
    // ===== ステータス・攻撃関連 =====
    [Header("弾のプレハブ")]
    public GameObject bulletPrefab;
    [Header("発射位置")]
    [SerializeField] private Transform fireTransform;
    [Header("HPスライダー")]
    [SerializeField] private PlayerHpSlider slider;

    // ===== 入力・アニメーション・内部状態 =====
    private Rigidbody2D rb2D;
    private Animator animator;
    private Player playerStatus;
    private Game_Input gameInput;
    private Vector2 moveInputValue;
    private Vector2 shootInputValue;
    private ItemDisplay itemDisplay;
    private bool isJump = false;
    private bool isFlip = false;
    private bool isDamage = false;

    // ===== 無敵時間管理 =====
    private float startDamageTime;
    private float invincibilityTime = 2f;

    // ===== アイテム管理 =====
    public int UseitemId;
    public bool isAutoShooting;
    public float autoShotEndTime = 0f;
    public float autoTime = 0f;

    // ===== 攻撃プロパティ =====
    public int Attack => playerStatus.Attack;

    // ===== 初期化処理 =====
    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb2D = GetComponent<Rigidbody2D>();
        playerStatus = new Player(10, 1, 6, 13);
        slider.SetHpSlider(playerStatus);
        startDamageTime = Time.time;

        GetMoveInput();
    }

    // ===== 入力登録 =====
    private void GetMoveInput()
    {
        gameInput = new Game_Input();

        gameInput.Player.Move.performed += OnMove;
        gameInput.Player.Move.canceled += OnCancelMove;
        gameInput.Player.ShootDirection.performed += ctx => shootInputValue = ctx.ReadValue<Vector2>();
        gameInput.Player.ShootDirection.canceled += ctx => shootInputValue = Vector2.zero;
        gameInput.Player.Jump.performed += OnJump;
        gameInput.Player.Attack.performed += OnAttack;
        gameInput.Player.Dash.performed += OnDash;
        gameInput.Player.Dash.canceled += OnDashCancel;
        gameInput.Player.Item.performed += UseItem;

        gameInput.Enable();
    }

    // ===== 終了処理 =====
    private void OnDestroy()
    {
        gameInput.Disable();
    }

    // ===== Start処理 =====
    void Start()
    {
        itemDisplay = FindFirstObjectByType<ItemDisplay>();
    }

    // ===== 更新処理 =====
    private void Update()
    {
        // 画面外チェック
        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);
        if (viewPos.x < 0 || viewPos.x > 1 || viewPos.y < 0 || viewPos.y > 1)
        {
            GameManager.Instance.OnPlayerDestroyed();
            Destroy(gameObject);
        }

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

        animator.SetFloat("Speed", moveInputValue == Vector2.zero ? 0.01f : 1, 0.1f, Time.deltaTime);
    }

    // ===== 移動処理 =====
    void FixedUpdate()
    {
        Vector2 moveDirection = rb2D.linearVelocity;
        moveDirection.x = moveInputValue.x * playerStatus.moveSpeed;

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

        if (isJump && gameInput.Player.Jump.ReadValue<float>() > 0)
        {
            moveDirection.y = playerStatus.jumpPower;
            isJump = false;
        }

        rb2D.linearVelocity = moveDirection;
    }

    // ===== 入力イベント =====
    private void OnMove(InputAction.CallbackContext context) => moveInputValue = context.ReadValue<Vector2>();
    private void OnCancelMove(InputAction.CallbackContext context) => moveInputValue = Vector2.zero;

    private void OnJump(InputAction.CallbackContext context)
    {
        if (isJump) animator.SetTrigger("Jump");
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (isAutoShooting)
        {
            GameObject autoBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Fire firescript = autoBullet.GetComponent<Fire>();
            firescript.SetAttack(playerStatus.Attack);
            firescript.ProcessAutoShot(autoTime);
        }
        else
        {
            Vector2 fireDirection = shootInputValue != Vector2.zero ? shootInputValue.normalized : (isFlip ? Vector2.left : Vector2.right);
            float angle = Mathf.Atan2(fireDirection.y, fireDirection.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            GameObject bullet = Instantiate(bulletPrefab, fireTransform.position, rotation);
            Fire firescript = bullet.GetComponent<Fire>();
            firescript.SetAttack(playerStatus.Attack);
        }

        animator.SetTrigger("Attack");
    }

    private void OnDash(InputAction.CallbackContext context) => playerStatus.ChangeDashSpeed(1.5f);
    private void OnDashCancel(InputAction.CallbackContext context) => playerStatus.ChangeNormalSpeed(1.5f);

    private void UseItem(InputAction.CallbackContext context)
    {
        if (UseitemId != -1)
        {
            ItemManager.ProcessItem(UseitemId, this);
            UseitemId = -1;
            itemDisplay.ItemDestroy();
        }
    }

    // ===== 回復処理 =====
    public void ProcessHeal(int Heal)
    {
        playerStatus.HealPlayer(Heal);
        slider.UpdateHP();
        Debug.Log($"回復! 現在HP: {playerStatus.HP}");
    }

    // ===== 衝突処理 =====
    void OnCollisionEnter2D(Collision2D collision)
    {
        string tag = collision.gameObject.tag;

        if (tag == "Ground")
        {
            isJump = true;
        }

        if (tag == "Items")
        {
            AudioManager.Instance.SEPlay("GetItem");
            ReturnItemID returnItemScript = collision.gameObject.GetComponent<ReturnItemID>();
            if (returnItemScript != null)
            {
                UseitemId = returnItemScript.ItemID;
                itemDisplay?.ItemSet(UseitemId);
                Debug.Log($"ItemID => {UseitemId}");
            }
            else
            {
                Debug.LogError("存在していないアイテムです！ ItemManagerを確認してください!");
            }
        }

        if (tag == "Enemy" || tag == "Boss" || tag == "BossBullet")
        {
            if (!isDamage)
            {
                isDamage = true;
                AudioManager.Instance.SEPlay("Damage");
                StartCoroutine(InvisiblePlayer());
                var enemyStatus = collision.gameObject.GetComponent<IAttackable>();
                playerStatus.TakeDamage(enemyStatus.Attack);
                slider.UpdateHP();
                Debug.Log($"Player残りHP:{playerStatus.HP}");
            }

            if (playerStatus.IsDead)
            {
                GameManager.Instance.OnPlayerDestroyed();
                Destroy(gameObject);
            }
        }
    }

    // ===== 無敵切替処理 =====
    private IEnumerator InvisiblePlayer()
    {
        yield return new WaitForFixedUpdate();
        gameObject.layer = LayerMask.NameToLayer("PlayerDamage");
    }
}
