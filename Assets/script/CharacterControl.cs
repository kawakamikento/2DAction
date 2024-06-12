using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float jumpPower = 10.0f;
    private GameManager gameManager;
    private Rigidbody2D rigidbody2d;
    private bool isGrounded;
    public Animator animator;
    public Character characterInfo; // パブリックに変更

    private void Awake()
    {
        TryGetComponent(out animator);
    }

    // Start is called before the first frame update
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        gameManager = FindFirstObjectByType<GameManager>();
        characterInfo = new Character(); // インスタンスを作成
        characterInfo.name = "Player";
        characterInfo.hp = 10;
        characterInfo.atk = 1;
        characterInfo.spd = 5;
    }

    // Update is called once per frame
    void Update()
    {
        if (rigidbody2d == null)
        {
            return;
        }

        // 移動
        var horizontal = Input.GetAxis("Horizontal");
        var velocity = new Vector2(horizontal , 0).normalized;
        var speed = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.A)) ? 1 : 1;

        rigidbody2d.velocity = new Vector2(velocity.x * characterInfo.spd * speed, rigidbody2d.velocity.y);

        // ジャンプ
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rigidbody2d.velocity = new Vector2(rigidbody2d.velocity.x, jumpPower); // y方向にジャンプパワーを与える
            Debug.Log("Jumping!");
        }


        // プレイヤーの位置が画面外に行ったら消滅させる
        if (!IsVisible())
        {
            Destroy(gameObject);
            gameManager.OnPlayerDestroyed();
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.rotation = Quaternion.Euler(0, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg, 0);
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.rotation = Quaternion.Euler(0, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg, 0);
        }


        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontal)* speed);
        }

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            Debug.Log("Grounded!");
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            Debug.Log("Not Grounded!");
        }
    }

    bool IsVisible()
    {
        // プレイヤーの位置が画面内にあるかどうかをチェックする
        Vector3 playerViewportPosition = Camera.main.WorldToViewportPoint(transform.position);
        return playerViewportPosition.x > 0 && playerViewportPosition.x < 1 && playerViewportPosition.y > 0 && playerViewportPosition.y < 1;
    }
}
