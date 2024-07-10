using System.Collections;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab; // 発射する物体Bのプレハブ
    [SerializeField] float projectileSpeed = 20f; // 物体Bの速度
    [SerializeField] float fireRate = 0.07f; // 発射の間隔
    private float homingDuratin = 5f;
    private bool isFiring = false; // 発射中かどうかのフラグ
    private bool isHoming = false;
    private Vector2 shootingDirection = Vector2.right; // デフォルトの発射方向は右
    private Vector3 shootingPositionOffset = Vector3.zero; // 射撃位置のオフセット

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (!isFiring)
            {
                StartFiring();
                Debug.Log("Fire");
            }
        }

        if (Input.GetKeyUp(KeyCode.F))
        {
            if (isFiring)
            {
                StopFiring();
                Debug.Log("Stop");
            }
        }

        if (isFiring)
        {
            bool right = Input.GetKey(KeyCode.RightArrow);
            bool left = Input.GetKey(KeyCode.LeftArrow);
            bool up = Input.GetKey(KeyCode.UpArrow);
            bool down = Input.GetKey(KeyCode.DownArrow);

            if (right && up)
            {
                shootingDirection = new Vector2(2, 1).normalized;
                shootingPositionOffset = Vector3.zero; //右上
                Debug.Log("右上に射撃");
            }

            else if (left && up)
            {
                shootingDirection = new Vector2(-2, 1).normalized;
                shootingPositionOffset = Vector3.zero; //左上
                Debug.Log("左上に射撃");
            }

            else if (down && left)
            {
                shootingDirection = Vector2.left;
                shootingPositionOffset = new Vector3(0, -1, 0); //下（前方向）
                Debug.Log("少し下に射撃");
            }

            else if (down && right)
            {
                shootingPositionOffset = new Vector3(0, -1, 0); //下（前方向）
                Debug.Log("少し下に射撃");
            }

            else if (right)
            {
                shootingDirection = Vector2.right;
                shootingPositionOffset = Vector3.zero; //右
                Debug.Log("右に射撃");
            }

            else if (left)
            {
                shootingDirection = Vector2.left;
                shootingPositionOffset = Vector3.zero; //左
                Debug.Log("左に射撃");
            }

            else if (up)
            {
                shootingDirection = Vector2.up;
                shootingPositionOffset = Vector3.zero; //上
                Debug.Log("上に射撃");
            }

            else if (down)
            {
                shootingPositionOffset = new Vector3(0, -1, 0); //下（前方向）
                Debug.Log("少し下に射撃");
            }

            /*else if (down && player. == false)
            {
                shootingDirection = Vector2.down;
                shootingPositionOffset = Vector3.zero;
                Debug.Log("下に射撃");
            }*/
        }
    }

    void StartFiring()
    {
        if (!isFiring)
        {
            isFiring = true;
            StartCoroutine(FireContinuously());
        }
    }

    void StopFiring()
    {
        isFiring = false;
    }

    IEnumerator FireContinuously()
    {
        while (isFiring)
        {
            ShootProjectile();
            yield return new WaitForSeconds(fireRate); // 発射までの間隔は fireRate を参考にする
        }
    }

    void ShootProjectile()
    {
        Vector3 spawnPosition = transform.position + shootingPositionOffset;
        GameObject projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity); // 物体Bを生成
        projectile.GetComponent<Fire>().Initialize(shootingDirection, projectileSpeed, isHoming, homingDuratin); // 物体Bにスクリプトを追加して、発射方向を設定
    }

    public void EnableHoming(float duration)
    {
        isHoming = true;
        homingDuratin = duration;
        StartCoroutine(DisableHomingAfterTime(duration));
    }

    IEnumerator DisableHomingAfterTime(float duration)
    {
        yield return new WaitForSeconds(duration);
        isHoming = false;
    }

}
