using UnityEngine;

public class BossBullet : MonoBehaviour
{
    private float xMin, xMax, yMin, yMax;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // カメラの境界を取得
        Camera cam = Camera.main;
        Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, cam.nearClipPlane));

        xMin = bottomLeft.x;
        xMax = topRight.x;
        yMin = bottomLeft.y;
        yMax = topRight.y;
    }

    void Update()
    {
        Vector3 position = transform.position;

        // オブジェクトが画面外に出たかどうかをチェック
        if (position.x < xMin || position.x > xMax || position.y < yMin || position.y > yMax)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController playerController = other.GetComponent<PlayerController>();

            if (playerController != null && playerController.playerInfo != null)
            {
                playerController.playerInfo.hp -= 10; // プレイヤーのHPを減らす量
                Debug.Log("Player HP: " + playerController.playerInfo.hp);
                Destroy(gameObject); // 弾を消滅させる
            }
        }
        else if (other.CompareTag("Ground"))
        {
            Destroy(gameObject); // 地面に当たったら弾を消滅させる
        }
    }

    public void SetDirection(Vector2 direction, float speed)
    {
        rb.velocity = direction * speed; // 弾の速度を設定
    }
}
