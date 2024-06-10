using UnityEngine;

public class Fire : GameManager
{
    private Vector3 direction;
    private float speed;

    protected override void Start()
    {
        base.Start();

        // 初期位置の Z 座標を 0 に設定
        transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
    }

    public void Initialize(Vector3 dir, float spd)
    {
        direction = dir;
        speed = spd;

        // 方向ベクトルの Z 座標を 0 に設定（Z 軸方向の移動を防ぐため）
        direction.z = 0;
    }

    protected override void Update()
    {
        base.Update();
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
        if (other.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            Debug.Log("Enemy hit!");
        }
    }
}
