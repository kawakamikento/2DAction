using System.Collections;
using UnityEngine;
using Characters;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;

public class PlayerController : MonoBehaviour
{
    private GameManager gameManager;
    [SerializeField] private ItemDisplay itemDisplay;
    private Rigidbody2D rb2D;
    public Animator animator;
    private Player playerStatus;
    private Game_Input gameInput;
    private Vector2 moveInputValue;
    [SerializeField] private GameObject bulletPrefab;
    private bool isJump;

    //アイテム
    public int UseitemId;
    private bool GetItems = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb2D = GetComponent<Rigidbody2D>();
        playerStatus = new Player(10, 1, 10, 5);

        GetMoveInput();
    }

    private void GetMoveInput()
    {
        gameInput = new Game_Input();

        // Move
        gameInput.Player.Move.performed += OnMove;
        gameInput.Player.Move.canceled += OnCancelMove;

        // Jump
        gameInput.Player.Jump.performed += OnJump;

        // Attack
        gameInput.Player.Attack.performed += OnAttack;
        gameInput.Player.Attack.canceled += OnAttack;

        // Dash
        gameInput.Player.Dash.performed += OnDash;
        gameInput.Player.Dash.canceled += OnDashCancel;

        gameInput.Enable();
    }

    private void Oestroy()
    {
        gameInput.Disable();
    }

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>(); //シングルトンパターンに直せ！！
        itemDisplay = FindFirstObjectByType<ItemDisplay>(); // ItemDisplayのインスタンスを取得
    }

    private void FixedUpdate()
    {
        Vector2 moveDirection = new Vector2(moveInputValue.x, rb2D.linearVelocity.y);
        moveDirection = moveDirection * playerStatus.moveSpeed;
        rb2D.linearVelocity = moveDirection;

        if (moveDirection.magnitude <= 0)
        {
            rb2D.linearVelocity = Vector2.zero;
        }

        if (isJump)
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, playerStatus.jumpPower);
            isJump = false;
        }
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInputValue = context.ReadValue<Vector2>();
        animator.SetFloat("Speed", 1, 0.1f, Time.deltaTime);
    }

    private void OnCancelMove(InputAction.CallbackContext context)
    {
        animator.SetFloat("Speed", 0.01f, 0.1f, Time.deltaTime);
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        animator.SetTrigger("Jump");
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        Vector2 fireDirection = moveInputValue != Vector2.zero ? moveInputValue.normalized : Vector2.right;
        float angle = Mathf.Atan2(fireDirection.y, fireDirection.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        Instantiate(bulletPrefab, transform.position, rotation);

        animator.SetTrigger("Attack");
    }

    private void OnDash(InputAction.CallbackContext context)
    {
        playerStatus.moveSpeed *= 1.5f;
    }

    private void OnDashCancel(InputAction.CallbackContext context)
    {
        playerStatus.moveSpeed /= 1.5f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isJump = true;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        //アイテム取得時
        if (other.gameObject.CompareTag("Items"))
        {
            GetItems = true;
            Items itemComponent = other.gameObject.GetComponent<Items>();
            if (itemComponent != null)
            {
                UseitemId = itemComponent.itemId; // アイテムのIDを取得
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
    }

    void PlayerDestroy()
    {
        gameManager.OnPlayerDestroyed(); // ゲームマネージャーにプレイヤーが破壊されたことを通知
        Destroy(gameObject); // プレイヤーを破壊
    }


}
