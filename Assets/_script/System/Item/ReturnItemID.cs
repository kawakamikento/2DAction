using UnityEngine;

public class ReturnItemID : MonoBehaviour
{
    // ===== アイテムID =====
    public int ItemID;

    // ===== 衝突処理 =====
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
