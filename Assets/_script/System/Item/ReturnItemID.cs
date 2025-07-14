using UnityEngine;

public class ReturnItemID : MonoBehaviour
{
    public int ItemID;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
