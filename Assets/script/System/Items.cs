using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game;

public class Items : MonoBehaviour
{
    //private GameManager gameManager;
    public int itemId;
    private Player player;
    private Enemies_01 Enemy_01;
    private Enemies_02 Enemy_02;
    private BossEnemyInfo Boss;
    private float Heal = 3;
    private float BombDamege = 1;
    private float ThunderStop = 3f;

    private void Start()
    {
        player = FindFirstObjectByType<Player>();
    }
    private void Update()
    {
        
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
            case HelpItems.Heal:
                Debug.Log("Heal");
                player.hp += (int)Heal;
                Debug.Log("Player HP:" + player.hp);
                break;

            case HelpItems.Invincible:
                Debug.Log("Invincible");
                break;

            case HelpItems.Auto_shot:
                Debug.Log("Auto_Shot");
                break;
            case AttackItems.Bomb:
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

            case AttackItems.Tornado:
                Debug.Log("Tornado!");
                break;

            case AttackItems.Thunder:
                Debug.Log("Thunder!");
                break;

            default:
                Debug.Log("Unknown item ID");
                break;
        }
    }
}
