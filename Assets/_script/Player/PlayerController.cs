using System.Collections;
using UnityEngine;
using Characters;
using Items;
using UnityEngine.InputSystem;
using System.Runtime.InteropServices;
using UnityEngine.Scripting.APIUpdating;

public class PlayerController : MonoBehaviour
{
    private GameManager gameManager;
    private Rigidbody2D rb2D;
    private Animator animator;
    private Player playerStatus;
    private Game_Input gameInput;
    private Vector2 moveInputValue;
    private Vector2 shootInputValue;
    private ItemDisplay itemDisplay;
    [SerializeField] private GameObject bulletPrefab;
    private bool isJump = false;
    [SerializeField] private Transform fireTransform;

    //アイテム
    public int UseitemId;
    private bool GetItems = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb2D = GetComponent<Rigidbody2D>();
        playerStatus = new Player(10, 1, 10, 13);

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
        gameManager.OnPlayerDestroyed();
    }

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>(); //シングルトンパターンに直せ！！
        itemDisplay = FindFirstObjectByType<ItemDisplay>(); // ItemDisplayのインスタンスを取得
    }

    private void Update()
    {
        if (moveInputValue == Vector2.zero)
        {
            animator.SetFloat("Speed", 0.01f, 0.1f, Time.deltaTime);
        }

        else
        {
            animator.SetFloat("Speed", 1, 0.1f, Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        Vector2 moveDirection = new Vector2(moveInputValue.x * playerStatus.moveSpeed, rb2D.linearVelocity.y);

        if (moveInputValue.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (moveInputValue.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }

        if (isJump && gameInput.Player.Jump.ReadValue<float>() > 0)
        {
            moveDirection.y = playerStatus.jumpPower;
            isJump = false;
        }

        rb2D.linearVelocity = moveDirection;

        if (moveInputValue == Vector2.zero)
        {
            rb2D.linearVelocity = new Vector2(0, rb2D.linearVelocity.y);
        }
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
        Vector2 fireDirection = shootInputValue != Vector2.zero ? shootInputValue.normalized : Vector2.right;

        float angle = Mathf.Atan2(fireDirection.y, fireDirection.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        GameObject bullet = Instantiate(bulletPrefab, fireTransform.position, rotation);

        Fire fireScript = bullet.GetComponent<Fire>();
        if (fireScript != null)
        {
            fireScript.SetDamage(playerStatus.Attack);
        }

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

    private void UseItem(InputAction.CallbackContext context)
    {
        if (UseitemId != -1)
        {
            Fire fireScript = GetComponent<Fire>();
            ItemManager.ProcessItem(UseitemId, this, fireScript);
            UseitemId = -1;
            itemDisplay.ItemDestroy();
        }
    }

    public void ProcessHeal(int Heal)
    {
        // Healにアクセス可能
        playerStatus.HP += Heal;
        if (playerStatus.HP > 10)
        {
            playerStatus.HP = 10;
        }

        Debug.Log($"回復! 現在HP: {playerStatus.HP}");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isJump = true;
        }

        
        if (collision.gameObject.CompareTag("Items"))
        {
            GetItems = true;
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
    }
}
