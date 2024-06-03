using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab; // 発射する物体Bのプレハブ
    [SerializeField] float projectileSpeed = 20f; // 物体Bの速度
    [SerializeField] float FireRate = 0.07f;
    private bool isFiring = false;
    void Update()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D collider = Physics2D.OverlapPoint(mousePosition);

        if (collider != null && collider.CompareTag("Enemy") && Input.GetMouseButton(0)) // 左クリックを検出
        {
            if (!isFiring)
            {
                StartFiring();
                Debug.Log ("start");
            }
        }
        else 
        {
            if (isFiring)
            {
                StopFiring();
                Debug.Log("stop");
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
        StopCoroutine(FireContinuously());
    }

    IEnumerator FireContinuously()
    {
        while (isFiring)
        {
            ShootProjectile();
            yield return new WaitForSeconds(FireRate);　//発射までの間隔はFireRateを参考している
        }
    }

    void ShootProjectile()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); // マウスカーソルの位置を取得
        Vector2 direction = (mousePosition - (Vector2)transform.position).normalized; // 発射方向を計算

        GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity); // 物体Bを生成
        //Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>(); // 物体BのRigidbody2Dを取得

        //rb.velocity = direction * projectileSpeed; // 物体Bに速度を与える

        // 物体Bにスクリプトを追加して、マウスカーソルを通過後も進むようにする
        projectile.GetComponent<Fire>().Initialize(direction, projectileSpeed);
    }
}
