using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game;

public class GameManager : MonoBehaviour
{
    public GameObject Player;
    private bool DSPlayer = false;
    public PlayerController playercontroller;
    public Enemy_01 enemies_01;
    public Enemy_02 enemies_02;
    public BossEnemy bossenemy;
    public int Heal = 3;
    private int BombDamege = 1;
    private int ThunderStop = 3;

    private void Start()
    {
        playercontroller = Player.GetComponent<PlayerController>();
        enemies_01 = enemies_01.GetComponent<Enemy_01>();
        enemies_02 = enemies_02.GetComponent<Enemy_02>();
        bossenemy = bossenemy.GetComponent<BossEnemy>();
    }

    public void OnPlayerDestroyed()
    {
        Debug.Log("time!");
        DSPlayer = true;
    }

    private void Update()
    {
        if (DSPlayer == true)
        {
            Debug.Log("GameOver");
            Time.timeScale = 0f;
        }
    }

    public bool IsPlayerDestroyed()
    {
        return DSPlayer;
    }

    public void ProcessItem(int itemId)
    {
        switch (itemId)
        {
            case 1:
                Debug.Log("Heal");
                playercontroller.playerInfo.hp += Heal;
                Debug.Log("Player HP:" + playercontroller.playerInfo.hp);
                break;

            case 2:
                Debug.Log("Invincible");
                break;

            case 3:
                Debug.Log("Auto_Shot");
                break;
            case 4:
                if (enemies_01 != null)
                {
                    enemies_01.enemy_01.hp -= (int)BombDamege;
                    Debug.Log("Enemy_01 HP:" + enemies_01.enemy_01.hp);
                }

                if (enemies_02 != null)
                {
                    enemies_02.enemy_02.hp -= (int)BombDamege;
                    Debug.Log("Enemy_02 HP:" + enemies_02.enemy_02.hp);
                }

                if (bossenemy != null)
                {
                    bossenemy.BossInfo.hp -= (int)BombDamege;
                    Debug.Log("Boss HP:" + bossenemy.BossInfo.hp);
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