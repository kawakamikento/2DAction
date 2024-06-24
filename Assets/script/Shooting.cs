using System.Collections;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab; // 発射する物体Bのプレハブ
    [SerializeField] float projectileSpeed = 20f; // 物体Bの速度
    [SerializeField] float fireRate = 0.07f; // 発射の間隔
    private bool isFiring = false; // 発射中かどうかのフラグ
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
            if (Input.GetKey(KeyCode.RightArrow) && Input.GetKey(KeyCode.UpArrow))
            {
                shootingDirection = new Vector2(1, 1).normalized;
                shootingPositionOffset = Vector3.zero;
                Debug.Log("右上に射撃！");
            }
            else if (Input.GetKey(KeyCode.LeftArrow) && Input.GetKey(KeyCode.UpArrow))
            {
                shootingDirection = new Vector2(-1, 1).normalized; // 左上
                shootingPositionOffset = Vector3.zero;
                Debug.Log("左上に射撃！");
            }
            else if (Input.GetKey(KeyCode.RightArrow))
            {
                shootingDirection = Vector2.right;
                shootingPositionOffset = Vector3.zero;
                Debug.Log("右に射撃！");
            }

            else if (Input.GetKey(KeyCode.LeftArrow))
            {
                shootingDirection = Vector2.left;
                shootingPositionOffset = Vector3.zero;
                Debug.Log("左に射撃！");
            }

            else if (Input.GetKey(KeyCode.UpArrow))
            {
                shootingDirection = Vector2.up;
                shootingPositionOffset = Vector3.zero;
                Debug.Log("上に射撃！");
            }

            else if (Input.GetKey(KeyCode.DownArrow))
            {
                shootingDirection = Vector2.down;
                shootingPositionOffset = new Vector3(0, -1, 0);
                Debug.Log("下に射撃");
            }

            else
            {

            }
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
        GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity); // 物体Bを生成
        projectile.GetComponent<Fire>().Initialize(shootingDirection, projectileSpeed); // 物体Bにスクリプトを追加して、発射方向を設定
    }
}
