using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game;

public class AttackItems : MonoBehaviour
{
    private GameManager gameManager;
    private Enemies_01 Enemy_01;
    private Enemies_02 Enemy_02;
    private BossEnemyInfo Boss;
    private float BombDamege = 1;
    private float ThunderStop = 3f;
    public int itemId;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Update()
    {
        // ここでGameManagerがアイテム使用中であることを確認し、アイテムを処理します
        if (gameManager != null && gameManager.IsUsingItem())
        {
            ProcessItem(itemId); // itemIdを用いてアイテムを処理する
            gameManager.UsingItem(itemId); // アイテムの使用をGameManagerに通知し、フラグをリセットする
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }

    public void ProcessItem(int itemId)
    {
        switch (itemId)
        {
            case 4:
                if (Enemy_01 != null)
                {
                    Enemy_01.hp -= (int)BombDamege;
                    Debug.Log("Enemy_01 HP:" + Enemy_01.hp);
                }

                if (Enemy_02 != null)
                {
                    Enemy_02.hp -= (int)BombDamege;
                    Debug.Log("Enemy_02 HP:" + Enemy_02.hp);
                }

                if (Boss != null)
                {
                    Boss.hp -= (int)BombDamege;
                    Debug.Log("Boss HP:" + Boss.hp);
                }
                Debug.Log("Bomb!");
                break;

            case 5:
                Debug.Log("Tornado!");
                break;

            case 6:
                Debug.Log("Thunder!");
                break;

            default:
                Debug.Log("Unknown item ID");
                break;
        }
    }
}
