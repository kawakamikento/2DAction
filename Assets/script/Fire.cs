using UnityEngine;

public class Fire : MonoBehaviour
{
    protected float xMin, xMax, yMin, yMax;
    private Vector3 direction;
    private float speed;
    private Collider2D bulletCollider;

    void Start()
    {
        bulletCollider = GetComponent<Collider2D>(); // コライダーの取得

        // カメラの境界を取得
        Camera cam = Camera.main;
        Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, cam.nearClipPlane));

        xMin = bottomLeft.x;
        xMax = topRight.x;
        yMin = bottomLeft.y;
        yMax = topRight.y;

        // 初期位置の Z 座標を 0 に設定
        transform.position = new Vector3(transform.position.x, transform.position.y, -5f);
    }

    public void Initialize(Vector3 dir, float spd)
    {
        direction = dir.normalized; // 方向ベクトルを正規化する
        speed = spd;

        // 方向ベクトルの Z 座標を 0 に設定（Z 軸方向の移動を防ぐため）
        direction.z = 0;

        // プロジェクタイルの向きを設定
        transform.up = direction; // プロジェクタイルの正面方向を設定するので、ここではup方向にdirectionを設定します
        transform.Rotate(0, 0, -90); // 180度回転させて正しい方向を向くようにする
    }

    void Update()
    {
        Vector3 position = transform.position;

        // オブジェクトが画面外に出たかどうかをチェック
        if (position.x < xMin || position.x > xMax || position.y < yMin || position.y > yMax)
        {
            Destroy(gameObject);
        }

        MoveBullet();
    }

    private void MoveBullet()
    {
        // 現在の位置を取得し、Z 座標を 0 に固定
        Vector3 newPosition = transform.position + direction * speed * Time.deltaTime;
        newPosition.z = 0f; // Z 座標を 0 に固定
        transform.position = newPosition;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 衝突したオブジェクトが敵かどうかをチェック
        if (other.CompareTag("Enemy_01"))
        {
            Destroy(gameObject);
            Debug.Log("敵に当たったよ!");
            bulletCollider.enabled = false;
        }

        if (other.CompareTag("Enemy_02"))
        {
            Destroy(gameObject);
            Debug.Log("敵に当たったよ!");
            bulletCollider.enabled = false;
        }

        if (other.CompareTag("Boss"))
        {
            Destroy(gameObject);
            Debug.Log("ボスに当たったよ!");
            bulletCollider.enabled = false;
        }

        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }

    }
}
