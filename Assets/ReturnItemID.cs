using UnityEngine;

public class ReturnItemID : MonoBehaviour
{
    public int ItemID;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
