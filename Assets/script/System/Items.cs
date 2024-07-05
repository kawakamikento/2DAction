using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game;

public class Items : MonoBehaviour
{
    //private GameManager gameManager;
    public int itemId;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
