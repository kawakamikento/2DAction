using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReturnItemID : MonoBehaviour
{
    [SerializeField] private int itemID;
    public int ItemID => itemID;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
