using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : GameManager
{
    public GameManager GameMNG;

    [SerializeField]
    private float moveSpeed = 5.0f;

    [SerializeField]
    private float jumpPower = 5.0f;

    private Rigidbody2D rigidbody2d;
    private bool isGrounded;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();

        rigidbody2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (rigidbody2d == null)
        {
            return;
        }

        // 移動
        float moveDirection = Input.GetAxis("Horizontal");
        rigidbody2d.velocity = new Vector2(moveDirection * moveSpeed, rigidbody2d.velocity.y);

        // ジャンプ
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rigidbody2d.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
            Debug.Log("Jumping!");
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
}
